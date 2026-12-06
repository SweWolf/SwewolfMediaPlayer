// SettingsForm.cs: Tools > Settings. Modeled on MP3toMP4's SettingsForm; the values live in AppSettings.
//
// History:
//   2026-10-15  First version: Start Player in Full Screen Mode, Check for New Version at Startup.
//   2026-10-16  The full screen option is for video files only. Added Show Thumbnail Previews on the Seek Bar.
//   2026-10-16  Resume group: Save Resume Point for (video and audio / video and long audio) and the length in minutes.
//   2026-10-16  Resume (Yes / Ask / No) is its own drop-down; the length box is hidden, not disabled, when it does not apply.
//   2026-10-16  Move the Resume Point Back by N seconds (default 10).
//   2026-10-16  Resume = No hides the other settings of the group.
//   2026-11-13  "Save Resume Point for" is the checkbox Resume Audio Files (off by default) with the minimum length in minutes.
//   2026-10-23  Cover Picture Size for Music Files (Medium / Maximum) in the Player group.
//   2026-10-27  Show Track Menus Only When There Is a Choice in the Player group.
//   2026-11-08  Look of the Previous and Next Buttons (Modern / Classic) in the Player group.
//   2026-11-10  Saved Frames group: Default Folder for Saved Frames (text box, Browse, grey hint; blank = the folder of the video).
//   2026-11-10  Open a Media File group: Default Start Folder for Browsing (text box, Browse, grey hint; blank = the last folder used).
//   2026-11-12  Side of the Tune and Channel Lists (Right / Left) in the Player group.
//   2026-11-26  Folder for Saved IPTV Playlists (Open a Media File group); the groups scroll when the window would be taller than the screen.
//   2026-12-04  Folder for Saved IPTV Lists (was Playlists).
//   2026-10-26  "Turn On Subtitles When a Video Opens" (the default for videos with no choice of their own) in the Player group.
//   2026-12-06  Fade group: the master switch (also in the player's Playback options), closing the window, switching tracks, switching channels, video too.
//   2026-12-06  Fade-out length and Fade-in length (Short / Medium / Long).
//   2026-12-06  Tabs (DarkTabControl); new SettingsForm(fadeOnly: true) opens on the Fade tab with the other tabs disabled.

namespace SwewolfMediaPlayer
{
    internal partial class SettingsForm : Form
    {
        // fadeOnly: opened from the Playback options (right-click the fade check box): the Fade tab is shown and the other tabs are disabled.
        public SettingsForm(bool fadeOnly = false)
        {
            InitializeComponent();
            Icon = Program.LoadIcon();
            TextBoxStyle.Apply(txtFramesFolder);
            TextBoxStyle.Apply(txtOpenFolder);
            TextBoxStyle.Apply(txtPlaylistFolder);

            // The groups sit on tabs; OK and Cancel stay at the bottom, below all of them.
            // To move a group to another tab, change the AddTab lines (nothing else depends on the grouping).
            // DarkTabControl: the native tab control stays light in the dark color mode.
            _tabs = new DarkTabControl { Name = "tabs", Location = new Point(12, 12), TabIndex = 0, PageColor = BackColor, Padding = new Point(9, 5) };
            SuspendLayout();
            AddTab("Player", grpPlayer);
            AddTab("Resume", grpResume);
            AddTab("Fade", grpFade);
            AddTab("Folders", grpOpen, grpFrames);
            AddTab("Updates", grpUpdate);
            Controls.Add(_tabs);
            ResumeLayout(false);

            ApplyLayout();
            SizeWindow();

            if (fadeOnly)
            {
                TabPage fade = (TabPage)grpFade.Parent!;
                _tabs.SelectedTab = fade;
                foreach (TabPage page in _tabs.TabPages)
                {
                    page.Enabled = page == fade;
                }
            }
        }

        private TabControl _tabs = null!;

        // One tab with its groups stacked from the top. (The numbers are the 96 dpi ones of the Designer; the window scales them.)
        private void AddTab(string title, params GroupBox[] groups)
        {
            var page = new TabPage(title) { UseVisualStyleBackColor = false, BackColor = BackColor, AutoScroll = true };
            int y = TabMargin;
            foreach (GroupBox group in groups)
            {
                group.Location = new Point(TabMargin, y);
                page.Controls.Add(group);
                y = group.Bottom + 12;
            }
            _tabs.TabPages.Add(page);
        }

        private const int TabMargin = 8;

        // Browse for the folder; it starts where the box points now, when that folder exists.
        private void btnBrowseFrames_Click(object? sender, EventArgs e)
        {
            BrowseFolder(txtFramesFolder, "Choose the default folder for saved frames.");
        }

