// MediaPlayerForm.Skip.cs: the two skip buttons right of Stop (rewind and fast forward, two triangles each).
//
// They are shown for files that can be sought in and hidden otherwise (see CanSeek). They jump SkipSeconds back or ahead in the file, never past its ends: going back stops at the
// start (it never goes to the previous track), going ahead stops at the end, and what happens at the end (next track,
// repeat, ...) is then what always happens there. Off (greyed out) when the file cannot be sought in (see CanSeek).
//
// History:
//   2026-11-08  First version: a fixed 1 minute. To be made configurable later.
//   2026-11-11  Hidden instead of greyed out when the file cannot be sought in.
//   2026-12-06  30 seconds for an audio file (1 minute for video). Video: holding a button down for half a second fast-forwards at 10x with the
//               sound off (fast forward), or jumps back 1.5 s ten times a second (rewind: LibVLC cannot play backwards); letting go goes back
//               to the speed and sound as they were, and to paused if the video was paused. A short press still skips.
//   2026-12-06  Audio hold: half a second of normal sound, then a jump of 5 s ahead or back, over and over; paused music plays meanwhile.

using LibVLCSharp.Shared;

namespace SwewolfMediaPlayer
{
    public partial class MediaPlayerForm
    {
        // 30 s for music (a minute is very long there), a minute for video.
        private int SkipSeconds => !string.IsNullOrEmpty(_filePath) && IsAudioFile(_filePath) ? 30 : 60;

        private const int HoldAfterMs = 500;        // how long the button is held before the fast play starts
        private const float HoldRate = 10f;         // fast forward speed
        private const int HoldTickMs = 150;         // video rewind: one jump this often
        private const long HoldBackJumpMs = 1500;   // ... this far (10x: 150 ms of the clock is 1.5 s of the video)
        private const int HoldAudioTickMs = 500;    // audio: half a second of normal sound, then a jump
        private const long HoldAudioJumpMs = 5000;  // ... of 5 seconds, ahead or back

        private IconButton? btnSkipBack;
        private IconButton? btnSkipForward;

        private void InitSkipButtons()
        {
            // The skip is done when the button is let go (a short press), as holding it down does something else: no Click handler.
            btnSkipBack = NewTuneButton(IconKind.Rewind, "", () => { });
            btnSkipForward = NewTuneButton(IconKind.FastForward, "", () => { });
            WireSkipButton(btnSkipBack, -1);
            WireSkipButton(btnSkipForward, +1);
            UpdateSkipTips();
            btnSkipBack.Visible = btnSkipForward.Visible = _skipShown;   // ApplySeekState shows and hides them
        }

        // The tips follow the file: audio skips 30 seconds, and only video has the hold.
        private void UpdateSkipTips()
        {
            if (btnSkipBack == null || btnSkipForward == null)
            {
                return;
            }
            bool audio = !string.IsNullOrEmpty(_filePath) && IsAudioFile(_filePath);
            string length = audio ? "30 Seconds" : "1 Minute";
            toolTip.SetToolTip(btnSkipBack, $"Skip back {length}.\r\n" + (audio ? "Hold down to scan back through the music." : "Hold down to rewind fast."));
            toolTip.SetToolTip(btnSkipForward, $"Skip ahead {length}.\r\n" + (audio ? "Hold down to scan ahead through the music." : "Hold down to play fast (10x) without sound."));
        }

        // The same position that Save Frame uses.
        private long CurrentSkipPositionMs()
        {
            return _pendingSeekMs >= 0 ? _pendingSeekMs
                : IsAtEnd() ? _lengthMs
                : _paused && _stepTimeMs >= 0 ? _stepTimeMs
                : _player?.Time ?? 0;
        }

        // ---- Holding a button down (video) ----

        private System.Windows.Forms.Timer? _skipHoldTimer;   // half a second after the button went down
        private System.Windows.Forms.Timer? _skipTickTimer;   // while holding: rewind jumps, and a check that the button is still down
        private int _skipHoldDir;
        private bool _skipHolding;
        private bool _skipHoldAudio;
        private bool _skipHoldWasPaused;
        private long _skipHoldPosMs;

