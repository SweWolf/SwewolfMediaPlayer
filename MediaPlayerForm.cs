// MediaPlayerForm: a stand-alone window that plays one media file with LibVLC.
// It has play/pause, stop, a seek bar with the elapsed and total time, mute and volume.
//
// To reuse it in another project:
//   - Copy MediaPlayerForm.cs, MediaPlayerForm.Trim.cs, MediaPlayerForm.Designer.cs and
//     MediaPlayerForm.resx.
//   - Change the namespace.
//   - Add the NuGet packages LibVLCSharp.WinForms, VideoLAN.LibVLC.Windows and TagLibSharp.
//   - Use: new MediaPlayerForm(path).Show();
//
// History:
//   2026-10-07  First version: plays a file.
//   2026-10-07  Added the control bar and the Space key for play/pause.
//   2026-10-07  Added full screen (F, Esc); fixed the Mute text and the time label while paused.
//   2026-10-07  Added frame stepping while paused (wheel over the time label, Left/Right keys)
//               and fractions of a second in the time label while paused.
//   2026-10-07  Frame stepping with the wheel works anywhere in the window (not over the
//               sliders), wheel up = forward; removed the time label tooltip.
//   2026-10-07  Added Save Frame (button and S key): saves the frame on screen as a PNG.
//   2026-10-07  Clicking the seek bar or volume slider jumps to that position (JumpTrackBar,
//               at the end of this file); C toggles the subtitles.
//   2026-10-08  The buttons show icons (drawn by IconButton, at the end of this file) instead of
//               text; the text is in tooltips. Dark colors. Right-click menu with the audio
//               and subtitle track. LibVLC's video window does not pass mouse clicks on, so a
//               timer watches the right button (CheckRightClick). The play/pause icon shows
//               the pause bars show while playing.
//   2026-10-08  Mute and the volume slider work together (see SetMuted).
//   2026-10-08  Double-clicking the video toggles full screen.
//   2026-10-09  Plays streams: a web address (http, https, rtsp, rtmp, mms) can be given
//               instead of a file path. HLS streams that start with a black picture (video
//               group without an address) are fixed automatically (EnsureVideoTrack).
//   2026-10-11  The progress bar stays at the end when a video ends. Save Frame at the end takes the
//               very last frame with FFmpeg (SaveLastFrameWithFfmpegAsync), if it is available.
//   2026-10-11  A video that has played to its end stays paused on its last frame (OnEndReached),
//               so Save Frame works and Play starts again from the beginning. Save Frame on a
//               stopped player says so. LibVLC cannot show the last 1-2 frames of a file.
//   2026-10-09  The pointer is hidden over the video after 3 seconds without movement or clicks.
//   2026-10-09  LibVLC is loaded on a worker thread (PreloadAsync), so the window does not freeze.
//               Alt+Enter toggles full screen like F.
//   2026-10-09  Clicking the video toggled play/pause for a while; removed again. The right-click
//               menu moves to the place of a new right click and closes on a left click elsewhere.
//   2026-10-09  The volume slider shows the volume in percent in a tooltip.
//   2026-10-09  Streams: the time label shows only the elapsed time, the seek bar and frame
//               stepping are off. The muted icon is red.
//   2026-10-11  Trim feature (MediaPlayerForm.Trim.cs): a group box, shown from a right-click menu on
//               the control bar, trims the file in place with SplitMediaFiles.
//   2026-10-12  Dragging the seek bar while the video is stopped is remembered (_pendingSeekMs): Play
//               starts from there, and it no longer jumps back to 0.
//   2026-10-12  The volume and mute state are set again once a file is playing (ApplyAudioState),
//               because LibVLC could ignore them before that and leave the sound off.
//   2026-10-12  A file dropped anywhere on the window is played; the Trim fields are cleared.
//   2026-10-12  Audio files show their embedded cover art (ShowCoverArt, picCover) instead of a
//               black screen. Needs the NuGet package TagLibSharp.
//   2026-10-12  Save Frame saves the cover art (SaveCoverArt) when an audio file shows it.
//   2026-10-16  Full screen at start is for video files only (IsAudioFile, setting StartFullScreenForVideo).
//   2026-10-16  Thumbnail picture above the seek bar while pointing at it (MediaPlayerForm.Thumbnails.cs,
//               FrameThumbnailer.cs; needs FFmpeg).
//   2026-10-16  Visualizations for audio files (MediaPlayerForm.Visualization.cs).
//   2026-10-16  Escape leaves full screen, then hides the group boxes, then turns off a visualization, then closes the window.
//   2026-10-16  The pointer is hidden again after a change to or from full screen (it stayed visible before).
//   2026-10-16  A "More Options" button (three dots, right end of the control bar) opens the control bar menu.
//   2026-10-16  The Save Frame button is only shown when there is a picture (video, or audio with cover art).
//   2026-10-16  Files with several tunes (SID): buttons, Page Up/Down and a menu to switch tune (MediaPlayerForm.Tunes.cs).
//   2026-10-16  CanSeek: SID files and files LibVLC cannot seek in get a read-only seek bar, no frame
//               stepping (keys, wheel), no media-key jumps and no trimming.
//   2026-10-16  SID files show their length from the song length database (SidSongLengths.cs).
//   2026-10-16  SID files: the plugin is copied from the user's VLC the first time (see
//               MediaPlayerForm.SidSupport.cs and SidPluginSetup.cs); PreloadAsync sets the plugin path.
//   2026-10-16  Fixed: while the control bar was hidden (full screen) the seek bar was laid out under the Save Frame button,
//               and S did not save a frame (the Visible getter is false then): _saveFrameShown, _tuneButtonsShown.
//   2026-10-16  Read marks and resume points in the library shared with SweWolf File Explorer
//               (MediaPlayerForm.Library.cs, LibraryStore.cs); the constructor takes an optional library path.
//   2026-10-23  Music files show artist, title and album in the top left corner (MediaPlayerForm.TrackInfo.cs).
//   2026-10-23  A music file without cover art of its own shows the picture of its folder (FolderCoverFinder.cs, the explorer's rules).
//   2026-10-23  SID files: tune names from HVSC's STIL (SidTuneTitles.cs) and a tune list on the right (MediaPlayerForm.TuneList.cs).
//   2026-10-25  Chapters: previous / next buttons, keys P and N, a Chapters menu; only for files that have chapters (MediaPlayerForm.Chapters.cs).
//   2026-10-25  Icons: chapters have a bar and one triangle (as in VLC); previous / next tune and track have a bar and two triangles.
//   2026-10-26  Playback speed box left of the time, keys + - Backspace (SpeedBox.cs, MediaPlayerForm.Speed.cs); the seek bar is 30 px shorter.
//   2026-10-26  The audio and subtitle track chosen for a file are remembered in the library and used the next time (MediaPlayerForm.Tracks.cs);
//               "Turn On Subtitles When a Video Opens" in Tools > Settings decides for files with no choice of their own.
//   2026-10-27  Setting "Show Track Menus Only When There Is a Choice": the track menus of the right-click menu are left out when there is nothing to choose.
//   2026-10-27  Right-click menu: Video Track (files with several video streams), between Audio Track and Subtitle Track as in VLC.
//   2026-11-12  Channel list (MediaPlayerForm.ChannelList.cs).
//               SWEWOLF_VLC_LOG=1 writes LibVLC's own log into the timing log.
//   2026-11-12  Record button for streams (MediaPlayerForm.Record.cs, StreamRecorder.cs): records to a .ts file, watch it meanwhile, Stop saves an MP4.
//   2026-11-12  A saved recording goes into My Recordings (RecordingStore.cs, MainForm.Recordings.cs, RecordingsForm.cs) and the library keeps its stream address.
//   2026-11-19  Quality menu for HLS channels with several qualities: Auto, Highest, Lowest or a height (MediaPlayerForm.Quality.cs).
//   2026-11-19  A stream that ends (a channel dropping the connection) no longer closes a player that was started with a file/URL.
//   2026-11-20  A file or DVD that LibVLC cannot open shows a message (ShowOpenFailed) instead of "Opening the file..." for ever.
//   2026-11-19  Playlist files (MediaPlayerForm.Playlist.cs): the end of an item goes to the next one (PlaylistItemEnded), a failed item is reported (EncounteredError), Stop ends the countdown.
//   2026-11-21  In full screen the control bar floats over the bottom of the video when the pointer goes there (MediaPlayerForm.FloatingBar.cs).

using System.ComponentModel;
using System.Drawing.Drawing2D;
using LibVLCSharp.Shared;
using LibVLCSharp.Shared.Structures;

namespace SwewolfMediaPlayer
{
    public partial class MediaPlayerForm : Form, IMessageFilter
    {
        // Caption for message boxes. Change it when copying the form to another project.
        private const string AppName = "SweWolf Media Player";

        // LibVLC is loaded once per process and shared by all player windows.
        private static LibVLC? _libVlc;
        private static Task? _loadTask;

        // Loads LibVLC on a worker thread: it takes several seconds, and on the UI thread the
        // window would freeze meanwhile. Safe to call more than once; call it early (the main
        // window does) and the first player window opens without any wait.
        public static Task PreloadAsync()
        {
            return _loadTask ??= Task.Run(() =>
            {
                OpenTimingLog.Write("LibVLC load: start");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                SidPluginSetup.ConfigurePluginPath();
                Core.Initialize();
                OpenTimingLog.Write($"LibVLC load: Core.Initialize done after {watch.ElapsedMilliseconds} ms");
                // For finding problems: with the environment variable SWEWOLF_VLC_LOG set, LibVLC's own messages go to the timing log.
                bool vlcLog = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SWEWOLF_VLC_LOG"));
                // No on-screen messages from LibVLC: a snapshot (taken to find out which frame is shown, MediaPlayerForm.ExactSteps.cs) wrote its file
                // path across the picture and showed a small copy of the frame in the corner.
                _libVlc = new LibVLC(vlcLog, "--no-osd", "--no-snapshot-preview");
                if (vlcLog)
                {
                    _libVlc.Log += (s, e) => OpenTimingLog.Write($"VLC {e.Level} [{e.Module}] {e.Message}");
                }
                OpenTimingLog.Write($"LibVLC load: engine created, total {watch.ElapsedMilliseconds} ms");
            });
        }

        private string _filePath;   // changes when another file is dropped on the window
        private bool _isStream;   // a web address (e.g. an HLS stream) and not a file
        private bool IsDvd => !_isStream && DvdSupport.IsDvdPath(_filePath);   // a video DVD (VIDEO_TS.IFO of a disc or folder, or an .iso): LibVLC reads the disc itself, with its menus (DvdSupport.cs)
        private MediaPlayer? _player;
        private Media? _media;
        private System.Diagnostics.Stopwatch? _openWatch;   // timing log: runs from Play until the first time update
        private long _lastUiTickTimestamp;   // timing log: when the 30 ms timer last ticked
        private long _lengthMs;
        private bool _vlcSeekable = true;   // LibVLC's own answer: false for a file it cannot jump in
        private long _knownLengthMs;   // SID files: from the song length database, as LibVLC does not know it
        private bool _seeking;
        private string? _lastSaveFolder;
        private string? _quietSaveFolder;   // set: pictures are saved here without a dialog
        private int _lastSubtitleTrack = -1;
        private bool _paused;
        private bool _restoringEnd;   // true while OnEndReached starts the video again to show its last frame
        private long _stepTimeMs = -1;   // tracked position while stepping frames, -1 = not stepping
        // Where the seek bar was dragged while the player was stopped, -1 = nowhere. A stopped
        // player ignores seeks, so Play starts from here instead (see RestartPlayback).
        private long _pendingSeekMs = -1;
        private bool _audioKick;   // see ApplyAudioState
        private int _audioStateApplied;   // see ApplyAudioState
        private double _frameMs;         // length of one frame, 0 = not known yet
        private bool _muted;
        private System.Windows.Forms.Timer? _rightClickTimer;
        private bool _rightButtonWasDown;
        private bool _shownPlaying;
        // The muted symbol is red. There is no setting for it yet: a setting would only have to
        // change this value.
        private bool _mutedSymbolIsRed = true;
        private bool _videoCheckDone;
        private long _playingSinceTicks;
        private bool _leftButtonWasDown;
        private long _lastClickTicks;
        private Point _lastClickPosition;

        // Double-clicking the video toggles full screen. There is no setting for it yet.
        private bool _doubleClickTogglesFullScreen = true;
        private bool _menuWasOpen;

        // The mouse pointer is hidden over the video after it has been still for a while. There
        // is no setting for it yet: a setting would only have to change these two values.
        private bool _hideCursorWhenIdle = true;
        private const int CursorHideDelayMs = 3000;
        private static Cursor? _blankCursor;
        private bool _cursorHidden;
        // Starts at the current position, so the pointer is hidden from the start until it moves or clicks.
        private Point _lastCursorPosition = Cursor.Position;
        private long _lastCursorActivityTicks;
        private bool _fullScreen;
        private FormWindowState _windowStateBeforeFullScreen;

        // True for a web address or other stream location that LibVLC can open, as opposed to a
        // file on disk. A path such as C:\video.mp4 is not a stream.
        public static bool TryGetStreamUri(string text, out Uri? uri)
        {
            string[] schemes = { "http", "https", "rtsp", "rtmp", "mms" };
            if (Uri.TryCreate(text.Trim(), UriKind.Absolute, out uri) && schemes.Contains(uri.Scheme))
            {
                return true;
            }
            uri = null;
            return false;
        }

        // libraryPath: what the file is called in the library (read marks and resume points, MediaPlayerForm.Library.cs).
        // It differs from filePath when the explorer has unpacked the file from an archive to play it.
        public MediaPlayerForm(string filePath, string? libraryPath = null)
        {
            InitializeComponent();
            // While paused, one notch of the wheel over the seek bar steps one frame, as it does elsewhere in the window (PreFilterMessage).
            // The TrackBar's own wheel handling moves it by a few slider units, which is far less than a frame in a short clip.
            trkSeek.MouseWheel += (_, e) =>
            {
                if (_paused && CanSeek && !_trimming && e.Delta != 0)
                {
                    QueueWheelStep(e.Delta > 0 ? 1 : -1);
                    ((HandledMouseEventArgs)e).Handled = true;
                }
            };
            lblTime.MouseEnter += (_, _) => { _timeHover = true; RefreshTimeLabel(); };
            lblTime.MouseLeave += (_, _) => { _timeHover = false; RefreshTimeLabel(); };
            InitJumpToTime();
            InitControlPanel();
            InitFrameStepping();
            InitStreamInfo();
            InitTuneControls();
            InitBookmarkButton();
            InitRecordButton();
            foreach (TextBox box in new[] { txtStartAt, txtEndAt, txtFadeIn, txtFadeOut })
            {
                TextBoxStyle.Apply(box);   // a little space before the text; Tab into a box selects all of its text
            }
            InitChapterControls();
            InitTrimControls();
            InitSpeedBox();
            InitStreamQuality();
            StyleMenu(menuVideo);
            _filePath = filePath;
            _libraryPath = libraryPath ?? filePath;
            _isStream = TryGetStreamUri(filePath, out Uri? uri);
            Text = _isStream ? uri!.Host : DvdSupport.IsDvdPath(filePath) ? DvdSupport.Title(filePath) : Path.GetFileName(filePath);
            // A stream cannot be seeked or stepped back: the seek bar is of no use.
            ApplySeekState();
            ShowLoading("Loading the video engine...");
        }

        // The first start after a while can take 20 seconds or more (Windows Defender scans the LibVLC files),
        // so the video area says what is going on until the file plays. There is no setting for it yet.
        private Label? _loadingLabel;

        // How a message in the video area looks (2026-11-12): true = a black box around the text only, in the middle of the video area, so a picture
        // that already plays stays visible around it; false = the whole video area is covered in black (the way it was before). There is no setting
        // for it: change this value to go back.
        private static readonly bool MessageAsBox = true;

        private void ShowLoading(string text, bool slowHint = true)
        {
            if (_loadingLabel == null)
            {
                _loadingLabel = new Label
                {
                    Dock = MessageAsBox ? DockStyle.None : DockStyle.Fill,
                    BackColor = Color.Black,
                    ForeColor = Color.Gainsboro,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font(Font.FontFamily, Font.Size * 1.4f),
                    UseMnemonic = false,
                };
                Controls.Add(_loadingLabel);
                videoView.SizeChanged += (_, _) => PositionLoadingLabel();   // the box stays in the middle when the window changes size
            }
            _loadingText = text;
            ApplyLoadingText();
            _loadingLabel.Visible = true;
            _loadingLabel.BringToFront();

            // Still waiting after a few seconds: say why (Windows checks the new files the first time).
            if (slowHint && _slowLoadTimer == null && !_slowLoadHint)
            {
                _slowLoadTimer = new System.Windows.Forms.Timer { Interval = SlowLoadHintDelayMs };
                _slowLoadTimer.Tick += (s, a) =>
                {
                    _slowLoadTimer?.Stop();
                    _slowLoadHint = true;
                    ApplyLoadingText();
                };
                _slowLoadTimer.Start();
            }
        }

