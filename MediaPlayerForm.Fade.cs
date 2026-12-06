// MediaPlayerForm.Fade.cs: a short fade of the sound, so pausing, stopping and closing are not a hard cut in the middle of a sound.
//
// - Pause, Stop and closing the window fade the sound out (FadeOutMs); a resume after a pause fades it in (FadeInMs).
//   A new start (a new file, Play after Stop) never fades in. Switching to another track or channel fades out only when the
//   settings say so (Tools > Settings, group Fade). Frame stepping, seeking and the Trim preview are not touched.
// - It works on LibVLC's own volume (player.Volume), not the Windows volume: the slider value times a factor (_fadeLevel) that goes
//   from 1 to 0 and back. The ramp is squared (loudness is heard roughly logarithmically, a straight ramp seems to drop too fast at the end).
// - Pressing Play or Pause in the middle of a fade turns the ramp around from the level it has reached (the time is scaled by the distance).
// - The main risk is a sound left at zero. Every start resets the factor (ResetFade), the slider and mute cancel a fade, and CheckPlayerState
//   puts the factor back to 1 when no fade is running (EnsureFadeRestored).
// - The settings are read through AppSettings.Current(), so a change made in Tools > Settings counts at once; the master switch is also
//   a check box in the Playback options (chkFade) that follows it. Plan and decisions: docs/fade-on-pause-stop.md.
//
// History:
//   2026-12-06  First version: pause, resume, Stop, close, and track / channel switch (OpenAnotherAsync) with the settings of the Fade group.
//   2026-12-06  The lengths are settings: Short / Medium / Long, separately for fading out and in (FadeOutTimesMs, FadeInTimesMs).

using System.Diagnostics;
using LibVLCSharp.Shared;

namespace SwewolfMediaPlayer
{
    // What a fade is for. Close, Track and Channel have a setting of their own; Transport (pause, resume, stop) follows the master switch only.
    internal enum FadeKind
    {
        None,
        Transport,
        Close,
        Track,
        Channel,
    }

    public partial class MediaPlayerForm
    {
        // The time of a full fade (slider volume to silence and back) for Short / Medium / Long, chosen in Tools > Settings, separately for out and in.
        // Short is a little shorter in: a slow fade-in feels like lag, because the user waits to hear the sound. Long is one second for both.
        internal static readonly int[] FadeOutTimesMs = { 250, 600, 1000 };
        internal static readonly int[] FadeInTimesMs = { 150, 500, 1000 };

        private static int FadeOutMs => FadeOutTimesMs[Math.Clamp(AppSettings.Current().FadeOutLength, 0, FadeOutTimesMs.Length - 1)];
        private static int FadeInMs => FadeInTimesMs[Math.Clamp(AppSettings.Current().FadeInLength, 0, FadeInTimesMs.Length - 1)];
        private const int FadeRestoreDelayMs = 120;  // after a pause the volume stays down this long, while LibVLC really pauses

        private enum PendingFade
        {
            None,
            Pause,    // fading out, then pausing: Play / Pause turns it around
            Stop,     // fading out, then stopping: Play / Pause turns it around until the stop is under way (_fadeCommitted)
            Switch,   // fading out before another track or channel opens: not turned around
        }

        private double _fadeLevel = 1.0;   // the part of the slider volume that is heard, 1 = all of it
        private int _fadeId;               // a ramp that finds another number than its own has been replaced or canceled
        private int _transportId;          // the number of the latest pause / resume / stop / start: older ones give up
        private int _fadeBusy;             // above 0 while fade work holds the volume down
        private PendingFade _pendingFade;
        private bool _fadeCommitted;       // the Stop has begun: it is too late to turn it around
        private bool _closeFading;         // the window is fading out to close
        private bool _closeFaded;          // the fade for closing is done: the next close goes through
        private bool _settingFadeByCode;   // true while the program (not the user) sets the check box

        // ---- Settings and the check box in the Playback options ----

        private void InitFade()
        {
            SyncFadeCheckBox();
            chkFade.SizeChanged += (_, _) => PositionFade();
            PositionFade();

            // Right-click the check box: the fade settings, in the Settings window with only the Fade tab open.
            var menu = new ContextMenuStrip();
            menu.Items.Add("Settings").Click += (_, _) => ShowFadeSettings();
            chkFade.ContextMenuStrip = menu;
        }

        private void ShowFadeSettings()
        {
            using var form = new SettingsForm(fadeOnly: true);
            form.ShowDialog(this);
            SyncFadeCheckBox();   // the master switch may have been changed there
        }

        // Right of the frame stepping drop-down (or of "When the media file ends" when there is none).
        private void PositionFade()
        {
            // (not cboFrameStepping.Visible: that is false while the whole Playback options is hidden; the drop-down is there when FFmpeg is, see InitFrameStepping)
            int left = (FrameSteppingShown ? cboFrameStepping.Right : cboWhenEnds.Right) + LogicalToDeviceUnits(32);
            chkFade.Left = left;
            chkFade.Top = cboWhenEnds.Top + (cboWhenEnds.Height - chkFade.Height) / 2;
        }