        private void btnBrowseOpen_Click(object? sender, EventArgs e)
        {
            BrowseFolder(txtOpenFolder, "Choose the folder where browsing for a media file starts.");
        }

        private void btnBrowsePlaylists_Click(object? sender, EventArgs e)
        {
            BrowseFolder(txtPlaylistFolder, "Choose the folder where you keep your downloaded IPTV lists.");
        }

        private void BrowseFolder(TextBox box, string description)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = description,
                UseDescriptionForTitle = true,
                InitialDirectory = Directory.Exists(box.Text.Trim()) ? box.Text.Trim() : ""
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                box.Text = dialog.SelectedPath;
            }
        }

        // The Designer sets ClientSize before ControlBox = false / FixedDialog, and changing
        // those keeps the window size, so the client area ends up ~33 px too short and the
        // bottom-anchored OK/Cancel slide up over the last group. Size it from the layout instead.
        // ApplyLayout is also used when the Resume group grows or shrinks (the length box is only there for "Video Files and Long Audio Files").
        private void ApplyLayout()
        {
            // Video and audio files have their own settings. The rewind row is only there when something is saved at all;
            // the audio rows only when Resume Audio Files is checked.
            bool videoOn = cboResumeMode.SelectedIndex != 2;
            bool audioOn = chkResumeAudio.Checked;
            bool rewindOn = videoOn || audioOn;
            lblRewind.Visible = nudRewind.Visible = lblSeconds.Visible = rewindOn;
            lblAudioMode.Visible = cboAudioMode.Visible = audioOn;
            lblAudioMinutes.Visible = nudAudioMinutes.Visible = lblMinutes.Visible = audioOn;

            int y = 92;
            if (rewindOn)
            {
                lblRewind.Top = lblSeconds.Top = y;
                nudRewind.Top = y - 4;
                y += 38;
            }
            chkResumeAudio.Top = y;
            y += 30;
            if (audioOn)
            {
                lblAudioMode.Top = y + 4;
                cboAudioMode.Top = y;
                y += 30;
                lblAudioMinutes.Top = lblMinutes.Top = y + 4;
                nudAudioMinutes.Top = y;
                y += 30;
            }

            grpResume.Height = y + 6;
        }

        // The window is as large as the biggest tab; OK and Cancel sit below the tabs.
        // Called once, from the constructor, so the numbers are the 96 dpi ones of the Designer (the window scales them).
        private void SizeWindow()
        {
            int pageHeight = 0;
            foreach (TabPage page in _tabs.TabPages)
            {
                foreach (Control group in page.Controls)
                {
                    pageHeight = Math.Max(pageHeight, group.Bottom + TabMargin);
                }
            }
            const int tabHeader = 30;   // the tab buttons plus the frame; the page sits below them
            int pageWidth = grpPlayer.Width + 2 * TabMargin;
            _tabs.Size = new Size(pageWidth + 8, pageHeight + tabHeader);
            int buttonRow = 12 + btnOK.Height + 12;
            ClientSize = new Size(_tabs.Right + 12, _tabs.Bottom + buttonRow);
            btnOK.Top = btnCancel.Top = ClientSize.Height - 12 - btnOK.Height;
            btnCancel.Left = ClientSize.Width - 12 - btnCancel.Width;
            btnOK.Left = btnCancel.Left - 6 - btnOK.Width;
        }


        private void SettingsForm_Load(object? sender, EventArgs e)
        {
            AppSettings settings = AppSettings.Load();
            chkStartFullScreen.Checked = settings.StartFullScreenForVideo;
            chkSeekThumbnails.Checked = settings.ShowSeekBarThumbnails;
            chkChapterMarks.Checked = settings.ShowChapterMarks;
            chkShowSubtitles.Checked = settings.ShowSubtitles;
            chkTrackMenus.Checked = settings.TrackMenusOnlyWithChoice;
            chkFadeEnabled.Checked = settings.FadeEnabled;
            chkFadeClose.Checked = settings.FadeOnClose;
            chkFadeTrack.Checked = settings.FadeOnTrackSwitch;
            chkFadeChannel.Checked = settings.FadeOnChannelSwitch;
            chkFadeVideo.Checked = settings.FadeVideo;
            cboFadeOut.SelectedIndex = Math.Clamp(settings.FadeOutLength, 0, cboFadeOut.Items.Count - 1);
            cboFadeIn.SelectedIndex = Math.Clamp(settings.FadeInLength, 0, cboFadeIn.Items.Count - 1);
            ShowFadeOptions();
            cboNewVersionCheck.SelectedItem = settings.CheckForUpdatesOnStartup ? "Yes" : "No";
            txtFramesFolder.Text = settings.SaveFramesFolder ?? "";
            txtOpenFolder.Text = settings.MediaStartFolder ?? "";
            txtPlaylistFolder.Text = settings.PlaylistFolder ?? "";
            cboCoverSize.SelectedIndex = Math.Clamp(settings.CoverPictureSize, 0, 1);
            cboButtonLook.SelectedIndex = settings.ClassicTrackButtons ? 1 : 0;
            cboListSide.SelectedIndex = Math.Clamp(settings.ListSide, 0, 1);
            nudNoticeSeconds.Value = Math.Clamp(settings.PlaylistNoticeSeconds, (int)nudNoticeSeconds.Minimum, (int)nudNoticeSeconds.Maximum);
            cboResumeMode.SelectedIndex = Math.Clamp(settings.ResumeWhenOpening, 0, 2);
            chkResumeAudio.Checked = settings.ResumeAudioFiles;
            cboAudioMode.SelectedIndex = Math.Clamp(settings.ResumeAudioMode, 0, 1);
            nudRewind.Value = Math.Clamp(settings.ResumeRewindSeconds, (int)nudRewind.Minimum, (int)nudRewind.Maximum);
            nudAudioMinutes.Value = Math.Clamp(settings.ResumeAudioMinMinutes, (int)nudAudioMinutes.Minimum, (int)nudAudioMinutes.Maximum);
        }

        // The four options under the master switch only count while it is on: they are greyed out otherwise.
        private void chkFadeEnabled_CheckedChanged(object? sender, EventArgs e)
        {
            ShowFadeOptions();
        }

        private void ShowFadeOptions()
        {
            chkFadeClose.Enabled = chkFadeTrack.Enabled = chkFadeChannel.Enabled = chkFadeVideo.Enabled = chkFadeEnabled.Checked;
            lblFadeOut.Enabled = cboFadeOut.Enabled = lblFadeIn.Enabled = cboFadeIn.Enabled = chkFadeEnabled.Checked;
        }

        // The number of minutes only matters for "Resume Audio Files": otherwise it is not shown.
        private void chkResumeAudio_CheckedChanged(object? sender, EventArgs e)
        {
            ApplyLayout();
        }

        private void cboResumeMode_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ApplyLayout();
        }

        private void btnOK_Click(object? sender, EventArgs e)
        {
            // Load again, so nothing else in the file (e.g. When the Video Ends) is overwritten.
            AppSettings settings = AppSettings.Load();
            settings.StartFullScreenForVideo = chkStartFullScreen.Checked;
            settings.ShowSeekBarThumbnails = chkSeekThumbnails.Checked;
            settings.ShowChapterMarks = chkChapterMarks.Checked;
            settings.ShowSubtitles = chkShowSubtitles.Checked;
            settings.TrackMenusOnlyWithChoice = chkTrackMenus.Checked;
            settings.FadeEnabled = chkFadeEnabled.Checked;
            settings.FadeOnClose = chkFadeClose.Checked;
            settings.FadeOnTrackSwitch = chkFadeTrack.Checked;
            settings.FadeOnChannelSwitch = chkFadeChannel.Checked;
            settings.FadeVideo = chkFadeVideo.Checked;
            settings.FadeOutLength = Math.Max(0, cboFadeOut.SelectedIndex);
            settings.FadeInLength = Math.Max(0, cboFadeIn.SelectedIndex);
            settings.CheckForUpdatesOnStartup = cboNewVersionCheck.SelectedItem?.ToString() != "No";
            settings.SaveFramesFolder = txtFramesFolder.Text.Trim().Trim('"');
            settings.MediaStartFolder = txtOpenFolder.Text.Trim().Trim('"');
            settings.PlaylistFolder = txtPlaylistFolder.Text.Trim().Trim('"');
            settings.CoverPictureSize = Math.Max(0, cboCoverSize.SelectedIndex);
            settings.ClassicTrackButtons = cboButtonLook.SelectedIndex == 1;
            settings.ListSide = Math.Max(0, cboListSide.SelectedIndex);
            settings.PlaylistNoticeSeconds = (int)nudNoticeSeconds.Value;
            settings.ResumeWhenOpening = Math.Max(0, cboResumeMode.SelectedIndex);
            settings.ResumeAudioFiles = chkResumeAudio.Checked;
            settings.ResumeAudioMode = Math.Max(0, cboAudioMode.SelectedIndex);
            settings.ResumeRewindSeconds = (int)nudRewind.Value;
            settings.ResumeAudioMinMinutes = (int)nudAudioMinutes.Value;
            settings.Save();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