        private const int SlowLoadHintDelayMs = 5000;
        private System.Windows.Forms.Timer? _slowLoadTimer;
        private bool _slowLoadHint;
        private string _loadingText = "";

        private void ApplyLoadingText()
        {
            if (_loadingLabel != null)
            {
                _loadingLabel.Text = _slowLoadHint
                    ? _loadingText + "\n\nStarting is taking longer than usual.\nYour security software is probably checking the program files. This is normal after an update,\nand the next start is usually much faster."
                    : _loadingText;
                PositionLoadingLabel();
            }
        }

        // The box (MessageAsBox): as large as its text needs (long texts wrap at 80 percent of the video area), in the middle of the video area.
        private void PositionLoadingLabel()
        {
            if (!MessageAsBox || _loadingLabel == null)
            {
                return;
            }

            Rectangle area = videoView.Bounds;
            int maxWidth = Math.Max(LogicalToDeviceUnits(200), area.Width * 8 / 10);
            Padding pad = new(LogicalToDeviceUnits(28), LogicalToDeviceUnits(18), LogicalToDeviceUnits(28), LogicalToDeviceUnits(18));
            _loadingLabel.Padding = pad;
            _loadingLabel.AutoSize = false;
            Size size = _loadingLabel.GetPreferredSize(new Size(maxWidth, 0));
            size.Width = Math.Min(size.Width, maxWidth);
            _loadingLabel.Bounds = new Rectangle(area.Left + (area.Width - size.Width) / 2, area.Top + (area.Height - size.Height) / 2, size.Width, size.Height);
        }

        // A message that must stay a little longer (the recording was saved) holds the hiding back until this time.
        private long _holdMessageUntilTicks;

        private void HideLoading()
        {
            long remaining = _holdMessageUntilTicks - Environment.TickCount64;
            if (remaining > 0)
            {
                _ = Task.Delay((int)remaining + 50).ContinueWith(_ => Post(HideLoading));
                return;
            }

            _slowLoadTimer?.Stop();
            _slowLoadTimer?.Dispose();
            _slowLoadTimer = null;
            _slowLoadHint = false;
            EndPressPlayHint();
            if (_loadingLabel != null)
            {
                _loadingLabel.Visible = false;
            }
        }