        private void WireSkipButton(IconButton button, int direction)
        {
            button.MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    BeginSkipPress(direction);
                }
            };
            button.MouseUp += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    EndSkipPress(direction, button.ClientRectangle.Contains(e.Location));
                }
            };
        }

        private bool HoldAllowed => _player != null && CanSeek && _lengthMs > 0 && !_isStream && !IsDvd
            && !_trimming && !_previewing && !_restoringEnd && !PlayerBusy && !IsStopped(_player);

        private void BeginSkipPress(int direction)
        {
            _skipHoldDir = direction;
            if (!HoldAllowed)
            {
                return;   // only the short press
            }
            if (_skipHoldTimer == null)
            {
                _skipHoldTimer = new System.Windows.Forms.Timer { Interval = HoldAfterMs };
                _skipHoldTimer.Tick += (_, _) =>
                {
                    _skipHoldTimer!.Stop();
                    StartSkipHold();
                };
            }
            _skipHoldTimer.Start();
        }

        private void EndSkipPress(int direction, bool inside)
        {
            _skipHoldTimer?.Stop();
            if (_skipHolding)
            {
                EndSkipHold();
                return;
            }
            if (inside)
            {
                Skip(direction * SkipSeconds);
            }
        }

        private void StartSkipHold()
        {
            MediaPlayer? player = _player;
            if (player == null || !HoldAllowed || (MouseButtons & MouseButtons.Left) == 0)
            {
                return;
            }

            _skipHolding = true;
            _skipHoldAudio = IsAudioFile(_filePath);
            _skipHoldWasPaused = !player.IsPlaying;
            _skipHoldPosMs = CurrentSkipPositionMs();
            if (_skipHoldAudio)
            {
                // Music: normal speed and sound, half a second of it, then a jump of 5 seconds, over and over (so you hear where you are).
                // Paused music plays while the button is down.
                if (_skipHoldWasPaused)
                {
                    player.SetPause(false);
                }
                SkipHoldJump();
            }
            else
            {
                player.Mute = true;   // a video at 10x (or in jumps) has no sound worth hearing
                if (_skipHoldDir > 0)
                {
                    if (_skipHoldWasPaused)
                    {
                        player.SetPause(false);
                    }
                    player.SetRate(HoldRate);
                }
                if (speedBox != null)
                {
                    speedBox.ValueText = _skipHoldDir > 0 ? "10x" : "-10x";
                    speedBox.Highlight = true;
                }
            }

            _skipTickTimer ??= new System.Windows.Forms.Timer();
            _skipTickTimer.Interval = _skipHoldAudio ? HoldAudioTickMs : HoldTickMs;
            _skipTickTimer.Tick -= SkipHoldTick;
            _skipTickTimer.Tick += SkipHoldTick;
            _skipTickTimer.Start();
        }

        // Music: one jump of 5 s from the position we were at. Video rewind: a jump of 1.5 s. (Video fast forward is the speed, no jumps.)
        private void SkipHoldJump()
        {
            long jump = _skipHoldAudio ? HoldAudioJumpMs : HoldBackJumpMs;
            _skipHoldPosMs = Math.Clamp(_skipHoldPosMs + _skipHoldDir * jump, 0, Math.Max(0, _lengthMs - 250));
            SeekTo(_skipHoldPosMs);
        }

        private void SkipHoldTick(object? sender, EventArgs e)
        {
            if (!_skipHolding)
            {
                _skipTickTimer?.Stop();
                return;
            }
            if ((MouseButtons & MouseButtons.Left) == 0 || _player == null || PlayerBusy)
            {
                EndSkipHold();   // the button went up without us hearing (or the player is gone)
                return;
            }
            if (IsStopped(_player))
            {
                EndSkipHold();   // the file ended while the button was down
                return;
            }
            if (_skipHoldAudio || _skipHoldDir < 0)
            {
                SkipHoldJump();
            }
        }

        // Speed and sound as they were; a video or song that was paused is paused again, where it is now.
        private void EndSkipHold()
        {
            if (!_skipHolding)
            {
                return;
            }
            _skipHolding = false;
            _skipTickTimer?.Stop();
            MediaPlayer? player = _player;
            if (player != null)
            {
                try
                {
                    if (!_skipHoldAudio)
                    {
                        player.SetRate((float)SpeedSteps[_speedIndex]);
                        player.Mute = _muted;
                    }
                    // (a fast forward is paused again; the rewind of a video never played, but music did)
                    if ((_skipHoldDir > 0 || _skipHoldAudio) && _skipHoldWasPaused && !IsStopped(player) && player.IsPlaying)
                    {
                        player.SetPause(true);
                    }
                }
                catch (Exception)
                {
                    // The player was being replaced: the new one starts with its own speed and sound.
                }
            }
            UpdateSpeedBox();
        }

        // What Visible was set to (the getter says false while the whole control bar is hidden).
        private bool _skipShown = true;

        private void Skip(int seconds)
        {
            if (_player == null || !CanSeek || _lengthMs <= 0)
            {
                return;
            }

            long now = CurrentSkipPositionMs();

            long target = now + seconds * 1000L;
            if (target < 0)
            {
                target = 0;
            }
            else if (target >= _lengthMs)
            {
                // To the end: a moment before it, so a playing file reaches its end the normal way.
                target = Math.Max(0, _lengthMs - 250);
            }
            SeekTo(target);
        }
    }
}