        // The master switch is the same value in the Playback options and in Tools > Settings: follow a change made there.
        private void SyncFadeCheckBox()
        {
            bool on = AppSettings.Current().FadeEnabled;
            if (chkFade.Checked == on)
            {
                return;
            }
            _settingFadeByCode = true;
            try
            {
                chkFade.Checked = on;
            }
            finally
            {
                _settingFadeByCode = false;
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            SyncFadeCheckBox();
        }

        private void chkFade_CheckedChanged(object? sender, EventArgs e)
        {
            if (_settingFadeByCode)
            {
                return;
            }
            // Save from a fresh copy, so a change made in the Settings window meanwhile is not overwritten.
            AppSettings settings = AppSettings.Load();
            settings.FadeEnabled = chkFade.Checked;
            settings.Save();
        }

        // ---- Deciding ----

        // A fade is wanted now: the master switch and the setting of this kind are on, something is playing (resume: is paused),
        // the sound can be heard, and the file is audio or "Fade for video too" is on.
        private bool FadeApplies(FadeKind kind, bool resuming = false)
        {
            AppSettings settings = AppSettings.Current();
            MediaPlayer? player = _player;
            if (!settings.FadeEnabled || player == null || IsDisposed || PlayerBusy || _previewing || _restoringEnd || _trimming
                || _muted || trkVolume.Value == 0)
            {
                return false;
            }
            if (resuming ? player.State != VLCState.Paused : !player.IsPlaying)
            {
                return false;
            }
            if (!settings.FadeVideo && !IsAudioFile(_filePath))
            {
                return false;
            }
            return kind switch
            {
                FadeKind.Close => settings.FadeOnClose,
                FadeKind.Track => settings.FadeOnTrackSwitch,
                FadeKind.Channel => settings.FadeOnChannelSwitch,
                _ => true,
            };
        }

        // ---- The ramp ----

        // The volume LibVLC gets: the slider times the squared factor.
        private int FadedVolume()
        {
            return (int)Math.Round(trkVolume.Value * _fadeLevel * _fadeLevel);
        }

        private void SetFadeLevel(double level)
        {
            _fadeLevel = level;
            MediaPlayer? player = _player;
            if (player != null && !PlayerBusy && !_previewing)   // (not while a Stop runs: see StopPlayerTask)
            {
                player.Volume = FadedVolume();
            }
        }

        // The slider or the Unmute button decides the volume now: whatever fade is running ends, with the sound at the slider value.
        private void CancelFade()
        {
            _fadeId++;
            _fadeLevel = 1.0;
        }

        // A new start (StartMedia): nothing from an earlier fade is left. The volume itself is set when the file plays (ApplyAudioState).
        private void ResetFade()
        {
            _fadeId++;
            _transportId++;
            _pendingFade = PendingFade.None;
            _fadeCommitted = false;
            _fadeLevel = 1.0;
        }

        // Safety net, called from the timer: with no fade running the sound is never left down.
        private void EnsureFadeRestored()
        {
            if (_fadeBusy == 0 && _pendingFade == PendingFade.None && !_closeFading && _fadeLevel < 1.0)
            {
                OpenTimingLog.Write($"Fade: the volume was left at {_fadeLevel:F2}, put back to the slider value");
                SetFadeLevel(1.0);
            }
        }

        // Moves the factor to target in fullMs times the distance. Returns true when it got there, false when another ramp or the slider took over.
        private async Task<bool> FadeToAsync(double target, int fullMs)
        {
            int id = ++_fadeId;
            double from = _fadeLevel;
            double ms = fullMs * Math.Abs(target - from);
            if (ms < 15)
            {
                SetFadeLevel(target);
                return true;
            }

            long start = Stopwatch.GetTimestamp();
            int steps = 0;
            bool done = false;
            _fadeBusy++;
            try
            {
                while (true)
                {
                    await Task.Delay(10);
                    if (id != _fadeId || IsDisposed || _player == null)
                    {
                        return false;
                    }
                    double progress = Stopwatch.GetElapsedTime(start).TotalMilliseconds / ms;
                    if (progress >= 1)
                    {
                        break;
                    }
                    SetFadeLevel(from + (target - from) * progress);
                    steps++;
                }
                SetFadeLevel(target);
                done = true;
                return true;
            }
            finally
            {
                _fadeBusy--;
                // (a line per fade in the timing log: it shows how a fade went when a sound is left down or a fade seems to do nothing)
                OpenTimingLog.Write($"Fade {from:F2} -> {target:F2}: {(done ? "done" : "interrupted")}, {steps} steps, {Stopwatch.GetElapsedTime(start).TotalMilliseconds:F0} ms, volume now {(PlayerBusy ? "?" : _player?.Volume.ToString())}");
            }
        }

        // ---- Pause, resume, stop ----

        // Pause (the player is playing): fade out, then pause, then give the volume back once LibVLC has really paused.
        private async void PauseWithFade(MediaPlayer player)
        {
            int my = ++_transportId;
            _pendingFade = PendingFade.Pause;
            _fadeBusy++;
            try
            {
                await FadeToAsync(0, FadeOutMs);
                if (my != _transportId || _player != player)
                {
                    return;   // turned around (Play), replaced by Stop or another start
                }
                _pendingFade = PendingFade.None;
                OpenTimingLog.Write("Fade: paused after the fade-out");
                if (player.IsPlaying)
                {
                    player.SetPause(true);
                }
                await Task.Delay(FadeRestoreDelayMs);
                if (my == _transportId && _player == player)
                {
                    SetFadeLevel(1.0);
                }
            }
            finally
            {
                _fadeBusy--;
                if (my == _transportId)
                {
                    _pendingFade = PendingFade.None;
                }
            }
        }

        // Resume (the player is paused): silent, play, fade in.
        private async void ResumeWithFade(MediaPlayer player)
        {
            int my = ++_transportId;
            _pendingFade = PendingFade.None;
            OpenTimingLog.Write("Fade: resume with a fade-in");
            SetFadeLevel(0);
            player.SetPause(false);
            _fadeBusy++;
            try
            {
                await FadeToAsync(1.0, FadeInMs);
            }
            finally
            {
                _fadeBusy--;
            }
            if (my == _transportId && _fadeLevel < 1.0 && _pendingFade == PendingFade.None)
            {
                SetFadeLevel(1.0);
            }
        }

        // Stop: fade out, then the usual Stop, then give the volume back.
        private async void StopWithFade(MediaPlayer player)
        {
            int my = ++_transportId;
            _pendingFade = PendingFade.Stop;
            _fadeCommitted = false;
            _fadeBusy++;
            try
            {
                await FadeToAsync(0, FadeOutMs);
                if (my != _transportId || _player != player)
                {
                    return;
                }
                _fadeCommitted = true;
                OpenTimingLog.Write("Fade: stopping after the fade-out");
                await StopPlayerTask(player);
                if (my == _transportId && _player != null)
                {
                    SetFadeLevel(1.0);
                    // LibVLC ignores a volume set while the player is stopped (the fade left it at zero): it is set again when the next
                    // start plays (ApplyAudioState). Play after Stop also does this itself (RestartPlayback).
                    _audioStateApplied = 0;
                }
            }
            finally
            {
                _fadeBusy--;
                if (my == _transportId)
                {
                    _pendingFade = PendingFade.None;
                    _fadeCommitted = false;
                }
            }
        }

        // Play or Pause pressed while a Pause or Stop is still fading out: no restart, the volume turns around from where it is.
        // Returns true when the key press was used up here.
        private bool TurnFadeAround()
        {
            if (_closeFading || _pendingFade == PendingFade.Switch || (_pendingFade == PendingFade.Stop && _fadeCommitted))
            {
                return true;   // too late to change anything: ignore the press
            }
            if (_pendingFade == PendingFade.None)
            {
                return false;
            }
            _transportId++;
            _pendingFade = PendingFade.None;
            _ = FadeToAsync(1.0, FadeInMs);
            return true;
        }

        // ---- Closing and switching ----

        // Called from OnFormClosing, after the checks that can cancel the close. Returns true when the close must wait for the fade.
        private bool FadeBeforeClose(CloseReason reason)
        {
            if (_closeFading && !_closeFaded)
            {
                return true;   // already fading: the window closes by itself when it is done
            }
            // (the X button and Close() are UserClosing; a WM_CLOSE from outside, such as the taskbar's "Close window", can arrive as
            // TaskManagerClosing. Not for a Windows shutdown or the application exiting: nothing may delay those.)
            bool byUser = reason is CloseReason.UserClosing or CloseReason.TaskManagerClosing;
            if (_closeFaded || !byUser || !FadeApplies(FadeKind.Close))
            {
                return false;
            }
            FadeThenClose();
            return true;
        }

        private async void FadeThenClose()
        {
            _closeFading = true;
            _fadeBusy++;
            try
            {
                await FadeToAsync(0, FadeOutMs);
            }
            finally
            {
                _fadeBusy--;
            }
            _closeFaded = true;
            OpenTimingLog.Write("Fade: closing after the fade-out");
            if (!IsDisposed)
            {
                Close();
            }
        }

        // The close was canceled after the fade (something else asked a question and the user said no): the sound comes back.
        private void CancelCloseFade()
        {
            if (_closeFading)
            {
                _closeFading = false;
                _closeFaded = false;
                SetFadeLevel(1.0);
            }
        }

        // Another track or channel is about to open: fade out first when the settings want it. The old file is stopped after this returns.
        private async Task FadeBeforeSwitchAsync(MediaPlayer player, FadeKind kind)
        {
            if (kind == FadeKind.None || !FadeApplies(kind))
            {
                return;
            }
            _transportId++;
            _pendingFade = PendingFade.Switch;
            try
            {
                await FadeToAsync(0, FadeOutMs);
            }
            finally
            {
                _pendingFade = PendingFade.None;   // StartMedia gives the volume back (ResetFade); if it never comes, EnsureFadeRestored does
            }
        }
    }
}