        // A file dragged from Windows Explorer can be dropped anywhere in the window and is played
        // instead of the current one. The Trim fields are cleared: their times belonged to the old file.
        private void MediaPlayerForm_DragEnter(object? sender, DragEventArgs e)
        {
            e.Effect = !_trimming && e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private async void MediaPlayerForm_DragDrop(object? sender, DragEventArgs e)
        {
            if (_player == null || _trimming || _restoringEnd
                || e.Data?.GetData(DataFormats.FileDrop) is not string[] { Length: > 0 } files || !File.Exists(files[0]))
            {
                return;
            }

            _quickSettingsOnce = true;   // dropped by hand: follows the quick settings of the Media menu
            await OpenAnotherAsync(files[0], files[0], fade: FadeKind.Track);
        }

        // Plays another file in this window: a file dropped on it, or one the explorer sends through the pipe (MediaPlayerForm.Pipe.cs).
        // checkList: false for a channel the user clicked in the channel list (an .m3u8 address there is a stream, not another list).
        // fade: Track or Channel when the user switches away from something that plays (the sound fades out first, if the settings want it).
        internal async Task OpenAnotherAsync(string path, string libraryPath, bool checkList = true, FadeKind fade = FadeKind.None)
        {
            MediaPlayer? player = _player;
            if (player == null || _trimming || _restoringEnd || BlockedByRecording(path))
            {
                return;
            }

            if (checkList)
            {
                if (await TryOpenChannelListAsync(path))
                {
                    return;
                }
                HideChannelList();   // something else is opened: the old list is of no use
            }

            await FadeBeforeSwitchAsync(player, fade);   // MediaPlayerForm.Fade.cs
            if (_player != player || IsDisposed)
            {
                return;
            }

            EndPreview(false);
            Media? oldMedia = _media;
            _media = null;
            _filePath = path;
            _libraryPath = libraryPath;
            _isStream = TryGetStreamUri(path, out Uri? uri);
            Text = _isStream ? uri!.Host : DvdSupport.IsDvdPath(path) ? DvdSupport.Title(path) : Path.GetFileName(path);
            _vlcSeekable = true;
            ApplySeekState();
            txtStartAt.Clear();
            txtEndAt.Clear();
            txtFadeIn.Text = "0";
            txtFadeOut.Text = "0";
            _lengthMs = 0;
            _frameMs = 0;
            _pendingSeekMs = -1;
            _endShownMs = -1;
            _lastSubtitleTrack = -1;
            _videoCheckDone = false;
            _playingSinceTicks = 0;
            await StopPlayerTask(player, () => oldMedia?.Dispose());
            for (int i = 0; i < 100 && PlayerBusy; i++)
            {
                await Task.Delay(50);   // another Stop is still running (Stop was clicked just before): Play must not meet it on the UI thread
            }
            // (_player is another one than player when the old one was stuck and has been replaced: see StopPlayerTask.)
            if (_player != null && !IsDisposed && await EnsureSidSupportAsync(false))
            {
                StartMedia();
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // The window may be made much smaller than the designer size, but not so small
            // that the control bar no longer fits.
            UpdateMinimumSize();

            // A trackbar draws its channel and thumb a little above the middle of its own area, so the two sliders looked too
            // high next to the buttons. Moving them down lines the middle of the channel up with the middle of the buttons.
            int sliderDrop = LogicalToDeviceUnits(SliderDropPixels);
            trkSeek.Top += sliderDrop;
            trkVolume.Top += sliderDrop;
        }

        private const int SliderDropPixels = 6;

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            OpenTimingLog.Write($"Player window shown, preload {(_loadTask == null ? "NOT started yet" : _loadTask.IsCompleted ? "already done" : "still running")}");

            if (_settings.StartFullScreenForVideo && !IsAudioFile(_filePath) && !_editOnce)   // edit mode is never full screen
            {
                SetFullScreen(true);
            }

            try
            {
                await PreloadAsync();
            }
            catch (Exception ex)
            {
                _loadTask = null;   // allow a new try the next time
                if (!IsDisposed)
                {
                    HideLoading();
                    MessageBox.Show(this, $"The video engine (LibVLC) could not be loaded.\n\n{ex.Message}", AppName,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                }
                return;
            }

            // The window may have been closed while LibVLC was loading.
            if (IsDisposed || _libVlc == null)
            {
                return;
            }

            // A SID file needs a plugin from VLC the first time (SidPluginSetup).
            if (!await EnsureSidSupportAsync(true))
            {
                if (!IsDisposed)
                {
                    Close();
                }
                return;
            }
            if (IsDisposed || _libVlc == null)
            {
                return;
            }

            // A visualization needs an engine of its own (see MediaPlayerForm.Visualization.cs).
            LibVLC engine = _libVlc!;
            if (ActiveVisualization() != null)
            {
                engine = _ownLibVlc = await CreateOwnEngineAsync() ?? engine;
                if (IsDisposed)
                {
                    DisposeOwnEngine();
                    return;
                }
            }
            OpenTimingLog.Write("Engine and SID check ready, attaching the player");
            ShowLoading("Opening the file...");
            AttachPlayer(engine);
            Application.AddMessageFilter(this);

            // The video window of LibVLC does not pass mouse clicks on to the form, so watch the
            // right mouse button ourselves and open the menu when it is released over the video.
            _rightClickTimer = new System.Windows.Forms.Timer { Interval = 30 };
            _rightClickTimer.Tick += (s, a) =>
            {
                // This timer ticks every 30 ms, so a long gap means the UI thread was busy (window not responding).
                long nowTicks = System.Diagnostics.Stopwatch.GetTimestamp();
                if (_lastUiTickTimestamp != 0)
                {
                    long gapMs = (nowTicks - _lastUiTickTimestamp) * 1000 / System.Diagnostics.Stopwatch.Frequency;
                    if (gapMs >= 500)
                    {
                        OpenTimingLog.Write($"UI thread was blocked for {gapMs} ms");
                    }
                }
                _lastUiTickTimestamp = nowTicks;
                CheckRightClick();
                CheckLeftClick();
                CheckCursorIdle();
                if (!PlayerBusy)
                {
                    CheckPlayerState();   // asks LibVLC a lot: not while a Stop runs (see StopPlayerTask)
                }
            };
            _rightClickTimer.Start();
            StartUiWatchdog();

            _player!.Volume = trkVolume.Value;
            // An .m3u / .m3u8 address that is a list of channels shows the list instead of playing.
            if (!await TryOpenChannelListAsync(_filePath) && !IsDisposed)
            {
                StartMedia();
            }
            ProcessPendingPipeCommands();   // the explorer asked for another file while the engine was loading
        }

        // The timer above ticks on the UI thread every 30 ms. A second thread watches it: if the ticks stop for more than 5 seconds the window is frozen,
        // and the timing log says so (the last lines before it show what the program was doing). A freeze that never ends is otherwise not logged at all.
        private System.Threading.Timer? _watchdog;
        private bool _watchdogReported;

        private void StartUiWatchdog()
        {
            _watchdog = new System.Threading.Timer(_ =>
            {
                long last = Volatile.Read(ref _lastUiTickTimestamp);
                if (last == 0)
                {
                    return;
                }
                long gapMs = (System.Diagnostics.Stopwatch.GetTimestamp() - last) * 1000 / System.Diagnostics.Stopwatch.Frequency;
                if (gapMs > 5000)
                {
                    if (!_watchdogReported)
                    {
                        _watchdogReported = true;
                        OpenTimingLog.Write($"WATCHDOG: the UI thread has not answered for {gapMs} ms");
                    }
                }
                else if (gapMs < 1000)
                {
                    _watchdogReported = false;
                }
            }, null, 2000, 2000);
        }

        // Makes the player (on the engine lib) and connects its events and the video window. Used when the window
        // opens, and again when a new visualization needs a new engine.
        private void AttachPlayer(LibVLC lib)
        {
            _activeLib = lib;
            RetireVideoHost();   // MediaPlayerForm.StrayWindow.cs
            _player = new MediaPlayer(lib);
            MediaPlayer mine = _player;   // the handlers below compare with this one (the sender of a LibVLCSharp event is not the player itself)
            // Timing log: when LibVLC reports the first steps of opening (these events come on LibVLC's own threads).
            _player.Opening += (s, a) => OpenTimingLog.Write($"LibVLC: Opening ({_openWatch?.ElapsedMilliseconds} ms after Play was called)");
            _player.Playing += (s, a) =>
            {
                if (_openWatch is { IsRunning: true })
                {
                    OpenTimingLog.Write($"LibVLC: Playing, {_openWatch.ElapsedMilliseconds} ms after Play was called");
                }
            };
            _player.TimeChanged += (s, a) =>
            {
                if (_openWatch is { IsRunning: true } && a.Time > 0)
                {
                    OpenTimingLog.Write($"LibVLC: first picture/time update (position {a.Time} ms), {_openWatch.ElapsedMilliseconds} ms after Play was called");
                    _openWatch.Stop();
                }
            };
            // Without this the native video window swallows the mouse, and no right-click menu opens.
            _player.EnableMouseInput = false;
            // The events of a player that was given up (see StopPlayerTask) must not change what the new one shows: each handler checks that its player is still the current one.
            _player.Playing += (s, a) => Post(() =>
            {
                if (!ReferenceEquals(mine, _player))
                {
                    return;
                }
                HideLoading();
                if (_restoringEnd)
                {
                    return;
                }
                _playlistFailsInRow = 0;   // an item plays: the "nothing plays" check of a repeating playlist starts again
                _paused = false;
                _stepTimeMs = -1;
                HideExact();
                ShowPlayPause(true);
                ApplyAudioState();
                if (_startPausedPending)
                {
                    _startPausedPending = false;
                    _ = PauseOnFirstPictureAsync(mine);
                }
            });
            _player.Paused += (s, a) => Post(() =>
            {
                if (!ReferenceEquals(mine, _player) || _restoringEnd)
                {
                    return;
                }
                _paused = true;
                ShowPlayPause(false);
                if (_player != null && !PlayerBusy)
                {
                    UpdateTime(_player.Time);
                }
                SavePosition(false);   // where the user paused (after the first 60 seconds of playing)
            });
            _player.Stopped += (s, a) => Post(() =>
            {
                if (!_restoringEnd && ReferenceEquals(mine, _player))
                {
                    ShowStopped();
                }
            });
            _player.EndReached += (s, a) => Post(() =>
            {
                if (ReferenceEquals(mine, _player))
                {
                    OnEndReached();
                }
            });
            _player.EncounteredError += (s, a) => Post(() =>
            {
                if (ReferenceEquals(mine, _player) && _playlistMode && !_restoringEnd)
                {
                    OnPlaylistItemFailed(_channelIndex, "The file could not be played. It may be damaged or in a format the player does not support.");
                }
                else if (ReferenceEquals(mine, _player) && !_playlistMode && !_isStream && !_restoringEnd && _recorder == null && !_previewing)
                {
                    ShowOpenFailed();   // a file (or DVD) that LibVLC cannot open: say so, instead of "Opening the file..." for ever
                }
            });
            _player.SeekableChanged += (s, a) => Post(() =>
            {
                _vlcSeekable = a.Seekable != 0;
                ApplySeekState();
            });
            _player.LengthChanged += (s, a) => Post(() =>
            {
                if ((_paused && _stepTimeMs >= 0 || _skipHolding) && _lengthMs > 0 && !IsRecordingPlayback)
                {
                    return;   // stepping a paused MP3 (or scanning with a skip button) without a seek table: LibVLC's length estimate changes with every seek, the length shown stays
                }
                bool lengthKnown = _lengthMs > 0;
                _lengthMs = IsRecordingPlayback ? RecordedMs() : a.Length;   // the growing .ts file: LibVLC only knows its length from when it was opened
                if (!_restoringEnd)
                {
                    // A paused MP3 without a seek table gets a new length estimate while it is stepped through: keep showing the
                    // stepped position then, not 0 (the label is not driven by LibVLC while paused).
                    UpdateTime(_paused && _stepTimeMs >= 0 ? _stepTimeMs : lengthKnown ? _labelTimeMs : 0);   // (a new length for a file that plays: the position stays)
                }
            });
            // While paused the label is driven by seeking and frame stepping, not by LibVLC.
            _player.TimeChanged += (s, a) => Post(() =>
            {
                if (!ReferenceEquals(mine, _player))
                {
                    return;
                }
                if (a.Time > 0)
                {
                    _playlistItemPlayed = true;   // the item really plays (a damaged file "ends" at once instead)
                }
                if (!_paused)
                {
                    UpdateTime(a.Time);
                }
                if (PlayerBusy)
                {
                    return;   // the rest asks LibVLC (see StopPlayerTask)
                }
                ApplyAudioState();
                ApplyResume();
            });
            videoView.MediaPlayer = _player;
        }

        // "Play Media Files Automatically" is off: stop the file on its first picture. Pausing right when it starts shows no picture at all
        // (measured with LibVLC: the player is paused with nothing on the screen), but a single step forward from there draws the first
        // frame. The user may have pressed Play already; then nothing is done.
        private async Task PauseOnFirstPictureAsync(MediaPlayer started)
        {
            // LibVLC sometimes ignores a pause that comes just as the file starts (seen when the engine was loaded already and the
            // file opens very fast): the file then plays on. So the pause is repeated until it has taken effect (at most 5 times).
            for (int attempt = 0; attempt < 5; attempt++)
            {
                started.SetPause(true);
                await Task.Delay(300);
                if (!ReferenceEquals(started, _player) || IsDisposed)
                {
                    return;
                }
                if (!started.IsPlaying && _paused)
                {
                    started.NextFrame();
                    ShowPressPlayHint();
                    return;
                }
            }
        }

        // The message in the middle of the picture (the same black box as "Opening the file...") that says what to do. It goes away when the file
        // plays, when the user presses a key or a mouse button anywhere in the program, or after 5 seconds. In full screen the control bar is
        // shown meanwhile, as if the pointer were at the bottom edge (see UpdateFloatingBar).
        private bool _pressPlayVisible;
        private System.Windows.Forms.Timer? _pressPlayTimer;
        private PressPlayFilter? _pressPlayFilter;

        private bool _editFile;   // the file in the window was opened in edit mode (--edit)

        private void ShowPressPlayHint()
        {
            if (_editFile) return;   // edit mode: the picture is the point, the message would only cover it
            ShowLoading("Press Play to start the media file", slowHint: false);
            _pressPlayVisible = true;
            if (_fullScreen)
            {
                _barActiveTicks = Environment.TickCount64;
                SetBarShown(true);
            }
            if (_pressPlayTimer == null)
            {
                _pressPlayTimer = new System.Windows.Forms.Timer { Interval = 5000 };
                _pressPlayTimer.Tick += (s, a) => HideLoading();
            }
            _pressPlayTimer.Stop();
            _pressPlayTimer.Start();
            if (_pressPlayFilter == null)
            {
                _pressPlayFilter = new PressPlayFilter(() => Post(HideLoading));
                Application.AddMessageFilter(_pressPlayFilter);
            }
        }

        private void EndPressPlayHint()
        {
            _pressPlayVisible = false;
            _pressPlayTimer?.Stop();
            if (_pressPlayFilter != null)
            {
                Application.RemoveMessageFilter(_pressPlayFilter);
                _pressPlayFilter = null;
            }
        }

        // Calls "dismiss" for a key or a mouse button pressed anywhere in the program.
        private sealed class PressPlayFilter(Action dismiss) : IMessageFilter
        {
            public bool PreFilterMessage(ref Message m)
            {
                const int WM_KEYDOWN = 0x0100, WM_SYSKEYDOWN = 0x0104, WM_LBUTTONDOWN = 0x0201, WM_RBUTTONDOWN = 0x0204;
                if (m.Msg is WM_KEYDOWN or WM_SYSKEYDOWN or WM_LBUTTONDOWN or WM_RBUTTONDOWN)
                {
                    dismiss();
                }
                return false;
            }
        }

        // Opens the file (or stream) and plays it. Also used to open a file again after a trim.
        // restart: the same file starts again (for a new visualization): the library and the resume offer are left alone.
        private void StartMedia(bool restart = false)
        {
            if (_player == null || _activeLib == null)
            {
                return;
            }

            EndSkipHold();   // a new start never begins in the middle of a fast play
            HideExact();
            UpdateFrameSteppingVisible();   // not for audio files
            UpdateSkipTips();
            _liveBaseMs = -1;   // a live stream counts its time from here (see UpdateTime)
            OpenTimingLog.Write($"StartMedia: {OpenTimingLog.Describe(_filePath, _isStream)}{(restart ? " (restart)" : "")}");
            var stepWatch = System.Diagnostics.Stopwatch.StartNew();
            _audioStateApplied = 0;
            ResetFade();   // a new start never begins with the sound down (MediaPlayerForm.Fade.cs)
            _knownLengthMs = 0;
            ResetTunes();
            ResetChapters();
            ResetSpeed();
            if (!restart)
            {
                ResetAspectRatio();   // the shape is not remembered: a new file or channel starts with Default
            }
            ResetTracks();
            _vlcSeekable = true;
            ApplySeekState();
            ResetThumbnails();
            OpenTimingLog.Write($"StartMedia: reset done, {stepWatch.ElapsedMilliseconds} ms");
            stepWatch.Restart();
            ShowCoverArt();
            UpdateSaveFrameButton();
            OpenTimingLog.Write($"StartMedia: cover art and save-frame button, {stepWatch.ElapsedMilliseconds} ms");
            stepWatch.Restart();
            // The quick settings (main window, Media menu) are read now, so a change made there counts for a window that is open already.
            bool quickSettings = !restart && _quickSettingsOnce;
            if (!restart)
            {
                _quickSettingsOnce = false;
            }
            AppSettings? quick = quickSettings ? AppSettings.Load() : null;
            _startPausedPending = false;
            if (!restart)
            {
                StartLibrary(quick is { AlwaysPlayFromStart: true });   // forget what was counted for the last file; offer to resume
            }
            // Includes the time the resume prompt waits for the user, if it is shown.
            OpenTimingLog.Write($"StartMedia: library/resume, {stepWatch.ElapsedMilliseconds} ms");
            stepWatch.Restart();
            if ((IsGifFile || IsWebpFile || IsDvd) && _trimVisible)
            {
                SetTrimVisible(false);   // a GIF or a DVD is not trimmed
            }
            if (!restart)
            {
                _editFile = _editOnce;   // edit mode lasts for this file: no "Press Play" hint on its first picture
                if (_editOnce)
                {
                    _editOnce = false;
                    ApplyEditMode();   // MediaPlayerForm.Pipe.cs
                }
            }
            // The disc menus need the mouse; everything else keeps the right-click menu of the video area.
            _player.EnableMouseInput = IsDvd;
            _media = CreateMedia(_activeLib, _filePath, _isStream);
            _mediaStartsAtEnd = false;
            _openWatch = System.Diagnostics.Stopwatch.StartNew();
            // Not playing automatically: it stops on its first picture (see the Playing handler). Not for a stream or a disc.
            // --start-paused (command line or pipe) asks for the same, for the first file only.
            bool paused = quick is { PlayAutomatically: false } || (!restart && _startPausedOnce);
            if (!restart) _startPausedOnce = false;
            _startPausedPending = paused && !_isStream && !IsDvd;
            EnsureVideoWindow();   // MediaPlayerForm.StrayWindow.cs
            _player.Play(_media);
            if (_isStream)
            {
                WatchForStrayVideoWindow(_player);
            }
            OpenTimingLog.Write($"StartMedia: Media created and Play called, {stepWatch.ElapsedMilliseconds} ms");

            if (!_isStream && Path.GetExtension(_filePath).Equals(".cda", StringComparison.OrdinalIgnoreCase))
            {
                ShowCdTrackInfo(_filePath);
            }

            if (!_isStream && SidPluginSetup.IsSidFile(_filePath))
            {
                _ = ShowSidLengthAsync(_filePath);
                _ = LoadSidInfoAsync(_filePath);
            }
        }

        // LibVLC cannot tell how long a SID tune is: look it up (SidSongLengths). An unknown length
        // is left blank. Only the time label and the progress bar use it, not seeking or trimming.
        private async Task ShowSidLengthAsync(string path)
        {
            SidTunes? tunes = await SidSongLengths.FindTunesAsync(path);
            if (tunes != null && !IsDisposed && path == _filePath && _lengthMs <= 0)
            {
                _tuneLengths = tunes.Lengths;
                if (!_tuneChecked)
                {
                    _tuneIndex = tunes.StartSong - 1;   // until LibVLC says which tune plays
                }
                ApplyTune();
            }
        }

        // An audio file has no picture of its own, so LibVLC shows black. If the file has embedded
        // cover art (e.g. an MP3 with an album picture), show that over the video area instead.
        private static readonly string[] AudioExtensions = { ".mp3", ".flac", ".m4a", ".aac", ".ogg", ".oga", ".opus", ".wma", ".wav", ".aif", ".aiff", ".cda" };

        // Whether the user can jump around in the file: not in a stream, not in SID music (the plugin only
        // plays on) and not in anything else LibVLC reports as not seekable. When it is false the seek
        // bar is read-only (it still shows the progress) and frame stepping and trimming are off.
        private bool CanSeek => !_isStream && !SidPluginSetup.IsSidFile(_filePath) && _vlcSeekable;

        private void ApplySeekState()
        {
            // What can never work for this file is hidden: no seek bar for a stream or for SID music (a file that only plays on).
            // This runs again for every file opened in the window (drop, explorer).
            trkSeek.Enabled = CanSeek;
            trkSeek.Visible = !_isStream && !SidPluginSetup.IsSidFile(_filePath);
            UpdateRecordButton();
            _skipShown = CanSeek;
            if (btnSkipBack != null && btnSkipForward != null)
            {
                btnSkipBack.Visible = btnSkipForward.Visible = _skipShown;
                btnSkipBack.Enabled = btnSkipForward.Enabled = _skipShown;
            }
            if (speedBox != null)
            {
                speedBox.Visible = CanSeek;
                speedBox.Enabled = CanSeek;
            }
            LayoutControlBar();
        }

        // Audio files do not open in full screen mode, even when the setting asks for it for video.
        // SID music has no picture either.
        private bool IsAudioFile(string path)
        {
            return !_isStream && (SidPluginSetup.IsSidFile(path)
                || AudioExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase));
        }

        private void ShowCoverArt()
        {
            Image? old = picCover.Image;
            picCover.Image = null;
            picCover.Visible = false;
            old?.Dispose();

            HideTrackInfo();
            if (_isStream || !AudioExtensions.Contains(Path.GetExtension(_filePath), StringComparer.OrdinalIgnoreCase))
            {
                return;
            }

            // A visualization takes the place of the cover art.
            bool wantPicture = ActiveVisualization() == null;
            try
            {
                using TagLib.File tags = TagLib.File.Create(_filePath);
                ShowTrackInfo(tags.Tag.FirstPerformer ?? tags.Tag.FirstAlbumArtist, tags.Tag.Title, tags.Tag.Album);

                if (wantPicture && tags.Tag.Pictures.Length > 0)
                {
                    // Prefer the front cover; otherwise take the first picture.
                    TagLib.IPicture picture = tags.Tag.Pictures.FirstOrDefault(p => p.Type == TagLib.PictureType.FrontCover) ?? tags.Tag.Pictures[0];
                    using MemoryStream stream = new(picture.Data.Data);
                    using Image loaded = Image.FromStream(stream);
                    picCover.Image = new Bitmap(loaded);   // a copy: the stream is closed when this method ends
                    picCover.Visible = true;
                    return;
                }
            }
            catch (Exception)
            {
                // No readable tags or picture: the folder's picture is tried, else the black video area stays.
            }

            if (wantPicture)
            {
                _ = ShowFolderCoverAsync(_filePath);
            }
        }

        // The file has no cover art inside it: show its picture file, else the picture of its folder (FolderCoverFinder, the same as the explorer shows).
        // Looked for in the background: the folder may be on a slow drive.
        private async Task ShowFolderCoverAsync(string path)
        {
            // The file's own picture (chosen in the explorer, or <name>.jpg beside it) comes before the folder's.
            Bitmap? cover = await Task.Run(() =>
            {
                Bitmap? own = FolderCoverFinder.FindForFile(path, out bool noPicture);
                return own ?? (noPicture ? null : FolderCoverFinder.Find(path));
            });
            if (cover == null)
            {
                return;
            }
            if (IsDisposed || path != _filePath || picCover.Image != null || ActiveVisualization() != null)
            {
                cover.Dispose();   // another file or a visualization came meanwhile
                return;
            }

            picCover.Image = cover;
            picCover.Visible = true;
            UpdateSaveFrameButton();
        }

        // LibVLC creates its audio output when playback starts and can ignore a volume or mute set
        // before that, which left some files silent. So the volume and mute state of the controls
        // are set once more when the file is playing, and again at its first time update.
        private void ApplyAudioState()
        {
            if (_player == null || _audioStateApplied >= 2 || _restoringEnd || _previewing)
            {
                return;
            }

            if (_audioKick && _paused)
            {
                return;   // wait until the video plays on
            }

            _audioStateApplied++;
            _player.Volume = FadedVolume();   // (the slider value, unless a fade has the sound down)            if (_audioKick)
            {
                // After the restart that shows the last frame (OnEndReached) the sound stayed off until the user pressed Mute and
                // then Unmute: setting the same state again does nothing, so flip it first, as that does.
                _audioKick = false;
                _player.Mute = !_muted;
            }
            _player.Mute = _muted;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            // SplitMediaFiles is replacing the file and the player waits for it.
            if (_trimming)
            {
                e.Cancel = true;
                CancelCloseFade();
                MessageBox.Show(this, "The file is being trimmed. Wait until SplitMediaFiles is ready, or cancel it there.", AppName,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // A recording runs: ask first (it is stopped and saved before the window closes).
            if (CancelCloseWhileRecording())
            {
                e.Cancel = true;
                CancelCloseFade();
                return;
            }

            // The sound fades out first (MediaPlayerForm.Fade.cs); the window closes again when that is done.
            if (FadeBeforeClose(e.CloseReason))
            {
                e.Cancel = true;
                return;
            }

            SavePosition(true);   // before the player is released: where the user stopped
            ReportClosed();
            _pipe?.Dispose();
            EndPreview(false);
            _previewTimer?.Dispose();
            _previewTimer = null;
            DisposeThumbnails();
            DisposeChannelList();
            Application.RemoveMessageFilter(this);
            _rightClickTimer?.Dispose();
            _rightClickTimer = null;
            _watchdog?.Dispose();
            _watchdog = null;

            // Detach and release the player on a worker thread: stopping LibVLC from the
            // UI thread can deadlock.
            MediaPlayer? player = _player;
            Media? media = _media;
            LibVLC? ownEngine = _ownLibVlc;
            _player = null;
            _media = null;
            _ownLibVlc = null;
            videoView.MediaPlayer = null;
            if (player != null || ownEngine != null)
            {
                Task.Run(() =>
                {
                    player?.Stop();
                    player?.Dispose();
                    media?.Dispose();
                    ownEngine?.Dispose();
                });
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_trimming)
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }
            if (keyData == Keys.F1)
            {
                HelpFiles.OpenHelp(AppName);
                return true;
            }
            // F8 (alone) hides / shows the channel list or the playlist, also while typing in its filter box.
            if (keyData == Keys.F8 && _channels != null)
            {
                SetChannelListShown(!_channelListShown);
                return true;
            }
            // Typing in the filter box of the channel list: the keys are for the text, not for the player.
            if (HandleChannelFilterKey(keyData, out bool filterKeyHandled))
            {
                return filterKeyHandled || base.ProcessCmdKey(ref msg, keyData);
            }
            if (HandleChannelListKey(keyData))
            {
                return true;
            }
            if (IsDvd && HandleDvdKey(keyData))
            {
                return true;
            }
            if (keyData == Keys.Space)
            {
                TogglePlayPause();
                return true;
            }
            // K (as on YouTube) and the Pause key also toggle play / pause; K not while typing in a text box.
            if (keyData == Keys.Pause || keyData == Keys.K && !(ActiveControl is TextBoxBase { Visible: true }))
            {
                TogglePlayPause();
                return true;
            }
            if (keyData == Keys.PageUp && (_tuneCount > 1 || TrackSkipping) && RestartIfPlayedAWhile())
            {
                return true;
            }
            if (keyData is Keys.PageUp or Keys.PageDown && _tuneCount > 1)
            {
                ChangeTune(_tuneIndex + (keyData == Keys.PageDown ? 1 : -1));
                return true;
            }
            if (keyData is Keys.PageUp or Keys.PageDown && TrackSkipping)
            {
                SkipTrack(keyData == Keys.PageDown ? 1 : -1);   // the explorer's playlist: previous / next track
                return true;
            }
            if (keyData is Keys.Left or Keys.Right && _paused && CanSeek)
            {
                StepFrame(keyData == Keys.Right ? 1 : -1);
                return true;
            }
            // N / P: next / previous chapter, only for a file that has chapters (and not while typing in a text box).
            if (keyData is Keys.N or Keys.P && ChaptersAvailable && !(ActiveControl is TextBoxBase { Visible: true }))
            {
                GoToChapter(keyData == Keys.N ? 1 : -1);
                return true;
            }
            // + / -: faster / slower (] and [ too), Backspace: normal speed; not while typing in a text box.
            if (SpeedAvailable && !(ActiveControl is TextBoxBase { Visible: true }))
            {
                if (keyData is Keys.Oemplus or Keys.Add or Keys.OemCloseBrackets)
                {
                    StepSpeed(+1);
                    return true;
                }
                if (keyData is Keys.OemMinus or Keys.Subtract or Keys.OemOpenBrackets)
                {
                    StepSpeed(-1);
                    return true;
                }
                if (keyData == Keys.Back)
                {
                    ResetSpeed();
                    return true;
                }
            }
            // M (as on YouTube): mute / unmute, the same as the Mute button; not while typing in a text box.
            if (keyData == Keys.M && !(ActiveControl is TextBoxBase { Visible: true }))
            {
                btnMute_Click(null, EventArgs.Empty);
                return true;
            }
            // A: the next aspect ratio (Default, 16:9, 4:3, ...), not while typing in a text box.
            if (keyData == Keys.A && AspectAvailable && !(ActiveControl is TextBoxBase { Visible: true }))
            {
                NextAspectRatio();
                return true;
            }
            if (keyData == Keys.C)
            {
                ToggleSubtitles();
                return true;
            }
            if (keyData == Keys.S)
            {
                SaveFrame();
                return true;
            }
            if (keyData == (Keys.Control | Keys.D))
            {
                AddBookmark();   // a bookmark for the file explorer (the usual key for it)
                return true;
            }
            if (keyData == Keys.F || keyData == (Keys.Alt | Keys.Enter))
            {
                SetFullScreen(!_fullScreen);
                return true;
            }
            // X alone closes the player window (like Escape, in every view), except while typing in a visible text box
            // (a hidden group box can still be the ActiveControl).
            if (keyData == Keys.X && !(ActiveControl is TextBoxBase { Visible: true }))
            {
                Close();
                return true;
            }
            if (keyData == Keys.Escape && _fullScreen)
            {
                SetFullScreen(false);
                return true;
            }
            // Escape hides the group box that has the focus; when none of them has it, all of them.
            if (keyData == Keys.Escape && (_panelVisible || _trimVisible || _streamInfoVisible))
            {
                if (_streamInfoVisible && _grpStreamInfo != null && IsInside(ActiveControl, _grpStreamInfo))
                {
                    SetStreamInfoVisible(false);
                }
                else if (_panelVisible && IsInside(ActiveControl, grpControlPanel))
                {
                    SetPanelVisible(false);
                }
                else if (_trimVisible && IsInside(ActiveControl, grpTrim))
                {
                    SetTrimVisible(false);
                }
                else
                {
                    SetPanelVisible(false);
                    SetTrimVisible(false);
                    SetStreamInfoVisible(false);
                }
                return true;
            }
            // Third: a visualization that is on is turned off.
            if (keyData == Keys.Escape && ActiveVisualization() != null)
            {
                SetVisualization("none");
                return true;
            }
            // Fourth: with nothing left to leave, hide or turn off, Escape closes the window.
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private static bool IsInside(Control? control, Control container)
        {
            for (Control? c = control; c != null; c = c.Parent)
            {
                if (c == container)
                {
                    return true;
                }
            }
            return false;
        }

        // While paused, the mouse wheel anywhere in the window steps one frame (wheel up =
        // forward, wheel down = back), except over the seek bar and the volume slider, which
        // keep using the wheel themselves.
        public bool PreFilterMessage(ref Message m)
        {
            const int WM_MOUSEWHEEL = 0x020A;
            if (m.Msg != WM_MOUSEWHEEL || !_paused || !CanSeek || _trimming || ActiveForm != this)
            {
                return false;
            }

            Point cursor = Cursor.Position;
            if (!Bounds.Contains(cursor) || IsOver(trkSeek, cursor) || IsOver(trkVolume, cursor))
            {
                return false;
            }

            int delta = (short)((long)m.WParam >> 16);
            if (delta != 0)
            {
                QueueWheelStep(delta > 0 ? 1 : -1);
            }
            return true;
        }

        private static bool IsOver(Control control, Point screenPoint)
        {
            return control.Visible && control.RectangleToScreen(control.ClientRectangle).Contains(screenPoint);
        }

        // A fast wheel sends many notches in a moment. Seeking for each of them flooded LibVLC, which then stopped answering (the picture
        // froze until Play), so the notches are added up and applied as one seek at most every 80 ms. One slow notch still moves one frame.
        private int _wheelSteps;
        private System.Windows.Forms.Timer? _wheelTimer;

        private void QueueWheelStep(int direction)
        {
            _wheelSteps += direction;
            if (_wheelTimer == null)
            {
                _wheelTimer = new System.Windows.Forms.Timer { Interval = 80 };
                _wheelTimer.Tick += (_, _) =>
                {
                    _wheelTimer!.Stop();
                    int steps = _wheelSteps;
                    _wheelSteps = 0;
                    if (steps != 0 && _paused)
                    {
                        StepFrame(steps);
                    }
                };
            }
            if (!_wheelTimer.Enabled)
            {
                StepFrame(_wheelSteps);   // the first notch is applied at once
                _wheelSteps = 0;
                _wheelTimer.Start();
            }
        }

        // Steps one frame by seeking one frame length from the tracked time. LibVLC can only
        // step forward natively, and this way both directions behave the same.
        private void StepFrame(int direction)
        {
            if (_player == null || !CanSeek)
            {
                return;
            }

            if (ExactMode)
            {
                ExactStepAsync(direction);   // the frames come from FFmpeg (MediaPlayerForm.ExactSteps.cs)
                return;
            }
            StepFrameNormal(direction);
        }

        private const double AudioStepMs = 500;   // one step of the wheel / Left / Right while an audio file is paused

        private void StepFrameNormal(int direction)
        {
            if (_player == null || !CanSeek)
            {
                return;
            }

            if (_stepTimeMs < 0)
            {
                _stepTimeMs = _player.Time;
            }

            // An audio file has no frames: a step is half a second.
            double frameMs = IsAudioFile(_filePath) ? AudioStepMs : GetFrameMs();
            // A seek into the last frames of a GIF ends playback in LibVLC, and a stopped player ignores every further seek
            // (the wheel then seemed dead until Stop and Play). So stepping a GIF forward stops three frames before the end.
            long lastMs = Math.Max(_lengthMs - 1, 0);
            if (IsGifFile || IsWebpFile)
            {
                lastMs = Math.Max(_lengthMs - (long)(frameMs * 3) - 1, 0);
            }
            double target = _stepTimeMs + direction * frameMs;
            if (IsAudioFile(_filePath))
            {
                // The first step goes to the next (or previous) whole half second, so it can be anything from 1 ms to 0.5 s; every step after
                // that is a whole half second. (A position from the seek bar is off the grid too: the next step lands on it.)
                long half = (long)AudioStepMs;
                target = direction > 0
                    ? (Math.DivRem(_stepTimeMs, half, out _) + 1) * half + (direction - 1) * half
                    : (Math.DivRem(_stepTimeMs + half - 1, half, out _) - 1) * half + (direction + 1) * half;
            }
            long newStep = (long)Math.Clamp(target, 0, lastMs);
            if (newStep == _stepTimeMs && (IsGifFile || IsWebpFile))
            {
                return;   // already at the first or last picture: a fast wheel kept seeking to the same spot, and LibVLC then ended the playback
            }
            _stepTimeMs = newStep;
            _player.Time = _stepTimeMs;
            UpdateTime(_stepTimeMs);
        }

        private double GetFrameMs()
        {
            if (_frameMs <= 0 && _media != null)
            {
                try
                {
                    foreach (MediaTrack track in _media.Tracks)
                    {
                        if (track.TrackType == TrackType.Video && track.Data.Video.FrameRateNum > 0 && track.Data.Video.FrameRateDen > 0)
                        {
                            _frameMs = 1000.0 * track.Data.Video.FrameRateDen / track.Data.Video.FrameRateNum;
                            break;
                        }
                    }
                }
                catch (Exception)
                {
                    // The frame rate is not known (yet): use the fallback below.
                }
            }
            return _frameMs > 0 ? _frameMs : 40;   // 25 fps if the real rate is unknown
        }

        // Full screen hides the border and the control bar. Space still toggles play/pause.
        private void SetFullScreen(bool fullScreen)
        {
            if (fullScreen == _fullScreen)
            {
                return;
            }

            _fullScreen = fullScreen;
            if (fullScreen)
            {
                _windowStateBeforeFullScreen = WindowState;
                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                FormBorderStyle = FormBorderStyle.Sizable;
                WindowState = _windowStateBeforeFullScreen;
            }
            SetFloatingBar(fullScreen);   // MediaPlayerForm.FloatingBar.cs
            grpTrim.Visible = _trimVisible && !fullScreen;
            grpControlPanel.Visible = _panelVisible && !fullScreen;
            if (_grpStreamInfo != null)
            {
                _grpStreamInfo.Visible = _streamInfoVisible && !fullScreen;
            }

            // Changing the border style makes a new window, which shows the normal pointer again: forget that it was
            // hidden, and count the pointer as idle already, so it is hidden again at once (until it moves or clicks).
            _cursorHidden = false;
            videoView.Cursor = Cursors.Default;
            _lastCursorPosition = Cursor.Position;
            _lastCursorActivityTicks = Environment.TickCount64 - CursorHideDelayMs;

            // A tooltip of a button that has just been hidden stays on the screen, as the mouse never leaves it.
            toolTip.Active = false;
            toolTip.Active = true;
        }

        // Stops the player on a worker thread (stopping on the UI thread can deadlock). While a Stop is running (_playerBusy) the UI thread must not
        // call into LibVLC either: LibVLC lets one thread in at a time, and its Stop needs the window to go on (it takes down the video window), so a
        // timer tick on the UI thread that waited for LibVLC froze the whole window for good (found 2026-11-12 with dotnet-stack: the UI thread in a
        // LibVLC call from the 30 ms timer, a worker in MediaPlayer.Stop). The timer and the posted player events check _playerBusy.
        private int _playerBusy;

        private bool PlayerBusy => Volatile.Read(ref _playerBusy) != 0;

        //
        // A Stop that never comes back (found 2026-11-13 on SVT1: after switching the subtitles on, the stream hung inside LibVLC, and then neither
        // Stop nor another channel worked, because every later Stop waited for the first one) is given StopTimeoutMs. After that the player is
        // abandoned: it is left to its worker (and disposed if it ever finishes), and a new MediaPlayer takes over the video window, with
        // the same address, stopped. So Stop and Play, or another channel, work again.
        private const int StopTimeoutMs = 6000;

        private async Task StopPlayerTask(MediaPlayer player, Action? alsoOnWorker = null)
        {
            Interlocked.Increment(ref _playerBusy);
            int settled = 0;   // 1 = the worker or the rescue has already taken this Stop off the busy count
            Task worker = Task.Run(() =>
            {
                try
                {
                    player.Stop();
                    alsoOnWorker?.Invoke();
                }
                finally
                {
                    if (Interlocked.Exchange(ref settled, 1) == 0)
                    {
                        Interlocked.Decrement(ref _playerBusy);
                    }
                }
            });

            if (await Task.WhenAny(worker, Task.Delay(StopTimeoutMs)) == worker)
            {
                await worker;
                return;
            }

            if (Interlocked.Exchange(ref settled, 1) == 0)
            {
                Interlocked.Decrement(ref _playerBusy);
                ReplaceStuckPlayer(player, worker);
            }
        }

        // The player did not stop in time: see StopPlayerTask. Runs on the UI thread.
        private void ReplaceStuckPlayer(MediaPlayer stuck, Task worker)
        {
            OpenTimingLog.Write($"STUCK: MediaPlayer.Stop did not finish in {StopTimeoutMs} ms, a new player takes over");
            // Whatever the old player does later, it is let go of without anyone waiting for it.
            _ = worker.ContinueWith(_ =>
            {
                try
                {
                    stuck.Dispose();
                }
                catch (Exception ex) when (ex is not OutOfMemoryException)
                {
                    // Nothing more to do for a player that was given up.
                }
            }, TaskScheduler.Default);

            if (IsDisposed || !ReferenceEquals(_player, stuck) || _activeLib == null)
            {
                return;
            }

            AttachPlayer(_activeLib);   // the old player is left in the video window by being replaced there
            UseFreshVideoWindow();   // the stuck one may still hold the video area: the new player gets a window of its own
            _player!.Volume = trkVolume.Value;
            if (!string.IsNullOrEmpty(_filePath))
            {
                _media = CreateMedia(_activeLib, _filePath, _isStream);
                _player.Media = _media;   // so that Play starts the same address again
            }
            _mediaStartsAtEnd = false;
            ShowStopped();
        }

        // LibVLC raises its events on its own threads: hand the work over to the UI thread.
        private void Post(Action action)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(action);
            }
        }

        // The play/pause button shows what a click will do: pause bars while playing, a play
        // triangle otherwise. It follows the real state of the player (see CheckPlayerState).
        private void ShowPlayPause(bool playing)
        {
            // A stream cannot be paused (it would jump to the live position on Play, which is a stop): while it
            // plays, the button shows the Play triangle, greyed out. Stop is the way to stop; then Play is on again.
            bool locked = playing && _isStream;
            bool showPause = playing && !locked;
            if (playing == _shownPlaying && locked == !btnPlayPause.Enabled)
            {
                return;
            }

            _shownPlaying = playing;
            btnPlayPause.Icon = showPause ? IconKind.Pause : IconKind.Play;
            btnPlayPause.Enabled = !locked;
            toolTip.SetToolTip(btnPlayPause, showPause ? "Pause (Space)" : locked ? "A live stream cannot be paused. Use Stop." : "Play (Space)");
        }

        // When a video has played to its end, LibVLC drops the picture and the player is "Ended":
        // nothing can be saved then, and Play does not restart it. So for a file, start it again
        // silently and pause on the last frame it can show. Play then starts from the beginning.
        private async void OnEndReached()
        {
            // The .ts file of a recording that was ended has played out (see FinishRecordingCoreAsync): the recording code takes it from here.
            if (_tsPlayedOut != null)
            {
                _tsPlayedOut.TrySetResult();
                return;
            }

            LibraryOnEnded();
            MediaPlayer? player = _player;

            // The stream that the player records through ended: the recording is over too (saved like one whose FFmpeg ended).
            if (_recorder is { InPlayer: true } && !_recordFinishing)
            {
                OnRecorderExited();
                return;
            }

            // The end of the .ts file of a recording that still grows: not an end. Start again where it was (MediaPlayerForm.Record.cs).
            if (IsRecordingPlayback && _recorder is { IsRunning: true } && !_recordFinishing)
            {
                _ = ReopenRecordingAsync();
                return;
            }

            // A file that another program still writes to (an MKV being made): the end of what exists so far is not the end.
            if (!_previewing && !_isStream && _recorder == null && IsGrowingFile(_filePath))
            {
                _ = ReopenGrowingFileAsync();
                return;
            }

            // A playlist of this player: the next item starts (after the last one the end action decides; see MediaPlayerForm.Playlist.cs).
            if (PlaylistItemEnded() || UserListItemEnded())
            {
                return;
            }

            // The explorer is told. If it runs a playlist it sends the next file: the end actions below are not used.
            if (!_previewing && ReportEnded())
            {
                if (player != null)
                {
                    _ = StopPlayerTask(player);   // let go of the file: the explorer may rename or move it at once
                }
                ShowStopped();
                return;
            }

            // Not for a stream: a channel that drops the connection is a failure, not "the file ended". The window stays (ShowStopped below).
            if (player != null && !_previewing && !_isStream && EffectiveEndAction == EndAction.ClosePlayer)
            {
                // Closed from the message loop, not from inside the LibVLC event.
                BeginInvoke(CloseWhenEnded);
                return;
            }

            if (player == null || _isStream)
            {
                ShowStopped();
                return;
            }

            // The Playback options decides what happens at the end (not while a preview plays).
            if (!_previewing && EffectiveEndAction == EndAction.Repeat)
            {
                RestartPlayback();
                return;
            }
            if (!_previewing && EffectiveEndAction == EndAction.BlackScreen)
            {
                _ = StopPlayerTask(player);
                ShowStopped();
                return;
            }

            // Show the end at once and keep it there: the player is started again behind the scenes.
            ShowEndCover();   // what the video area shows now, over it until the last picture is back
            _restoringEnd = true;
            _endShownMs = -1;
            _paused = true;
            _stepTimeMs = -1;
            ShowPlayPause(false);
            UpdateTime(player.Length > 0 ? player.Length : _lengthMs);

            bool wasMuted = _muted;
            try
            {
                player.Mute = true;
                await StopPlayerTask(player);
                if (_player != player)
                {
                    return;
                }

                // Start about a second before the end, so the first frame of the video is never on screen meanwhile.
                long lengthMs = player.Length > 0 ? player.Length : _lengthMs;
                if (_activeLib != null && lengthMs > 2500)
                {
                    Media? old = _media;
                    Media endMedia = CreateMedia(_activeLib, _filePath, false);
                    endMedia.AddOption(string.Create(System.Globalization.CultureInfo.InvariantCulture, $":start-time={(lengthMs - 1000) / 1000.0:F3}"));
                    _media = endMedia;
                    _mediaStartsAtEnd = true;
                    player.Media = endMedia;
                    if (old != null)
                    {
                        _ = Task.Run(old.Dispose);
                    }
                }

                player.Play();
                for (int i = 0; i < 60 && !player.IsPlaying; i++)
                {
                    await Task.Delay(50);
                }
                if (_player != player)
                {
                    return;
                }

                player.SetPause(true);
                await Task.Delay(300);
                if (_player != player)
                {
                    return;
                }

                // A seek to the very end (or into the last frames) is ignored by LibVLC and the picture stays on the first
                // frame. So go a little before the end, and a little further back if the picture did not move.
                long endMs = player.Length > 0 ? player.Length : _lengthMs;
                foreach (long before in new long[] { 100, 250, 600, 1500 })
                {
                    long target = Math.Max(0, endMs - before);
                    player.Time = target;
                    await Task.Delay(300);
                    if (_player != player)
                    {
                        return;
                    }
                    if (Math.Abs(player.Time - target) < 400 || target == 0)
                    {
                        _endShownMs = player.Time;
                        break;
                    }
                }
                UpdateTime(endMs);
            }
            finally
            {
                await Task.Delay(100);   // let the picture under the cover appear first
                HideEndCover();
                _restoringEnd = false;
                _audioStateApplied = 0;   // the sound is set up again when the video plays on (see ApplyAudioState)
                _audioKick = true;
                if (_player == player)
                {
                    player.Mute = wasMuted;
                    _paused = true;
                    ShowPlayPause(false);
                }
            }
        }

        // After a video has ended, the player holds a copy of the media that starts a second before the end (see OnEndReached).
        // Before the player is started from the beginning again it gets a plain one.
        private bool _mediaStartsAtEnd;

        // An animated GIF is played as a movie (pause, seek, step). VLC shows a GIF as one still picture unless it is told
        // to read it with the FFmpeg demuxer, so every Media made for the file goes through here.
        private bool IsGifFile => !_isStream && string.Equals(Path.GetExtension(_filePath), ".gif", StringComparison.OrdinalIgnoreCase);

        private bool IsWebpFile => !_isStream && string.Equals(Path.GetExtension(_filePath), ".webp", StringComparison.OrdinalIgnoreCase);

        private static readonly HashSet<string> FfmpegSeekExtensions = new(StringComparer.OrdinalIgnoreCase) { ".mp3", ".aac", ".ogg", ".oga", ".ac3", ".flac" };

        private Media CreateMedia(LibVLC lib, string path, bool isStream)
        {
            if (!isStream && TryGetCdTrack(path, out string? cdLocation, out int cdTrack))
            {
                // A track of an audio CD: the .cda file is only a 44-byte stub, so LibVLC reads the disc itself.
                Media cdMedia = new(lib, cdLocation!, FromType.FromLocation);
                cdMedia.AddOption($":cdda-track={cdTrack}");
                return cdMedia;
            }
            if (!isStream && DvdSupport.IsDvdPath(path))
            {
                // A video DVD: LibVLC reads the disc (or folder, or image) itself and shows its menus.
                return new Media(lib, DvdSupport.Location(path), FromType.FromLocation);
            }
            // An animated WebP is played as a video made by FFmpeg (WebpAnimation.cs); a still WebP or no FFmpeg: as before.
            string? webpVideo = !isStream && Path.GetExtension(path).Equals(".webp", StringComparison.OrdinalIgnoreCase) ? WebpAnimation.GetVideo(path) : null;
            Media media = new(lib, webpVideo ?? path, isStream ? FromType.FromLocation : FromType.FromPath);
            if (_nextStartSeconds is { } startAt && !isStream && (IsRecordingPlayback || _growingReopen))
            {
                _nextStartSeconds = null;
                media.AddOption(string.Create(System.Globalization.CultureInfo.InvariantCulture, $":start-time={startAt:F3}"));   // the recording plays on from here
            }
            if (isStream && _soutPath != null && _recorder is { InPlayer: true } && string.Equals(path, _recorder.Url, StringComparison.OrdinalIgnoreCase))
            {
                // Recording through the player: LibVLC writes what it plays into the .ts file too (MediaPlayerForm.Record.cs, RecordMethod).
                string file = _soutPath.Replace('\\', '/');
                media.AddOption($":sout=#duplicate{{dst=display,dst=std{{access=file,mux=ts,dst=\"{file}\"}}}}");
                media.AddOption(":sout-keep");
            }
            if (isStream && path == _channelUserAgentFor && !string.IsNullOrEmpty(_channelUserAgent))
            {
                media.AddOption(":http-user-agent=" + _channelUserAgent);   // some streams of a channel list only play with the browser name they list
            }
            if (isStream)
            {
                StartVariantsLookup(path);   // the qualities for the Quality menu (MediaPlayerForm.Quality.cs)
                AddQualityOptions(media);
            }
            // These audio files are read by FFmpeg too: VLC's own reader seeks by byte position (an MP3 ignores even the Xing table of
            // contents), so in a variable bitrate file a seek lands away from the time it reports (MP3 0.4-1.2 s, raw AAC up to 23 s, OGG
            // 29 s, AC3 gave no sound). The Trim panel's Now buttons then give times that do not match the sound. FFmpeg seeks exactly
            // (measured: within 40 ms). FLAC is fine in most files but off by seconds in one without a seek table. WAV, M4A, Opus, MP2 and WMA
            // seek exactly in VLC already.
            if (!isStream && (webpVideo != null || string.Equals(Path.GetExtension(path), ".gif", StringComparison.OrdinalIgnoreCase) || FfmpegSeekExtensions.Contains(Path.GetExtension(path)) || IsGrowingTransportStream(path)))
            {
                media.AddOption(":demux=avformat");
            }
            return media;
        }

        // E:\Track01.cda on a CD drive -> "cdda:///E:/" and track 1. The track number is in the stub (bytes 22-23), else in the name.
        private static bool TryGetCdTrack(string path, out string? location, out int track)
        {
            location = null;
            track = 0;
            if (!Path.GetExtension(path).Equals(".cda", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            try
            {
                string root = Path.GetPathRoot(Path.GetFullPath(path)) ?? "";
                if (root.Length < 2 || root[1] != ':' || new DriveInfo(root).DriveType != DriveType.CDRom)
                {
                    return false;
                }
                byte[] stub = File.ReadAllBytes(path);
                if (stub.Length >= 24 && stub[8] == (byte)'C' && stub[9] == (byte)'D' && stub[10] == (byte)'D' && stub[11] == (byte)'A')
                {
                    track = stub[22] | (stub[23] << 8);
                }
                if (track <= 0)
                {
                    System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(Path.GetFileNameWithoutExtension(path), @"\d+");
                    if (!m.Success || !int.TryParse(m.Value, out track))
                    {
                        return false;
                    }
                }
                location = $"cdda:///{root[0]}:/";
                return track > 0;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                return false;
            }
        }

        // A local file that was written to in the last 10 seconds is taken to be still growing (another program is making it).
        private static bool IsGrowingFile(string path)
        {
            try
            {
                return !DvdSupport.IsDvdPath(path) && File.Exists(path) && (DateTime.Now - File.GetLastWriteTime(path)).TotalSeconds < 10;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }

        private bool _growingReopen;   // the media being created is the same growing file again, started where it ended (see CreateMedia)

        // The player reached the end of a file that still grows: wait a moment, then open it again near that end and play on.
        // LibVLC only knows the length from when it opened the file, so reopening is what makes the new part reachable. If the
        // file is still too short, the end is reached again and the next round waits again, until the writing stops.
        private async Task ReopenGrowingFileAsync()
        {
            string path = _filePath;
            long endMs = _lengthMs;
            await Task.Delay(2000);
            if (IsDisposed || _player == null || !string.Equals(path, _filePath, StringComparison.OrdinalIgnoreCase) || _restoringEnd)
            {
                return;
            }

            if (!IsGrowingFile(path))
            {
                // Writing stopped meanwhile: this really is the end. Go on as for any file.
                BeginInvoke(OnEndReached);
                return;
            }

            _nextStartSeconds = Math.Max(0, endMs - 1500) / 1000.0;
            _growingReopen = true;
            try
            {
                await OpenAnotherAsync(path, _libraryPath, false);
            }
            finally
            {
                _growingReopen = false;
            }
        }

        // A transport stream file that another program is still writing (a download, a recording). LibVLC's own TS reader looks at the end of the
        // file when it opens it, is confused by a file that grows, and says it is over before anything plays (the same file copied plays fine,
        // found 2026-11-12). The FFmpeg demuxer does not do that. "Still writing" = changed in the last 20 seconds.
        private static bool IsGrowingTransportStream(string path)
        {
            string ext = Path.GetExtension(path);
            if (!ext.Equals(".ts", StringComparison.OrdinalIgnoreCase) && !ext.Equals(".m2ts", StringComparison.OrdinalIgnoreCase)
                && !ext.Equals(".mts", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            try
            {
                return (DateTime.Now - File.GetLastWriteTime(path)).TotalSeconds < 20;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }

        // force: a stream that is started again always gets a new Media. The old one remembers the tracks and the state of the adaptive stream
        // (found 2026-11-13 on SVT1: after choosing a subtitle the audio or the picture was gone, and Stop and Play with the same Media did not bring
        // it back, while another channel and back, which makes a new Media, did).
        private void EnsureCleanMedia(MediaPlayer player, bool force = false)
        {
            if (!(_mediaStartsAtEnd || force) || _activeLib == null)
            {
                return;
            }

            _mediaStartsAtEnd = false;
            Media? old = _media;
            _media = CreateMedia(_activeLib, _filePath, _isStream);
            player.Media = _media;
            if (old != null)
            {
                _ = Task.Run(old.Dispose);
            }
        }

        // LibVLC could not open what was asked for (damaged file, a DVD image without a VIDEO_TS folder in its root, ...): the window says so
        // and stays usable (Open another file, Close).
        private void ShowOpenFailed()
        {
            ShowStopped();
            ShowVideoMessage(IsDvd
                ? "The DVD could not be opened.\n\nThe disc or image may be damaged, or the image is not a standard DVD image\n(a DVD image needs its VIDEO_TS folder in the root)."
                : "The file could not be played.\n\nIt may be damaged or in a format the player does not support.");
        }

        private void ShowStopped()
        {
            HideExact();
            _paused = false;
            _stepTimeMs = -1;
            _pendingSeekMs = -1;
            ShowPlayPause(false);
            if (!_seeking)
            {
                trkSeek.Value = 0;
            }
            UpdateTime(0);
        }

        // The first time LibVLC reported for the live stream that plays now. Some channels carry timestamps that start at a huge
        // number (hours since 1970, ...), so "LIVE 498720:52:26" showed: the time shown is what has passed since the stream began here.
        private long _liveBaseMs = -1;

        // Decimals in the time label (only while paused): when the pointer is over the label, after a step or a jump (until Play), and while
        // the Trim group box is open. Video shows 3 decimals for the position, audio 1 (no frames); the length then shows 1 decimal for both.
        private bool _timeHover;
        private long _labelTimeMs;   // the position the label shows (raw from LibVLC), to draw it again when the rule above changes

        private int TimeDecimals => _paused && (_timeHover || _stepTimeMs >= 0 || _trimVisible)
            ? (!string.IsNullOrEmpty(_filePath) && IsAudioFile(_filePath) ? 1 : 3)
            : 0;

        private void RefreshTimeLabel() => UpdateTime(_labelTimeMs);

        // The label is as wide as the designer made it, and wider only for a long file (3 hours with decimals do not fit). The width follows
        // the length of the file, not the decimals, so nothing moves when the decimals come and go. The right edge stays; the speed box
        // and the stream quality label, which sit left of the label, move with its left edge.
        private int _timeBaseWidth;

        private void AdaptTimeWidth(string sample)
        {
            if (!IsHandleCreated)
            {
                return;
            }
            if (_timeBaseWidth == 0)
            {
                _timeBaseWidth = lblTime.Width;
            }
            int need = sample.Length == 0 ? 0 : TextRenderer.MeasureText(sample, lblTime.Font).Width + LogicalToDeviceUnits(10);
            int width = Math.Max(_timeBaseWidth, need);
            int delta = width - lblTime.Width;
            if (delta == 0)
            {
                return;
            }
            lblTime.SetBounds(lblTime.Right - width, lblTime.Top, width, lblTime.Height);
            if (speedBox != null)
            {
                speedBox.Left -= delta;
            }
            if (lblStreamQuality != null)
            {
                lblStreamQuality.Left -= delta;
            }
        }

        private void UpdateTime(long timeMs)
        {
            _labelTimeMs = timeMs;
            int decimals = TimeDecimals;
            int lengthDecimals = decimals > 0 ? 1 : 0;
            if (_isStream && !(_recorder is { InPlayer: true }) && !IsRecordingPlayback)
            {
                if (timeMs > 0 && (_liveBaseMs < 0 || timeMs < _liveBaseMs))
                {
                    _liveBaseMs = timeMs;
                }
                timeMs = _liveBaseMs < 0 ? 0 : Math.Max(timeMs - _liveBaseMs, 0);
            }
            // A stream has no real length (a live stream reports a fixed window): show only the time.
            long length = _lengthMs > 0 ? _lengthMs : _knownLengthMs;
            if (IsRecordingPlayback && timeMs > 0)
            {
                _recLastTimeMs = timeMs;
            }
            AdaptTimeWidth(!_isStream && length > 0 ? (IsRecordingPlayback ? "REC  " : "") + FormatTime(length, 3) + " / " + FormatTime(length, 1) : "");
            lblTime.Text = _isStream ? (_recorder is { InPlayer: true } ? "REC  " : "LIVE  ") + FormatTime(timeMs, decimals)
                : IsRecordingPlayback ? "REC  " + FormatTime(timeMs, decimals) + (length > 0 ? " / " + FormatTime(length, lengthDecimals) : "")   // the length is what has been recorded so far
                : length <= 0 ? FormatTime(timeMs, decimals)
                : $"{FormatTime(timeMs, decimals)} / {FormatTime(length, lengthDecimals)}";
            if (!_seeking && !_isStream && length > 0)
            {
                // Rounded, not cut off (the thumb was up to a pixel left of the true position), and the bar has far more
                // steps than pixels (Maximum 100000), so a position lands on the right pixel.
                trkSeek.Value = (int)Math.Clamp(Math.Round((double)timeMs * trkSeek.Maximum / length), 0, trkSeek.Maximum);
            }
            if (!_isStream && length > 0 && length < 20000)
            {
                // A step of the arrow keys or the wheel on the seek bar is 0.1% of the length: less than a frame for a very short
                // clip (an animated WebP or GIF), so the picture did not move. It is never less than one frame.
                double frameMs = GetFrameMs();
                int small = frameMs > 0 ? Math.Max(100, (int)Math.Ceiling(frameMs * trkSeek.Maximum / length)) : 100;
                small = Math.Min(small, trkSeek.Maximum / 2);
                if (trkSeek.SmallChange != small)
                {
                    trkSeek.SmallChange = small;
                    trkSeek.LargeChange = Math.Max(500, small * 5);
                }
            }
        }

        // decimals: 0, 1 or 3 (cut off, not rounded, like the whole seconds).
        private static string FormatTime(long ms, int decimals)
        {
            TimeSpan t = TimeSpan.FromMilliseconds(Math.Max(ms, 0));
            string text = t.TotalHours >= 1 ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}" : $"{t.Minutes}:{t.Seconds:00}";
            return decimals >= 3 ? $"{text}.{t.Milliseconds:000}" : decimals > 0 ? $"{text}.{t.Milliseconds / 100}" : text;
        }

        private static string FormatTime(long ms, bool withFraction)
        {
            TimeSpan t = TimeSpan.FromMilliseconds(Math.Max(ms, 0));
            string text = t.TotalHours >= 1 ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}" : $"{t.Minutes}:{t.Seconds:00}";
            return withFraction ? $"{text}.{t.Milliseconds:000}" : text;
        }

        private void TogglePlayPause()
        {
            if (_player == null || _restoringEnd)
            {
                return;
            }

            if (_isStream && _player.IsPlaying)
            {
                return;   // a stream cannot be paused (Stop is the way)
            }

            if (TurnFadeAround())
            {
                return;   // a Pause or Stop was fading out: Play turned it around (or it is too late and the press is ignored)
            }

            if (IsRecordingPlayback)
            {
                _player.SetPause(_player.IsPlaying);   // pauses only what is on the screen: the recording goes on (the length of the growing file is not known)
                return;
            }

            _tuneAdvanceAtTicks = 0;   // the user decides now: no automatic next tune

            if (_player.State is VLCState.Stopped or VLCState.Ended or VLCState.Error or VLCState.NothingSpecial)
            {
                RestartPlayback();
            }
            else if (!_player.IsPlaying && (IsAtEnd() || _lengthMs > 0 && _player.Time >= _lengthMs - 200))
            {
                // Paused on the last frame: play again from the beginning.
                HideExact();
                _player.Time = 0;
                _player.SetPause(false);
            }
            else
            {
                bool wasPlaying = _player.IsPlaying;
                if (!wasPlaying)
                {
                    LeaveExact(true);   // after exact stepping LibVLC goes on from the frame that is shown
                }
                if (wasPlaying && FadeApplies(FadeKind.Transport))
                {
                    PauseWithFade(_player);   // MediaPlayerForm.Fade.cs
                }
                else if (!wasPlaying && FadeApplies(FadeKind.Transport, resuming: true))
                {
                    ResumeWithFade(_player);
                }
                else
                {
                    _player.SetPause(wasPlaying);
                }
            }
        }

        private static bool IsStopped(MediaPlayer player)
        {
            return player.State is VLCState.Stopped or VLCState.Ended or VLCState.Error or VLCState.NothingSpecial;
        }

        // An ended player only plays again after a Stop.
        private async void RestartPlayback()
        {
            MediaPlayer? player = _player;
            if (player == null)
            {
                return;
            }

            // A stream is started again in exactly the way a click on its channel starts it (found 2026-11-13 on SVT1: Stop and then Play on the same
            // player gave only the sound, while a click on the channel in the list always worked).
            if (_isStream && !string.IsNullOrEmpty(_filePath))
            {
                OpenTimingLog.Write("Play after Stop on a stream: opened again like a click on the channel");
                await OpenAnotherAsync(_filePath, _libraryPath, false);
                return;
            }

            await StopPlayerTask(player);
            if (_player != player)
            {
                return;
            }

            EnsureCleanMedia(player);

            // Play after Stop is a new start: the sound is never left down by a fade. LibVLC ignores a volume set while the player is stopped,
            // so the volume is set again once the file plays (ApplyAudioState): found 2026-12-06, Play after a faded Stop was silent.
            ResetFade();
            _audioStateApplied = 0;

            // The position the user dragged the seek bar to while the video was stopped.
            long seekTo = _pendingSeekMs;
            _pendingSeekMs = -1;
            if (seekTo <= 0)
            {
                player.Play();
                return;
            }

            // The seek only works once the video is playing: keep the sound off until then, so
            // the first moment of the video is not heard.
            player.Mute = true;
            player.Play();
            for (int i = 0; i < 60 && !player.IsPlaying; i++)
            {
                await Task.Delay(50);
            }
            if (_player == player)
            {
                player.Time = seekTo;
                player.Mute = _muted;
            }
        }

        private void btnPlayPause_Click(object? sender, EventArgs e)
        {
            TogglePlayPause();
        }

        private void btnSaveFrame_Click(object? sender, EventArgs e)
        {
            SaveFrame();
        }

        // Saves the frame on screen as a PNG, at the video's own resolution. The file name
        // suggested contains the (approximate) time of the frame. When the video is at its end,
        // the very last frame is taken with FFmpeg, because LibVLC cannot show the last frames.
        //
        // With asPreviewPicture (right-click on the camera button: Set as Preview Picture) the frame is saved as the video's
        // preview picture for the file explorer: the suggested name is <video name>-poster.png in the folder of the video, the
        // file gets the Hidden attribute, and the picture the user saved it as is written to the library (the table PreviewPick,
        // which the explorer reads), so the explorer shows it for this video.
        private async void SaveFrame(bool asPreviewPicture = false)
        {
            if (_player == null || !_saveFrameShown)
            {
                return;
            }

            // An audio file showing its cover art: save that picture, at its own resolution.
            if (!asPreviewPicture && picCover.Visible && picCover.Image != null)
            {
                SaveCoverArt();
                return;
            }

            bool atEnd = IsAtEnd();

            // A stopped player has no picture: saving would fail.
            if (!atEnd && _player.State is VLCState.Stopped or VLCState.Ended or VLCState.Error or VLCState.NothingSpecial)
            {
                MessageBox.Show(this, "There is no picture to save, because the video is stopped. Press Play first.", AppName,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            long timeMs = atEnd ? _lengthMs : _paused && _stepTimeMs >= 0 ? _stepTimeMs : _player.Time;
            TimeSpan t = TimeSpan.FromMilliseconds(Math.Max(timeMs, 0));
            string stamp = $"{(int)t.TotalHours}-{t.Minutes:00}-{t.Seconds:00}-{t.Milliseconds:000}";

            string folder = _isStream ? "" : Path.GetDirectoryName(Path.GetFullPath(_filePath)) ?? "";
            string suggested = asPreviewPicture
                ? $"{Path.GetFileNameWithoutExtension(_filePath)}-poster.png"
                : $"{(_isStream ? "stream" : Path.GetFileNameWithoutExtension(_filePath))}_{stamp}{(atEnd ? "_last" : "")}.png";

            string? fileName = asPreviewPicture ? null : QuietSavePath(suggested);
            if (fileName == null)
            {
                using var dialog = new SaveFileDialog
                {
                    Title = asPreviewPicture ? "Set as preview picture" : "Save frame as PNG",
                    Filter = "PNG image|*.png",
                    DefaultExt = "png",
                    FileName = suggested,
                    InitialDirectory = asPreviewPicture ? folder : _lastSaveFolder ?? DefaultFramesFolder(createIfMissing: true) ?? (_isStream ? null : folder),
                    OverwritePrompt = true
                };

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                fileName = dialog.FileName;

                if (!asPreviewPicture)
                {
                    _lastSaveFolder = Path.GetDirectoryName(fileName);
                }
            }

            // A hidden poster (the explorer makes them hidden) cannot be written over as it is: the user has just agreed to
            // replace it, so the attribute goes first and comes back with the new picture.
            if (asPreviewPicture)
            {
                ClearHidden(fileName);
            }
            DateTime started = DateTime.UtcNow;

            if (atEnd)
            {
                if (await SaveLastFrameWithFfmpegAsync(fileName))
                {
                    if (asPreviewPicture) await FinishPreviewPictureAsync(fileName, started);
                    return;
                }
                if (IsDisposed || _player == null)
                {
                    return;
                }

                // FFmpeg is not available, or failed: save what the player can show instead.
                if (_player.TakeSnapshot(0, fileName, 0, 0))
                {
                    if (asPreviewPicture) await FinishPreviewPictureAsync(fileName, started);
                    MessageBox.Show(this, "FFmpeg was not found or could not read the video, so the frame closest to the end that the player can show was saved instead. It may be one or two frames before the very last one.", AppName,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            else if (_player.TakeSnapshot(0, fileName, 0, 0))
            {
                if (asPreviewPicture) await FinishPreviewPictureAsync(fileName, started);
                return;
            }

            if (asPreviewPicture)
            {
                SetHidden(fileName);   // an old poster that was there stays hidden
            }
            MessageBox.Show(this, "The frame could not be saved.", AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void ClearHidden(string file)
        {
            try
            {
                if (File.Exists(file)) File.SetAttributes(file, File.GetAttributes(file) & ~FileAttributes.Hidden);
            }
            catch { /* the save will say if it cannot write */ }
        }

        private static void SetHidden(string file)
        {
            try
            {
                if (File.Exists(file)) File.SetAttributes(file, File.GetAttributes(file) | FileAttributes.Hidden);
            }
            catch { /* a file that stays visible is not an error */ }
        }

        // The frame is saved as the preview picture: hide the file and remember it in the library for this video.
        // LibVLC writes a snapshot a moment after TakeSnapshot has returned, so the file is waited for (it must have been
        // written after the save started, and stop growing) before it gets the Hidden attribute.
        private async Task FinishPreviewPictureAsync(string file, DateTime startedUtc)
        {
            long lastLength = -1;
            for (int i = 0; i < 100; i++)   // at most 5 seconds
            {
                try
                {
                    var info = new FileInfo(file);
                    if (info.Exists && info.Length > 0 && info.LastWriteTimeUtc >= startedUtc.AddSeconds(-1))
                    {
                        if (info.Length == lastLength) break;   // unchanged since the last look: it is complete
                        lastLength = info.Length;
                    }
                }
                catch { }
                await Task.Delay(50);
            }

            SetHidden(file);

            if (!LibraryStore.SetPreviewChoice(_libraryPath, new LibraryStore.PreviewChoice(false, file)))
            {
                MessageBox.Show(this, "The picture was saved, but it could not be remembered for this video in the library (the drive may be write-protected).", AppName,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Right-click on the camera button: only for a video file on the disk (not a stream, not a file unpacked from an archive,
        // not an audio file's cover art), as that is what the explorer shows a preview picture for.
        private void menuSaveFrame_Opening(object? sender, CancelEventArgs e)
        {
            bool available = _saveFrameShown && !_isStream && !(picCover.Visible && picCover.Image != null)
                && string.Equals(_libraryPath, _filePath, StringComparison.OrdinalIgnoreCase);
            // "Save Without Asking for a Folder" is for every picture the button saves, so the menu opens whenever the button
            // is shown; only the preview picture item depends on the file.
            mnuSetPreviewPicture.Visible = available;
            sepSaveFrame.Visible = available;
            mnuSaveWithoutAsking.Checked = _quietSaveFolder != null;
            if (!_saveFrameShown)
            {
                e.Cancel = true;
            }
        }

        private void mnuSetPreviewPicture_Click(object? sender, EventArgs e)
        {
            SaveFrame(asPreviewPicture: true);
        }

        // Checking the item asks for the folder once; from then on frames and cover art are saved there without a dialog
        // (the same suggested file name; an existing file is never replaced, a number is added). Not remembered between runs.
        private void mnuSaveWithoutAsking_Click(object? sender, EventArgs e)
        {
            if (_quietSaveFolder != null)
            {
                _quietSaveFolder = null;
                return;
            }

            using var dialog = new FolderBrowserDialog
            {
                Description = "Choose the folder where pictures are saved without asking.",
                UseDescriptionForTitle = true,
                InitialDirectory = _lastSaveFolder ?? DefaultFramesFolder() ?? (_isStream ? "" : Path.GetDirectoryName(Path.GetFullPath(_filePath)) ?? "")
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                _quietSaveFolder = dialog.SelectedPath;
            }
        }

        // Settings > Default Folder for Saved Frames: where the save dialogs start. Null when it is blank (the folder of the video is
        // used then) or the folder does not exist (any more). The settings file is read again each time, so a change made in the
        // Settings window counts at once. A folder chosen in a dialog (_lastSaveFolder) wins over it for this player window.
        // createIfMissing: the user is saving a picture, so a folder that is not there yet is made now (the save dialog cannot
        // start in a folder that does not exist). Without it a missing folder gives null, so nothing is created just by looking.
        private static string? DefaultFramesFolder(bool createIfMissing = false)
        {
            string folder = (AppSettings.Load().SaveFramesFolder ?? "").Trim().Trim('"');
            if (folder.Length == 0 || !Path.IsPathRooted(folder))
            {
                return null;
            }
            if (!Directory.Exists(folder) && createIfMissing)
            {
                try
                {
                    Directory.CreateDirectory(folder);
                }
                catch (Exception)
                {
                    return null;   // e.g. the drive is not there: the folder of the video is used instead
                }
            }
            return Directory.Exists(folder) ? folder : null;
        }

        // "Open Folder" in the camera menu: the folder where pictures are saved (the "without asking" folder, else the one the last
        // picture went to, else the default folder of the settings, else the folder of the video, for a stream the Pictures folder). Opened in SweWolf File Explorer when it is
        // found (D:\Dev\CLAUDE.md, "Finding a sibling app"), else quietly in the Windows Explorer.
        private void mnuOpenFolder_Click(object? sender, EventArgs e)
        {
            string? folder = _quietSaveFolder ?? _lastSaveFolder ?? DefaultFramesFolder();
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                folder = _isStream ? null : Path.GetDirectoryName(Path.GetFullPath(_filePath));
            }
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                folder = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            }

            string? explorer = FindFileExplorer();
            try
            {
                if (explorer != null)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(explorer) { ArgumentList = { folder } });
                    return;
                }
            }
            catch (Exception)
            {
                // The sibling would not start: the Windows Explorer below does it.
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(folder) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"The folder could not be opened.\r\n\r\n{ex.Message}", AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // The EXE of SweWolf File Explorer: next to this EXE, then in the sibling project folder; null when not found.
        private static string? FindFileExplorer()
        {
            const string name = "SwewolfFileExplorer";
            string here = AppContext.BaseDirectory;
            return new[]
            {
                Path.Combine(here, name + ".exe"),
                Path.GetFullPath(Path.Combine(here, "..", name, name + ".exe")),
            }.FirstOrDefault(File.Exists);
        }

        // The full path to save to without a dialog, or null when the dialog is to be shown (the option is off, or the
        // folder has been removed since and cannot be created again).
        private string? QuietSavePath(string suggestedName)
        {
            if (_quietSaveFolder == null)
            {
                return null;
            }
            try
            {
                Directory.CreateDirectory(_quietSaveFolder);   // does nothing when it exists
            }
            catch (Exception)
            {
                return null;
            }

            string path = Path.Combine(_quietSaveFolder, suggestedName);
            string name = Path.GetFileNameWithoutExtension(suggestedName);
            string ext = Path.GetExtension(suggestedName);
            for (int n = 2; File.Exists(path); n++)
            {
                path = Path.Combine(_quietSaveFolder, $"{name} ({n}){ext}");
            }
            return path;
        }

        // Saves the cover art on screen as a PNG (there is no video frame to take).
        private void SaveCoverArt()
        {
            if (picCover.Image == null)
            {
                return;
            }

            string suggested = $"{Path.GetFileNameWithoutExtension(_filePath)}_cover.png";
            string? fileName = QuietSavePath(suggested);
            if (fileName == null)
            {
                using var dialog = new SaveFileDialog
                {
                    Title = "Save cover art as PNG",
                    Filter = "PNG image|*.png",
                    DefaultExt = "png",
                    FileName = suggested,
                    InitialDirectory = _lastSaveFolder ?? DefaultFramesFolder(createIfMissing: true) ?? Path.GetDirectoryName(Path.GetFullPath(_filePath)),
                    OverwritePrompt = true
                };

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                fileName = dialog.FileName;
                _lastSaveFolder = Path.GetDirectoryName(fileName);
            }
            try
            {
                picCover.Image.Save(fileName, System.Drawing.Imaging.ImageFormat.Png);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"The cover art could not be saved.\n\n{ex.Message}", AppName,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // True when a file has played to its end, or the user has moved to the end.
        private bool IsAtEnd()
        {
            if (_player == null || _isStream || _lengthMs <= 0)
            {
                return false;
            }
            if (_restoringEnd || _player.State == VLCState.Ended)
            {
                return true;
            }
            if (_player.State != VLCState.Paused)
            {
                return false;
            }
            // Where OnEndReached left the picture (a little before the end), or really at the end.
            return _player.Time >= _lengthMs - 20 || _endShownMs >= 0 && Math.Abs(_player.Time - _endShownMs) < 50;
        }

        private long _endShownMs = -1;   // the time of the picture OnEndReached shows after a video has ended; -1 = none

        // FFmpeg reads the last two seconds of the file and keeps overwriting the one picture
        // file, so what is left is the very last frame.
        private async Task<bool> SaveLastFrameWithFfmpegAsync(string outputPath)
        {
            string? ffmpeg = FindFfmpeg();
            if (ffmpeg == null)
            {
                return false;
            }

            UseWaitCursor = true;
            try
            {
                return await Task.Run(() =>
                {
                    System.Diagnostics.ProcessStartInfo info = new(ffmpeg)
                    {
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardError = true
                    };
                    foreach (string argument in new[] { "-y", "-loglevel", "error", "-sseof", "-2", "-i", _filePath, "-an", "-sn", "-update", "1", outputPath })
                    {
                        info.ArgumentList.Add(argument);
                    }

                    using System.Diagnostics.Process? process = System.Diagnostics.Process.Start(info);
                    if (process == null)
                    {
                        return false;
                    }
                    process.StandardError.ReadToEnd();
                    if (!process.WaitForExit(60000))
                    {
                        process.Kill();
                        return false;
                    }
                    return process.ExitCode == 0 && File.Exists(outputPath) && new FileInfo(outputPath).Length > 0;
                });
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        // ffmpeg.exe next to the program, or else the first one found in the PATH.
        internal static string? FindFfmpeg()
        {
            string local = Path.Combine(AppContext.BaseDirectory, "ffmpeg.exe");
            if (File.Exists(local))
            {
                return local;
            }

            foreach (string folder in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                try
                {
                    string candidate = Path.Combine(folder.Trim().Trim('"'), "ffmpeg.exe");
                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }
                }
                catch (ArgumentException)
                {
                    // A folder in the PATH with illegal characters: skip it.
                }
            }
            return null;
        }
        // The video window does not pass mouse clicks on either, so left clicks are detected here:
        // a press of the main mouse button. While the right-click menu is open, a press outside
        // it closes it. Two presses over the video, close in time and place, are a double click.
        private void CheckLeftClick()
        {
            const int VK_LBUTTON = 0x01;
            const int VK_RBUTTON = 0x02;
            int key = SystemInformation.MouseButtonsSwapped ? VK_RBUTTON : VK_LBUTTON;
            bool down = (GetAsyncKeyState(key) & 0x8000) != 0;
            bool pressed = down && !_leftButtonWasDown;
            _leftButtonWasDown = down;

            bool menuOpen = menuVideo.Visible;
            bool menuWasOpen = _menuWasOpen;
            _menuWasOpen = menuOpen;
            if (!pressed)
            {
                return;
            }

            Point cursor = Cursor.Position;
            if (menuOpen)
            {
                if (!IsOverMenu(cursor))
                {
                    menuVideo.Close();
                }
                return;
            }

            // The press that just closed the menu is not a click on the video.
            if (menuWasOpen || ActiveForm != this || !IsOver(videoView, cursor) || IsOverFloatingBar(cursor))
            {
                return;
            }

            long now = Environment.TickCount64;
            Size area = SystemInformation.DoubleClickSize;
            bool isDoubleClick = now - _lastClickTicks <= SystemInformation.DoubleClickTime
                && Math.Abs(cursor.X - _lastClickPosition.X) <= area.Width / 2
                && Math.Abs(cursor.Y - _lastClickPosition.Y) <= area.Height / 2;

            if (isDoubleClick)
            {
                _lastClickTicks = 0;
                if (_doubleClickTogglesFullScreen)
                {
                    SetFullScreen(!_fullScreen);
                }
            }
            else
            {
                _lastClickTicks = now;
                _lastClickPosition = cursor;
            }
        }

        // Hides the pointer over the video when it has not moved or clicked for a while, and shows
        // it again at the first movement or click. The video window is on a thread of its own, so
        // this too is watched with the timer.
        private void CheckCursorIdle()
        {
            const int VK_LBUTTON = 0x01;
            const int VK_RBUTTON = 0x02;
            const int VK_MBUTTON = 0x04;

            Point position = Cursor.Position;
            long now = Environment.TickCount64;
            bool buttonDown = (GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0
                || (GetAsyncKeyState(VK_RBUTTON) & 0x8000) != 0
                || (GetAsyncKeyState(VK_MBUTTON) & 0x8000) != 0;
            UpdateFloatingBar(position, position != _lastCursorPosition, buttonDown, now);
            if (position != _lastCursorPosition || buttonDown)
            {
                _lastCursorPosition = position;
                _lastCursorActivityTicks = now;
                SetCursorHidden(false);
                return;
            }

            bool canHide = _hideCursorWhenIdle && ActiveForm == this && !menuVideo.Visible && IsOver(videoView, position) && !IsOverFloatingBar(position);
            SetCursorHidden(canHide && now - _lastCursorActivityTicks >= CursorHideDelayMs);
            if (_cursorHidden && _blankCursor != null)
            {
                // Windows may put the normal pointer back without any movement (a new window after a full screen
                // change, a tooltip going away): keep the blank one on for as long as the pointer should be hidden.
                Cursor.Current = _blankCursor;
            }
        }

        private void SetCursorHidden(bool hidden)
        {
            if (hidden == _cursorHidden)
            {
                return;
            }

            _blankCursor ??= CreateBlankCursor();
            videoView.Cursor = hidden ? _blankCursor : Cursors.Default;
            // A still pointer gets no new WM_SETCURSOR (e.g. right after a full screen change, which makes a
            // new window), so the Cursor property alone changes nothing on screen: set the pointer itself too.
            Cursor.Current = hidden ? _blankCursor : Cursors.Default;
            _cursorHidden = hidden;
        }

        // A pointer that cannot be seen: a fully transparent picture. The Cursor does not own
        // the icon handle, so it is kept for as long as the program runs (one small icon).
        private static Cursor CreateBlankCursor()
        {
            using Bitmap bitmap = new(32, 32);
            return new Cursor(bitmap.GetHicon());
        }

        // True when the point is on the right-click menu or one of its open submenus.
        private bool IsOverMenu(Point screenPoint)
        {
            if (menuVideo.Visible && menuVideo.Bounds.Contains(screenPoint))
            {
                return true;
            }
            return menuVideo.Items.OfType<ToolStripDropDownItem>()
                .Any(item => item.DropDown.Visible && item.DropDown.Bounds.Contains(screenPoint));
        }
        // Makes sure the play/pause icon matches what the player is really doing, also when an
        // event was missed or arrived in another order.
        private void CheckPlayerState()
        {
            if (_player == null)
            {
                return;
            }

            if (!_restoringEnd)
            {
                ShowPlayPause(_player.IsPlaying);
            }

            EnsureFadeRestored();

            if (IsRecordingPlayback)
            {
                _lengthMs = RecordedMs();   // the seek bar grows with the recording
            }

            CheckTunes();
            CheckChapters();
            RefreshSeekMarks();
            CheckSpeed();
            CheckStreamQuality();
            CheckAspectRatio();
            CheckTracks();
            TrackLibrary();

            if (_isStream && !_videoCheckDone && _player.IsPlaying)
            {
                if (_playingSinceTicks == 0)
                {
                    _playingSinceTicks = Environment.TickCount64;
                }
                else if (Environment.TickCount64 - _playingSinceTicks > 1500)
                {
                    EnsureVideoTrack();
                }
            }
        }

        // Some HLS streams start with the sound only and a black picture. Their playlist has a
        // video group without an address (EXT-X-MEDIA TYPE=VIDEO), which LibVLC shows as an extra
        // entry named "video Video" in the audio track list instead of as a video track. Picking
        // that entry, then pausing and resuming briefly, makes the picture appear.
        private async void EnsureVideoTrack()
        {
            MediaPlayer? player = _player;
            if (player == null)
            {
                return;
            }

            if (player.VideoTrackDescription.Any(t => t.Id >= 0) || player.VideoTrack >= 0)
            {
                _videoCheckDone = true;   // there is a normal video track
                return;
            }

            // The track ids change while the stream starts, so look the entry up by name now.
            var videoEntries = player.AudioTrackDescription
                .Where(t => t.Id >= 0 && t.Name.StartsWith("video", StringComparison.OrdinalIgnoreCase))
                .ToArray();
            if (videoEntries.Length == 0)
            {
                // The tracks may not be known yet: look again for a while.
                _videoCheckDone = Environment.TickCount64 - _playingSinceTicks > 15000;
                return;
            }

            _videoCheckDone = true;
            player.SetAudioTrack(videoEntries[0].Id);
            await Task.Delay(500);
            if (_player == player)
            {
                player.SetPause(true);
                await Task.Delay(300);
            }
            if (_player == player)
            {
                player.SetPause(false);
            }
        }
        // ---- Right-click menu: audio track and subtitle track, as in VLC ----

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int virtualKey);

        private void CheckRightClick()
        {
            const int VK_LBUTTON = 0x01;
            const int VK_RBUTTON = 0x02;
            // The menu button is the right one, or the left one when the buttons are swapped.
            int key = SystemInformation.MouseButtonsSwapped ? VK_LBUTTON : VK_RBUTTON;
            bool down = (GetAsyncKeyState(key) & 0x8000) != 0;
            bool released = _rightButtonWasDown && !down;
            _rightButtonWasDown = down;

            Point cursor = Cursor.Position;
            if (released && (ActiveForm == this || menuVideo.Visible) && IsOver(videoView, cursor) && !IsOverMenu(cursor) && !IsOverFloatingBar(cursor))
            {
                // A right click somewhere else moves the menu there.
                if (menuVideo.Visible)
                {
                    menuVideo.Close();
                }
                menuVideo.Show(videoView, videoView.PointToClient(cursor));
            }
        }

        private void menuVideo_Opening(object? sender, CancelEventArgs e)
        {
            MediaPlayer? player = _player;
            if (player == null || _trimming)
            {
                e.Cancel = true;
                return;
            }

            menuVideo.Items.Clear();

            ToolStripMenuItem audio = new("Audio track");
            int currentAudio = player.AudioTrack;
            foreach (TrackDescription track in player.AudioTrackDescription.Where(t => t.Id >= 0))
            {
                int id = track.Id;
                audio.DropDownItems.Add(TrackItem(track.Name, id == currentAudio, () => ChooseAudio(id)));
            }
            audio.Enabled = audio.DropDownItems.Count > 0;
            // Setting: a track menu is only shown when there is a choice (subtitles: one track is enough, they can be turned off).
            bool onlyWithChoice = AppSettings.Load().TrackMenusOnlyWithChoice;
            if (!onlyWithChoice || audio.DropDownItems.Count > 1)
            {
                menuVideo.Items.Add(audio);
            }

            // A file with several pictures (angles, e.g. an MKV with two video streams); the order is the one of VLC: audio, video, subtitle.
            ToolStripMenuItem video = new("Video track");
            int currentVideo = player.VideoTrack;
            foreach (TrackDescription track in player.VideoTrackDescription.Where(t => t.Id >= 0))
            {
                int id = track.Id;
                video.DropDownItems.Add(TrackItem(track.Name, id == currentVideo, () => ChooseVideo(id)));
            }
            video.Enabled = video.DropDownItems.Count > 0;
            if (!onlyWithChoice || video.DropDownItems.Count > 1)
            {
                menuVideo.Items.Add(video);
            }

            ToolStripMenuItem subtitles = new("Subtitle track");
            int currentSpu = player.Spu;
            subtitles.DropDownItems.Add(TrackItem("Disable", currentSpu < 0, () => ChooseSubtitle(-1)));
            foreach (TrackDescription track in player.SpuDescription.Where(t => t.Id >= 0))
            {
                int id = track.Id;
                subtitles.DropDownItems.Add(TrackItem(track.Name, id == currentSpu, () => ChooseSubtitle(id)));
            }
            // Known problem with some streams: in a live HLS stream (e.g. Pluto TV) the subtitle list can be out of step with the picture, and LibVLC
            // then waits for it, so the picture freezes until Stop and Play (found with LibVLC's log, 2026-11-12). Kept for now, to see which channels it helps.
            subtitles.Enabled = subtitles.DropDownItems.Count > 1;
            if (!onlyWithChoice || subtitles.DropDownItems.Count > 1)   // the first item is "Disable"
            {
                menuVideo.Items.Add(subtitles);
            }
            AddDefaultTracksMenuItem();
            AddQualityMenu();
            AddChannelMenu();
            AddTuneMenu();
            AddChapterMenu();
            AddVisualizationMenu();
            AddAspectRatioMenu();

            // WinForms sets Cancel when the menu has no items yet, which is the case here.
            e.Cancel = false;

            // The menu itself is styled once in the constructor; the submenus are new each time.
            foreach (ToolStripItem item in menuVideo.Items)
            {
                if (item is ToolStripDropDownItem dropDownItem)
                {
                    StyleMenu(dropDownItem.DropDown);
                }
            }
        }

        private static ToolStripMenuItem TrackItem(string text, bool isCurrent, Action select)
        {
            ToolStripMenuItem item = new(text) { Checked = isCurrent };
            item.Click += (s, a) => select();
            return item;
        }

        // Dark colors for the menu and its submenus. The lines between groups are brighter and have more room (see DarkMenuRenderer).
        internal static void StyleMenu(ToolStrip menu)
        {
            menu.Renderer = new DarkMenuRenderer(new DarkColorTable()) { RoundedEdges = false };
            menu.BackColor = Color.FromArgb(43, 43, 43);
            menu.ForeColor = Color.FromArgb(230, 230, 230);
            foreach (ToolStripItem item in menu.Items)
            {
                if (item is ToolStripSeparator separator)
                {
                    separator.AutoSize = false;
                    separator.Height = 9;   // a little air above and below the line (the default is only 6 px)
                }
                else if (item is ToolStripDropDownItem dropDownItem)
                {
                    StyleMenu(dropDownItem.DropDown);
                }
            }
        }

        // The C key: switches the subtitles off, or back on (the track that was on, or else the first one). Like a choice in the menu,
        // it is remembered for the file (MediaPlayerForm.Tracks.cs).
        private void ToggleSubtitles()
        {
            MediaPlayer? player = _player;
            if (player == null)
            {
                return;
            }

            if (player.Spu >= 0)
            {
                ChooseSubtitle(-1);
                return;
            }

            int id = FirstSubtitleToTurnOn(player);
            if (id >= 0)
            {
                ChooseSubtitle(id);
            }
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            if (_recorder != null)
            {
                _ = FinishRecordingAsync(true);   // stops and saves the recording (MediaPlayerForm.Record.cs)
                return;
            }
            _tuneAdvanceAtTicks = 0;
            CancelPlaylistNotice();   // Stop is a regular stop: a countdown to the next item ends
            EndPreview(false);
            MediaPlayer? player = _player;
            if (player != null)
            {
                if (_closeFading || _pendingFade == PendingFade.Switch || (_pendingFade == PendingFade.Stop && _fadeCommitted))
                {
                    return;   // a fade for closing or switching, or a Stop that is under way: nothing to add
                }
                if (FadeApplies(FadeKind.Transport))
                {
                    StopWithFade(player);   // MediaPlayerForm.Fade.cs
                    return;
                }
                _ = StopPlayerTask(player);
            }
        }

        private void trkSeek_MouseDown(object? sender, MouseEventArgs e)
        {
            _seeking = true;
        }

        private void trkSeek_MouseUp(object? sender, MouseEventArgs e)
        {
            _seeking = false;
        }

        private void trkSeek_Scroll(object? sender, EventArgs e)
        {
            if (_lengthMs > 0)
            {
                SeekTo(_lengthMs * trkSeek.Value / trkSeek.Maximum);
            }
        }

        private long _dragSeekMs = -1;
        private System.Windows.Forms.Timer? _dragSeekTimer;

        private void SeekTo(long timeMs)
        {
            if (_player == null || _lengthMs <= 0)
            {
                return;
            }

            EndPreview(false);
            HideExact();
            if (IsStopped(_player))
            {
                // A stopped player ignores seeks: remember the position for Play.
                _pendingSeekMs = timeMs;
                UpdateTime(timeMs);
                return;
            }
            if (_paused && (IsGifFile || IsWebpFile))
            {
                // Dragging the seek bar to the far right seeks to the very end, and LibVLC then ends the playback and ignores every seek
                // (the picture froze until Play). So a paused animated image stops three frames before the end, as stepping does.
                timeMs = Math.Clamp(timeMs, 0, Math.Max(_lengthMs - (long)(GetFrameMs() * 3) - 1, 0));
            }
            if (_paused && (IsGifFile || IsWebpFile))
            {
                // Seeks come in faster than LibVLC answers when the seek bar is dragged (as with a fast wheel): only the latest position is
                // applied, at most every 80 ms, and the last one always is.
                _stepTimeMs = timeMs;
                _dragSeekMs = timeMs;
                if (_dragSeekTimer == null)
                {
                    _dragSeekTimer = new System.Windows.Forms.Timer { Interval = 80 };
                    _dragSeekTimer.Tick += (_, _) =>
                    {
                        _dragSeekTimer!.Stop();
                        if (_dragSeekMs >= 0 && _player != null && _paused)
                        {
                            _player.Time = _dragSeekMs;
                        }
                        _dragSeekMs = -1;
                    };
                }
                if (!_dragSeekTimer.Enabled)
                {
                    _player.Time = timeMs;
                    _dragSeekMs = -1;
                    _dragSeekTimer.Start();
                }
                UpdateTime(timeMs);
                return;
            }
            _player.Time = timeMs;
            _stepTimeMs = timeMs;
            // LibVLC raises no time events while paused, so update the label ourselves.
            UpdateTime(timeMs);
        }

        // "Close player" when the media file ends. While a dialog is open (the Settings window, a message box) the window is disabled
        // by Windows (Control.Enabled does not show it, so IsWindowEnabled is asked): closing it then would close the dialog too,
        // so the close waits until the dialog is gone (WM_ENABLE in WndProc).
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool IsWindowEnabled(IntPtr hWnd);

        private bool _closeWhenEnabled;

        private void CloseWhenEnded()
        {
            if (IsDisposed)
            {
                return;
            }
            if (IsHandleCreated && !IsWindowEnabled(Handle))
            {
                _closeWhenEnabled = true;
                return;
            }
            Close();
        }

        // The media keys on some keyboards arrive as WM_APPCOMMAND, not as key presses.
        // Previous/Next track jump to the beginning/end of the video (there are no chapters).
        protected override void WndProc(ref Message m)
        {
            const int WM_ENABLE = 0x000A;
            if (m.Msg == WM_ENABLE && m.WParam != IntPtr.Zero && _closeWhenEnabled)
            {
                _closeWhenEnabled = false;
                BeginInvoke(Close);
            }

            const int WM_APPCOMMAND = 0x0319;
            const int APPCOMMAND_MEDIA_NEXTTRACK = 11;
            const int APPCOMMAND_MEDIA_PREVIOUSTRACK = 12;
            const int APPCOMMAND_MEDIA_PLAY_PAUSE = 14;
            const int APPCOMMAND_MEDIA_STOP = 13;
            const int APPCOMMAND_MEDIA_PLAY = 46;
            const int APPCOMMAND_MEDIA_PAUSE = 47;

            if (m.Msg == WM_APPCOMMAND)
            {
                int command = (int)(((long)m.LParam >> 16) & 0x7FFF);
                if (command is APPCOMMAND_MEDIA_PLAY_PAUSE or APPCOMMAND_MEDIA_STOP or APPCOMMAND_MEDIA_PLAY or APPCOMMAND_MEDIA_PAUSE
                    or APPCOMMAND_MEDIA_NEXTTRACK or APPCOMMAND_MEDIA_PREVIOUSTRACK)
                {
                    if (!_trimming)
                    {
                        if (command == APPCOMMAND_MEDIA_PLAY_PAUSE)
                        {
                            TogglePlayPause();
                        }
                        else if (command == APPCOMMAND_MEDIA_STOP)
                        {
                            btnStop_Click(null, EventArgs.Empty);
                        }
                        else if (command is APPCOMMAND_MEDIA_PLAY or APPCOMMAND_MEDIA_PAUSE)
                        {
                            // Separate Play and Pause keys: only act when the state differs.
                            if (_player != null && _player.IsPlaying == (command == APPCOMMAND_MEDIA_PAUSE))
                            {
                                TogglePlayPause();
                            }
                        }
                        else if (command == APPCOMMAND_MEDIA_PREVIOUSTRACK && (TrackSkipping || _tuneCount > 1) && RestartIfPlayedAWhile())
                        {
                            // back to the start of the file
                        }
                        else if (TrackSkipping)
                        {
                            SkipTrack(command == APPCOMMAND_MEDIA_PREVIOUSTRACK ? -1 : 1);
                        }
                        else if (_tuneCount > 1)
                        {
                            ChangeTune(_tuneIndex + (command == APPCOMMAND_MEDIA_PREVIOUSTRACK ? -1 : 1));
                        }
                        else if (CanSeek)
                        {
                            // Stay a little before the end, so playback does not end by itself.
                            SeekTo(command == APPCOMMAND_MEDIA_PREVIOUSTRACK ? 0 : Math.Max(_lengthMs - 100, 0));
                        }
                    }
                    m.Result = 1;
                    return;
                }
            }
            base.WndProc(ref m);
        }

        // Mute and the volume slider work together:
        //  - Moving the slider while muted unmutes, at the new volume.
        //  - Dragging the slider down to 0 is the same as muting; Unmute then goes to full
        //    volume (there is no earlier volume worth going back to).
        //  - Mute and Unmute with the button keep the slider where it was.
        private void btnMute_Click(object? sender, EventArgs e)
        {
            if (_player == null)
            {
                return;
            }

            if (!_muted)
            {
                SetMuted(true);
            }
            else if (trkVolume.Value == 0)
            {
                trkVolume.Value = trkVolume.Maximum;
                CancelFade();
                _player.Volume = trkVolume.Value;
                SetMuted(false);
                ShowVolumeTip();
            }
            else
            {
                SetMuted(false);
            }
        }

        private void trkVolume_Scroll(object? sender, EventArgs e)
        {
            if (_player == null)
            {
                return;
            }

            CancelFade();   // the slider decides now (MediaPlayerForm.Fade.cs)
            _player.Volume = trkVolume.Value;
            SetMuted(trkVolume.Value == 0);
            ShowVolumeTip();
        }

        // Shows the volume in percent in a tooltip above the thumb while the slider is used.
        private void ShowVolumeTip()
        {
            string text = $"Volume: {trkVolume.Value}%";
            int pad = LogicalToDeviceUnits(8);   // about half the width of the thumb
            int thumbX = pad + (int)((double)trkVolume.Value / trkVolume.Maximum * (trkVolume.Width - 2 * pad));
            toolTip.SetToolTip(trkVolume, text);
            toolTip.Show(text, trkVolume, thumbX - LogicalToDeviceUnits(30), -LogicalToDeviceUnits(28), 2000);
        }

        private void SetMuted(bool muted)
        {
            if (_player == null)
            {
                return;
            }

            // Keep our own flag: LibVLC applies the mute asynchronously, so reading
            // _player.Mute right after setting it still returns the old value.
            _muted = muted;
            _player.Mute = muted;
            btnMute.MutedColor = _mutedSymbolIsRed ? Color.FromArgb(235, 75, 75) : null;
            btnMute.Icon = muted ? IconKind.Muted : IconKind.Volume;
            toolTip.SetToolTip(btnMute, muted ? "Unmute" : "Mute");
        }
    }

    // A TrackBar where a click on the bar jumps straight to that position (as in most media
    // players) and the drag continues from there. A standard TrackBar only moves one page step.
    internal sealed class JumpTrackBar : TrackBar
    {
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_PAINT = 0x000F;
        private const int TBM_GETTHUMBRECT = 0x0419;
        private const int TBM_GETCHANNELRECT = 0x041A;

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct NativeRect
        {
            public int Left, Top, Right, Bottom;
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref NativeRect lParam);

        // Where the middle of the thumb is when the value is at its minimum (Start), how far the middle travels to the
        // maximum (Span), and the thumb itself (in the control's pixels), as Windows has it. The thumb is about 11 px
        // wide and its edges, not its middle, are what reaches the ends of the channel, so the middle starts about
        // 5 px inside the channel. (Measured with a test program at 96 DPI; the sizes come from Windows, so other DPIs follow.)
        private (double Start, double Span, int ThumbLeft, int ThumbRight) Travel()
        {
            if (IsHandleCreated)
            {
                NativeRect channel = default;
                NativeRect thumb = default;
                SendMessage(Handle, TBM_GETCHANNELRECT, IntPtr.Zero, ref channel);
                SendMessage(Handle, TBM_GETTHUMBRECT, IntPtr.Zero, ref thumb);
                int thumbWidth = thumb.Right - thumb.Left;
                if (thumbWidth > 0 && channel.Right - channel.Left > thumbWidth)
                {
                    return (channel.Left + thumbWidth / 2.0, channel.Right - channel.Left - thumbWidth, thumb.Left, thumb.Right);
                }
            }
            int pad = LogicalToDeviceUnits(8);   // (not created yet: the old estimate)
            return (pad, Math.Max(Width - 2 * pad, 1), -1, -1);
        }

        // Where the middle of the thumb is on screen when the value is at this position (0 to 1). Windows puts the thumb's left edge on
        // a whole pixel (the channel start plus the position, rounded), so the same rounding is done here and a mark is at the
        // middle of the thumb, not up to a pixel beside it.
        private double XAt(double ratio)
        {
            (double start, double span, int thumbLeft, int thumbRight) = Travel();
            double half = thumbLeft >= 0 ? (thumbRight - thumbLeft) / 2.0 : 0;
            return Math.Round(start - half + ratio * span) + half;
        }

        // Marks drawn along the lower edge, over what Windows paints: little triangles (chapters, the cuts of a split)
        // and a thin shaded band (the part that is kept or removed). Positions are 0 to 1 along the bar. They are
        // drawn at the bottom so they never cover the thumb, which sits in the middle.
        private double[] _chapterMarks = [];
        private double[] _cutMarks = [];
        private (double From, double To)? _band;
        private Color _bandColor = Color.Transparent;
        private static readonly Color ChapterMarkColor = Color.FromArgb(200, 200, 200);
        private static readonly Color CutMarkColor = Color.FromArgb(255, 170, 40);

        public void SetMarks(double[] chapterMarks, double[] cutMarks, (double From, double To)? band, Color bandColor)
        {
            if (chapterMarks.SequenceEqual(_chapterMarks) && cutMarks.SequenceEqual(_cutMarks) && band == _band && bandColor == _bandColor)
            {
                return;
            }
            _chapterMarks = chapterMarks;
            _cutMarks = cutMarks;
            _band = band;
            _bandColor = bandColor;
            Invalidate();
        }

        private void PaintMarks()
        {
            if (_chapterMarks.Length == 0 && _cutMarks.Length == 0 && _band == null)
            {
                return;
            }

            int bottom = Height - 1;
            using Graphics g = Graphics.FromHwnd(Handle);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (_band is { } band)
            {
                int x1 = (int)Math.Round(XAt(band.From));
                int x2 = (int)Math.Round(XAt(band.To));
                using SolidBrush brush = new(_bandColor);
                g.FillRectangle(brush, x1, bottom - LogicalToDeviceUnits(4), Math.Max(x2 - x1, 1), LogicalToDeviceUnits(4));
            }

            int half = LogicalToDeviceUnits(4);
            int rise = LogicalToDeviceUnits(7);
            foreach ((double[] marks, Color color) in new[] { (_chapterMarks, ChapterMarkColor), (_cutMarks, CutMarkColor) })
            {
                using SolidBrush brush = new(color);
                foreach (double mark in marks)
                {
                    float x = (float)XAt(mark);
                    g.FillPolygon(brush, new[] { new PointF(x - half, bottom), new PointF(x + half, bottom), new PointF(x, bottom - rise) });
                }
            }
        }

        // The position (0 to 1) of the bar under a pointer at x (in the control's pixels).
        public double RatioAt(int x)
        {
            (double start, double span, _, _) = Travel();
            return Math.Clamp((x - start) / span, 0, 1);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_LBUTTONDOWN && Orientation == Orientation.Horizontal)
            {
                int x = (short)((long)m.LParam & 0xFFFF);
                (double start, double span, int thumbLeft, int thumbRight) = Travel();
                double thumbX = start + (double)(Value - Minimum) / Math.Max(Maximum - Minimum, 1) * span;

                // A click on the thumb itself starts a normal drag.
                bool onThumb = thumbLeft >= 0 ? x >= thumbLeft && x < thumbRight : Math.Abs(x - thumbX) <= LogicalToDeviceUnits(8);
                if (!onThumb)
                {
                    Value = Minimum + (int)Math.Round(RatioAt(x) * (Maximum - Minimum));
                    OnScroll(EventArgs.Empty);
                }
            }
            base.WndProc(ref m);
            if (m.Msg == WM_PAINT && Orientation == Orientation.Horizontal)
            {
                PaintMarks();
            }
        }
    }

    // A button that draws its own icon, so it can be filled and take the colors of the dark theme.
    // BackColor is the button color, ForeColor the icon color.
    internal enum IconKind { Play, Pause, Stop, Camera, Volume, Muted, PreviousTune, NextTune, More, Bookmark, PreviousChapter, NextChapter, Rewind, FastForward, Record, RecordStop }

    internal sealed class IconButton : Button
    {
        private IconKind _icon;
        private Color? _mutedColor;
        private bool _hot;
        private bool _down;

        public IconButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        // Color of the muted icon; null = same as ForeColor.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color? MutedColor
        {
            get => _mutedColor;
            set { _mutedColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public IconKind Icon
        {
            get => _icon;
            set { _icon = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hot = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hot = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color back = !Enabled ? BackColor : _down ? Lighten(BackColor, 0.25f) : _hot ? Lighten(BackColor, 0.12f) : BackColor;
            Color fore = !Enabled ? Color.FromArgb(110, 110, 110) : _icon == IconKind.Muted && _mutedColor != null ? _mutedColor.Value : ForeColor;
            g.Clear(back);

            // The icon is drawn in a square box of about half the button height.
            float size = Math.Min(Width, Height) * 0.5f;
            RectangleF box = new((Width - size) / 2, (Height - size) / 2, size, size);
            using SolidBrush brush = new(fore);
            using Pen pen = new(fore, Math.Max(1.5f, size * 0.09f)) { StartCap = LineCap.Round, EndCap = LineCap.Round };

            PointF P(float x, float y) => new(box.X + x * box.Width, box.Y + y * box.Height);
            RectangleF R(float x, float y, float w, float h) => new(box.X + x * box.Width, box.Y + y * box.Height, w * box.Width, h * box.Height);

            switch (_icon)
            {
                case IconKind.Play:
                    g.FillPolygon(brush, new[] { P(0.18f, 0f), P(0.18f, 1f), P(0.96f, 0.5f) });
                    break;
                case IconKind.Pause:
                    g.FillRectangle(brush, R(0.10f, 0f, 0.32f, 1f));
                    g.FillRectangle(brush, R(0.58f, 0f, 0.32f, 1f));
                    break;
                case IconKind.Stop:
                    g.FillRectangle(brush, R(0.08f, 0.08f, 0.84f, 0.84f));
                    break;
                case IconKind.Record:   // a filled circle (the button is red)
                    g.FillEllipse(brush, R(0.04f, 0.04f, 0.92f, 0.92f));
                    break;
                case IconKind.RecordStop:   // a filled square while it records (the next click stops); the same size as the Stop button's square
                    g.FillRectangle(brush, R(0.08f, 0.08f, 0.84f, 0.84f));
                    break;
                case IconKind.PreviousChapter:   // a bar and one triangle, as VLC draws the chapter buttons
                    g.FillRectangle(brush, R(0.08f, 0.05f, 0.14f, 0.90f));
                    g.FillPolygon(brush, new[] { P(0.95f, 0.05f), P(0.95f, 0.95f), P(0.30f, 0.5f) });
                    break;
                case IconKind.Rewind:   // two triangles pointing left, touching
                    g.FillPolygon(brush, new[] { P(0.50f, 0.10f), P(0.50f, 0.90f), P(0.02f, 0.5f) });
                    g.FillPolygon(brush, new[] { P(0.98f, 0.10f), P(0.98f, 0.90f), P(0.50f, 0.5f) });
                    break;
                case IconKind.FastForward:   // two triangles pointing right, touching
                    g.FillPolygon(brush, new[] { P(0.02f, 0.10f), P(0.02f, 0.90f), P(0.50f, 0.5f) });
                    g.FillPolygon(brush, new[] { P(0.50f, 0.10f), P(0.50f, 0.90f), P(0.98f, 0.5f) });
                    break;
                case IconKind.More:
                    foreach (float cx in new[] { 0.10f, 0.50f, 0.90f })
                    {
                        g.FillEllipse(brush, R(cx - 0.12f, 0.38f, 0.24f, 0.24f));
                    }
                    break;
                case IconKind.NextChapter:
                    g.FillRectangle(brush, R(0.78f, 0.05f, 0.14f, 0.90f));
                    g.FillPolygon(brush, new[] { P(0.05f, 0.05f), P(0.05f, 0.95f), P(0.70f, 0.5f) });
                    break;
                case IconKind.PreviousTune:   // a bar and two triangles: previous tune / track
                    g.FillRectangle(brush, R(0.0f, 0.05f, 0.12f, 0.90f));
                    g.FillPolygon(brush, new[] { P(0.55f, 0.05f), P(0.55f, 0.95f), P(0.15f, 0.5f) });
                    g.FillPolygon(brush, new[] { P(0.98f, 0.05f), P(0.98f, 0.95f), P(0.58f, 0.5f) });
                    break;
                case IconKind.NextTune:
                    g.FillRectangle(brush, R(0.88f, 0.05f, 0.12f, 0.90f));
                    g.FillPolygon(brush, new[] { P(0.02f, 0.05f), P(0.02f, 0.95f), P(0.42f, 0.5f) });
                    g.FillPolygon(brush, new[] { P(0.45f, 0.05f), P(0.45f, 0.95f), P(0.85f, 0.5f) });
                    break;
                case IconKind.Camera:
                    g.FillRectangle(brush, R(0.30f, 0.05f, 0.40f, 0.25f));
                    g.FillRectangle(brush, R(0f, 0.22f, 1f, 0.70f));
                    using (SolidBrush hole = new(back))
                    {
                        g.FillEllipse(hole, R(0.30f, 0.34f, 0.40f, 0.40f));
                    }
                    g.FillEllipse(brush, R(0.38f, 0.42f, 0.24f, 0.24f));
                    break;
                case IconKind.Bookmark:   // a ribbon with a notch at the bottom
                    g.FillPolygon(brush, new[] { P(0.17f, 0f), P(0.83f, 0f), P(0.83f, 1f), P(0.5f, 0.70f), P(0.17f, 1f) });
                    break;
                case IconKind.Volume:
                case IconKind.Muted:
                    g.FillPolygon(brush, new[] { P(0f, 0.34f), P(0.22f, 0.34f), P(0.52f, 0.08f), P(0.52f, 0.92f), P(0.22f, 0.66f), P(0f, 0.66f) });
                    if (_icon == IconKind.Volume)
                    {
                        g.DrawArc(pen, R(0.40f, 0.30f, 0.40f, 0.40f), -50, 100);
                        g.DrawArc(pen, R(0.30f, 0.12f, 0.70f, 0.76f), -50, 100);
                    }
                    else
                    {
                        g.DrawLine(pen, P(0.68f, 0.34f), P(1f, 0.66f));
                        g.DrawLine(pen, P(1f, 0.34f), P(0.68f, 0.66f));
                    }
                    break;
            }

            if (Focused && ShowFocusCues)
            {
                using Pen focus = new(Color.FromArgb(120, fore)) { DashStyle = DashStyle.Dot };
                g.DrawRectangle(focus, 2, 2, Width - 5, Height - 5);
            }
        }

        private static Color Lighten(Color c, float amount)
        {
            return Color.FromArgb(c.R + (int)((255 - c.R) * amount), c.G + (int)((255 - c.G) * amount), c.B + (int)((255 - c.B) * amount));
        }
    }

    // Colors for the right-click menu in the dark theme.
    // The line between two groups of menu items: the standard one is dark gray on dark gray and hard to see. Same idea as the menus of
    // SweWolf File Explorer (2026-11-22): one clear line, a little in from the sides.
    internal sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        public DarkMenuRenderer(ProfessionalColorTable colors) : base(colors) { }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            if (e.Vertical)
            {
                base.OnRenderSeparator(e);
                return;
            }
            int y = e.Item.Height / 2;
            using var pen = new Pen(Color.FromArgb(135, 135, 135));
            e.Graphics.DrawLine(pen, 8, y, e.Item.Width - 8, y);
        }
    }

    internal sealed class DarkColorTable : ProfessionalColorTable
    {
        private static readonly Color Back = Color.FromArgb(43, 43, 43);
        private static readonly Color Hover = Color.FromArgb(70, 70, 70);
        private static readonly Color Line = Color.FromArgb(80, 80, 80);

        public override Color ToolStripDropDownBackground => Back;
        public override Color ImageMarginGradientBegin => Back;
        public override Color ImageMarginGradientMiddle => Back;
        public override Color ImageMarginGradientEnd => Back;
        public override Color MenuBorder => Line;
        public override Color MenuItemBorder => Hover;
        public override Color MenuItemSelected => Hover;
        public override Color MenuItemSelectedGradientBegin => Hover;
        public override Color MenuItemSelectedGradientEnd => Hover;
        public override Color MenuItemPressedGradientBegin => Hover;
        public override Color MenuItemPressedGradientMiddle => Hover;
        public override Color MenuItemPressedGradientEnd => Hover;
        public override Color SeparatorDark => Line;
        public override Color SeparatorLight => Line;
        public override Color CheckBackground => Hover;
        public override Color CheckSelectedBackground => Hover;
        public override Color CheckPressedBackground => Hover;
    }
}
