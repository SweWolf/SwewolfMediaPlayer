namespace SwewolfMediaPlayer
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTip = new ToolTip(components);
            grpPlayer = new GroupBox();
            chkStartFullScreen = new CheckBox();
            chkSeekThumbnails = new CheckBox();
            chkChapterMarks = new CheckBox();
            chkShowSubtitles = new CheckBox();
            chkTrackMenus = new CheckBox();
            lblCoverSize = new Label();
            cboCoverSize = new ComboBox();
            lblButtonLook = new Label();
            cboButtonLook = new ComboBox();
            lblListSide = new Label();
            cboListSide = new ComboBox();
            grpFade = new GroupBox();
            chkFadeEnabled = new CheckBox();
            chkFadeClose = new CheckBox();
            chkFadeTrack = new CheckBox();
            chkFadeChannel = new CheckBox();
            chkFadeVideo = new CheckBox();
            lblFadeOut = new Label();
            cboFadeOut = new ComboBox();
            lblFadeIn = new Label();
            cboFadeIn = new ComboBox();
            grpOpen = new GroupBox();
            lblOpenFolder = new Label();
            txtOpenFolder = new TextBox();
            btnBrowseOpen = new Button();
            lblOpenHint = new Label();
            lblPlaylistFolder = new Label();
            txtPlaylistFolder = new TextBox();
            btnBrowsePlaylists = new Button();
            lblPlaylistHint = new Label();
            grpResume = new GroupBox();
            lblResumeMode = new Label();
            cboResumeMode = new ComboBox();
            lblRewind = new Label();
            nudRewind = new NumericUpDown();
            lblNoticeSeconds = new Label();
            nudNoticeSeconds = new NumericUpDown();
            lblSeconds = new Label();
            chkResumeAudio = new CheckBox();
            lblAudioMode = new Label();
            cboAudioMode = new ComboBox();
            lblAudioMinutes = new Label();
            nudAudioMinutes = new NumericUpDown();
            lblMinutes = new Label();
            grpFrames = new GroupBox();
            lblFramesFolder = new Label();
            txtFramesFolder = new TextBox();
            btnBrowseFrames = new Button();
            lblFramesHint = new Label();
            grpUpdate = new GroupBox();
            cboNewVersionCheck = new ComboBox();
            lblNewVersionCheck = new Label();
            btnOK = new Button();
            btnCancel = new Button();
            grpPlayer.SuspendLayout();
            grpFade.SuspendLayout();
            grpOpen.SuspendLayout();
            grpResume.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRewind).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNoticeSeconds).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAudioMinutes).BeginInit();
            grpFrames.SuspendLayout();
            grpUpdate.SuspendLayout();
            SuspendLayout();
            //
            // toolTip
            //
            toolTip.AutoPopDelay = 15000;
            toolTip.InitialDelay = 400;
            toolTip.ReshowDelay = 100;
            //
            // grpPlayer
            //
            grpPlayer.Controls.Add(chkStartFullScreen);
            grpPlayer.Controls.Add(chkSeekThumbnails);
            grpPlayer.Controls.Add(chkChapterMarks);
            grpPlayer.Controls.Add(chkShowSubtitles);
            grpPlayer.Controls.Add(chkTrackMenus);
            grpPlayer.Controls.Add(lblCoverSize);
            grpPlayer.Controls.Add(cboCoverSize);
            grpPlayer.Controls.Add(lblButtonLook);
            grpPlayer.Controls.Add(cboButtonLook);
            grpPlayer.Controls.Add(lblListSide);
            grpPlayer.Controls.Add(cboListSide);
            grpPlayer.Controls.Add(lblNoticeSeconds);
            grpPlayer.Controls.Add(nudNoticeSeconds);
            grpPlayer.Location = new Point(12, 12);
            grpPlayer.Name = "grpPlayer";
            grpPlayer.Size = new Size(360, 372);
            grpPlayer.TabIndex = 0;
            grpPlayer.TabStop = false;
            grpPlayer.Text = "Player";
            //
            // chkStartFullScreen
            //
            chkStartFullScreen.AutoSize = true;
            chkStartFullScreen.Location = new Point(10, 24);
            chkStartFullScreen.Name = "chkStartFullScreen";
            chkStartFullScreen.Size = new Size(280, 19);
            chkStartFullScreen.TabIndex = 0;
            chkStartFullScreen.Text = "Start player in &full screen mode for video files";
            toolTip.SetToolTip(chkStartFullScreen, "Open every video file in full screen mode, whether it is opened\r\nfrom the main window or from the command line.\r\nAudio files never open in full screen mode.\r\nPress Esc to leave full screen mode.");
            chkStartFullScreen.UseVisualStyleBackColor = true;
            //
            // chkSeekThumbnails
            //
            chkSeekThumbnails.AutoSize = true;
            chkSeekThumbnails.Location = new Point(10, 50);
            chkSeekThumbnails.Name = "chkSeekThumbnails";
            chkSeekThumbnails.Size = new Size(240, 19);
            chkSeekThumbnails.TabIndex = 1;
            chkSeekThumbnails.Text = "Show &thumbnail previews on the seek bar";
            toolTip.SetToolTip(chkSeekThumbnails, "Show a small picture of the video at the pointer\r\nwhile you point at the seek bar. Video files only.\r\nIt needs FFmpeg (ffmpeg.exe in the program folder or in the PATH);\r\nwithout it nothing is shown.");
            chkSeekThumbnails.UseVisualStyleBackColor = true;
            //
            // chkChapterMarks
            //
            chkChapterMarks.AutoSize = true;
            chkChapterMarks.Location = new Point(10, 76);
            chkChapterMarks.Name = "chkChapterMarks";
            chkChapterMarks.Size = new Size(240, 19);
            chkChapterMarks.TabIndex = 2;
            chkChapterMarks.Text = "Show chapter &marks on the seek bar";
            toolTip.SetToolTip(chkChapterMarks, "Show a small triangle under the seek bar where each chapter\r\nof a file starts (files that have chapters, such as MKV, MP4 and DVD).");
            chkChapterMarks.UseVisualStyleBackColor = true;
            //
            // chkShowSubtitles
            //
            chkShowSubtitles.AutoSize = true;
            chkShowSubtitles.Location = new Point(10, 102);
            chkShowSubtitles.Name = "chkShowSubtitles";
            chkShowSubtitles.Size = new Size(240, 19);
            chkShowSubtitles.TabIndex = 3;
            chkShowSubtitles.Text = "Turn on subtitles when a &video opens";
            toolTip.SetToolTip(chkShowSubtitles, "Show the subtitles of a video the first time you open it.\r\nA choice you make in the right-click menu (or with the C key)\r\nis remembered for that video and used instead.");
            chkShowSubtitles.UseVisualStyleBackColor = true;
            //
            // chkTrackMenus
            //
            chkTrackMenus.AutoSize = true;
            chkTrackMenus.Location = new Point(10, 128);
            chkTrackMenus.Name = "chkTrackMenus";
            chkTrackMenus.Size = new Size(300, 19);
            chkTrackMenus.TabIndex = 4;
            chkTrackMenus.Text = "Show track menus only when there is a &choice";
            toolTip.SetToolTip(chkTrackMenus, "In the right-click menu, show Audio track and Video track\r\nonly for a file that has more than one of them, and\r\nSubtitle track only for a file that has at least one\r\n(subtitles can also be turned off there).\r\nWhen this is off, the three menus are always shown,\r\nand greyed out when the file has none.");
            chkTrackMenus.UseVisualStyleBackColor = true;
            //
            // lblCoverSize
            //
            lblCoverSize.AutoSize = true;
            lblCoverSize.Location = new Point(10, 158);
            lblCoverSize.Name = "lblCoverSize";
            lblCoverSize.TabIndex = 5;
            lblCoverSize.Text = "Cover picture si&ze for music files";
            //
            // cboCoverSize
            //
            cboCoverSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCoverSize.FormattingEnabled = true;
            cboCoverSize.Items.AddRange(new object[] { "Medium", "Maximum" });
            cboCoverSize.Location = new Point(10, 176);
            cboCoverSize.Name = "cboCoverSize";
            cboCoverSize.Size = new Size(218, 23);
            cboCoverSize.TabIndex = 6;
            toolTip.SetToolTip(cboCoverSize, "How large the cover picture of a music file is shown.\r\nMedium is 75 percent of the largest size that fits the window.\r\nMaximum fills the video area.");
            //
            // lblButtonLook
            //
            lblButtonLook.AutoSize = true;
            lblButtonLook.Location = new Point(10, 212);
            lblButtonLook.Name = "lblButtonLook";
            lblButtonLook.TabIndex = 7;
            lblButtonLook.Text = "&Look of the previous and next buttons";
            //
            // cboButtonLook
            //
            cboButtonLook.DropDownStyle = ComboBoxStyle.DropDownList;
            cboButtonLook.FormattingEnabled = true;
            cboButtonLook.Items.AddRange(new object[] { "Modern", "Classic" });
            cboButtonLook.Location = new Point(10, 230);
            cboButtonLook.Name = "cboButtonLook";
            cboButtonLook.Size = new Size(218, 23);
            cboButtonLook.TabIndex = 8;
            toolTip.SetToolTip(cboButtonLook, "How the buttons for the previous and next tune or track look.\r\nModern has one triangle and a bar.\r\nClassic has two triangles and a bar.\r\nA player that is already open keeps its look until it is opened again.");
            //
            // lblListSide
            //
            lblListSide.AutoSize = true;
            lblListSide.Location = new Point(10, 266);
            lblListSide.Name = "lblListSide";
            lblListSide.TabIndex = 9;
            lblListSide.Text = "S&ide of the tune and channel lists";
            //
            // cboListSide
            //
            cboListSide.DropDownStyle = ComboBoxStyle.DropDownList;
            cboListSide.FormattingEnabled = true;
            cboListSide.Items.AddRange(new object[] { "Right", "Left" });
            cboListSide.Location = new Point(10, 284);
            cboListSide.Name = "cboListSide";
            cboListSide.Size = new Size(218, 23);
            cboListSide.TabIndex = 10;
            toolTip.SetToolTip(cboListSide, "Which side of the window the list of tunes (SID music)\r\nand the list of channels (an M3U list) are shown on.\r\nA player that is already open keeps its side until it is opened again.");
            //
            // lblNoticeSeconds
            //
            lblNoticeSeconds.AutoSize = true;
            lblNoticeSeconds.Location = new Point(10, 318);
            lblNoticeSeconds.Name = "lblNoticeSeconds";
            lblNoticeSeconds.TabIndex = 11;
            lblNoticeSeconds.Text = "Seconds to show a playlist error";
            //
            // nudNoticeSeconds
            //
            nudNoticeSeconds.Location = new Point(10, 336);
            nudNoticeSeconds.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudNoticeSeconds.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudNoticeSeconds.Name = "nudNoticeSeconds";
            nudNoticeSeconds.Size = new Size(60, 23);
            nudNoticeSeconds.TabIndex = 12;
            nudNoticeSeconds.Value = new decimal(new int[] { 10, 0, 0, 0 });
            toolTip.SetToolTip(nudNoticeSeconds, "When an item of a playlist cannot be played (missing or damaged), a message tells why.\r\nThis many seconds later the next item starts by itself. Next or Skip now does not wait.");
            //
            // grpFade
            //
            grpFade.Controls.Add(chkFadeEnabled);
            grpFade.Controls.Add(chkFadeClose);
            grpFade.Controls.Add(chkFadeTrack);
            grpFade.Controls.Add(chkFadeChannel);
            grpFade.Controls.Add(chkFadeVideo);
            grpFade.Controls.Add(lblFadeOut);
            grpFade.Controls.Add(cboFadeOut);
            grpFade.Controls.Add(lblFadeIn);
            grpFade.Controls.Add(cboFadeIn);
            grpFade.Location = new Point(12, 396);
            grpFade.Name = "grpFade";
            grpFade.Size = new Size(360, 224);
            grpFade.TabIndex = 1;
            grpFade.TabStop = false;
            grpFade.Text = "Fade";
            //
            // chkFadeEnabled
            //
            chkFadeEnabled.AutoSize = true;
            chkFadeEnabled.Location = new Point(10, 24);
            chkFadeEnabled.Name = "chkFadeEnabled";
            chkFadeEnabled.Size = new Size(240, 19);
            chkFadeEnabled.TabIndex = 0;
            chkFadeEnabled.Text = "Fade on pause, stop and resume";
            toolTip.SetToolTip(chkFadeEnabled, "A short fade-out when you pause or stop, and a short fade-in\r\nwhen you resume after a pause, so the sound does not\r\nstop with a hard cut. Starting a new file never fades in.\r\nThe same check box is in the Playback options of the player.");
            chkFadeEnabled.UseVisualStyleBackColor = true;
            chkFadeEnabled.CheckedChanged += chkFadeEnabled_CheckedChanged;
            //
            // chkFadeClose
            //
            chkFadeClose.AutoSize = true;
            chkFadeClose.Location = new Point(30, 50);
            chkFadeClose.Name = "chkFadeClose";
            chkFadeClose.Size = new Size(240, 19);
            chkFadeClose.TabIndex = 1;
            chkFadeClose.Text = "Fade when closing the window";
            toolTip.SetToolTip(chkFadeClose, "The sound fades out first, and the window closes\r\na fraction of a second later.");
            chkFadeClose.UseVisualStyleBackColor = true;
            //
            // chkFadeTrack
            //
            chkFadeTrack.AutoSize = true;
            chkFadeTrack.Location = new Point(30, 76);
            chkFadeTrack.Name = "chkFadeTrack";
            chkFadeTrack.Size = new Size(240, 19);
            chkFadeTrack.TabIndex = 2;
            chkFadeTrack.Text = "Fade when switching tracks";
            toolTip.SetToolTip(chkFadeTrack, "Next, Previous, or another file from a playlist or the explorer\r\nwhile something plays: the old sound fades out first, and the\r\nnext file starts a fraction of a second later.\r\nA file that ends by itself has nothing to fade.");
            chkFadeTrack.UseVisualStyleBackColor = true;
            //
            // chkFadeChannel
            //
            chkFadeChannel.AutoSize = true;
            chkFadeChannel.Location = new Point(30, 102);
            chkFadeChannel.Name = "chkFadeChannel";
            chkFadeChannel.Size = new Size(240, 19);
            chkFadeChannel.TabIndex = 3;
            chkFadeChannel.Text = "Fade when switching channels";
            toolTip.SetToolTip(chkFadeChannel, "Another channel is chosen in the channel list while one plays:\r\nthe old sound fades out first, and the new channel starts\r\na fraction of a second later.");
            chkFadeChannel.UseVisualStyleBackColor = true;
            //
            // chkFadeVideo
            //
            chkFadeVideo.AutoSize = true;
            chkFadeVideo.Location = new Point(30, 128);
            chkFadeVideo.Name = "chkFadeVideo";
            chkFadeVideo.Size = new Size(240, 19);
            chkFadeVideo.TabIndex = 4;
            chkFadeVideo.Text = "Fade for video too";
            toolTip.SetToolTip(chkFadeVideo, "Also fade the sound of videos and channels.\r\nWhen this is off, only audio files fade.");
            chkFadeVideo.UseVisualStyleBackColor = true;
            //
            // lblFadeOut
            //
            lblFadeOut.AutoSize = true;
            lblFadeOut.Location = new Point(10, 164);
            lblFadeOut.Name = "lblFadeOut";
            lblFadeOut.TabIndex = 5;
            lblFadeOut.Text = "Fade-out length";
            //
            // cboFadeOut
            //
            cboFadeOut.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFadeOut.FormattingEnabled = true;
            cboFadeOut.Items.AddRange(new object[] { "Short (0.25 s)", "Medium (0.6 s)", "Long (1 s)" });
            cboFadeOut.Location = new Point(10, 182);
            cboFadeOut.Name = "cboFadeOut";
            cboFadeOut.Size = new Size(160, 23);
            cboFadeOut.TabIndex = 6;
            toolTip.SetToolTip(cboFadeOut, "How long the sound takes to fade out when you pause, stop\r\nor close (and switch, if that is on above).");
            //
            // lblFadeIn
            //
            lblFadeIn.AutoSize = true;
            lblFadeIn.Location = new Point(190, 164);
            lblFadeIn.Name = "lblFadeIn";
            lblFadeIn.TabIndex = 7;
            lblFadeIn.Text = "Fade-in length";
            //
            // cboFadeIn
            //
            cboFadeIn.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFadeIn.FormattingEnabled = true;
            cboFadeIn.Items.AddRange(new object[] { "Short (0.15 s)", "Medium (0.5 s)", "Long (1 s)" });
            cboFadeIn.Location = new Point(190, 182);
            cboFadeIn.Name = "cboFadeIn";
            cboFadeIn.Size = new Size(160, 23);
            cboFadeIn.TabIndex = 8;
            toolTip.SetToolTip(cboFadeIn, "How long the sound takes to fade in when you resume after a pause.");
            //
            // grpOpen
            //
            grpOpen.Controls.Add(lblOpenFolder);
            grpOpen.Controls.Add(txtOpenFolder);
            grpOpen.Controls.Add(btnBrowseOpen);
            grpOpen.Controls.Add(lblOpenHint);
            grpOpen.Controls.Add(lblPlaylistFolder);
            grpOpen.Controls.Add(txtPlaylistFolder);
            grpOpen.Controls.Add(btnBrowsePlaylists);
            grpOpen.Controls.Add(lblPlaylistHint);
            grpOpen.Location = new Point(12, 256);
            grpOpen.Name = "grpOpen";
            grpOpen.Size = new Size(360, 194);
            grpOpen.TabIndex = 2;
            grpOpen.TabStop = false;
            grpOpen.Text = "Open a media file";
            //
            // lblOpenFolder
            //
            lblOpenFolder.AutoSize = true;
            lblOpenFolder.Location = new Point(10, 28);
            lblOpenFolder.Name = "lblOpenFolder";
            lblOpenFolder.TabIndex = 0;
            lblOpenFolder.Text = "Default start fol&der for browsing";
            //
            // txtOpenFolder
            //
            txtOpenFolder.Location = new Point(10, 46);
            txtOpenFolder.Name = "txtOpenFolder";
            txtOpenFolder.Size = new Size(260, 23);
            txtOpenFolder.TabIndex = 1;
            toolTip.SetToolTip(txtOpenFolder, "The folder that opens when you click Browse in the main window.\r\nThe Videos folder of Windows is the default.\r\nA folder that does not exist is skipped.\r\nWhile the program runs, the last folder you browsed in is used instead.\r\nLeave it blank to start in the last folder you used,\r\neven after the program has been closed.");
            //
            // btnBrowseOpen
            //
            btnBrowseOpen.Location = new Point(276, 45);
            btnBrowseOpen.Name = "btnBrowseOpen";
            btnBrowseOpen.Size = new Size(74, 25);
            btnBrowseOpen.TabIndex = 2;
            btnBrowseOpen.Text = "Bro&wse...";
            btnBrowseOpen.UseVisualStyleBackColor = true;
            btnBrowseOpen.Click += btnBrowseOpen_Click;
            //
            // lblOpenHint
            //
            lblOpenHint.ForeColor = SystemColors.GrayText;
            lblOpenHint.Location = new Point(10, 76);
            lblOpenHint.Name = "lblOpenHint";
            lblOpenHint.Size = new Size(340, 32);
            lblOpenHint.TabIndex = 3;
            lblOpenHint.Text = "Leave this blank to start in the last folder you used.";
            //
            // lblPlaylistFolder
            //
            lblPlaylistFolder.AutoSize = true;
            lblPlaylistFolder.Location = new Point(10, 114);
            lblPlaylistFolder.Name = "lblPlaylistFolder";
            lblPlaylistFolder.TabIndex = 4;
            lblPlaylistFolder.Text = "Folder for saved I&PTV lists";
            //
            // txtPlaylistFolder
            //
            txtPlaylistFolder.Location = new Point(10, 132);
            txtPlaylistFolder.Name = "txtPlaylistFolder";
            txtPlaylistFolder.Size = new Size(260, 23);
            txtPlaylistFolder.TabIndex = 5;
            toolTip.SetToolTip(txtPlaylistFolder, "The folder where you keep the IPTV lists (M3U files) that you have downloaded to this computer.\r\nLeave it blank if you have no such folder.");
            //
            // btnBrowsePlaylists
            //
            btnBrowsePlaylists.Location = new Point(276, 131);
            btnBrowsePlaylists.Name = "btnBrowsePlaylists";
            btnBrowsePlaylists.Size = new Size(74, 25);
            btnBrowsePlaylists.TabIndex = 6;
            btnBrowsePlaylists.Text = "Brow&se...";
            btnBrowsePlaylists.UseVisualStyleBackColor = true;
            btnBrowsePlaylists.Click += btnBrowsePlaylists_Click;
            //
            // lblPlaylistHint
            //
            lblPlaylistHint.ForeColor = SystemColors.GrayText;
            lblPlaylistHint.Location = new Point(10, 162);
            lblPlaylistHint.Name = "lblPlaylistHint";
            lblPlaylistHint.Size = new Size(340, 28);
            lblPlaylistHint.TabIndex = 7;
            lblPlaylistHint.Text = "The M3U lists you have downloaded.";
            //
            // grpResume
            //
            grpResume.Controls.Add(lblResumeMode);
            grpResume.Controls.Add(cboResumeMode);
            grpResume.Controls.Add(lblRewind);
            grpResume.Controls.Add(nudRewind);
            grpResume.Controls.Add(lblSeconds);
            grpResume.Controls.Add(chkResumeAudio);
            grpResume.Controls.Add(lblAudioMode);
            grpResume.Controls.Add(cboAudioMode);
            grpResume.Controls.Add(lblAudioMinutes);
            grpResume.Controls.Add(nudAudioMinutes);
            grpResume.Controls.Add(lblMinutes);
            grpResume.Location = new Point(12, 108);
            grpResume.Name = "grpResume";
            grpResume.Size = new Size(360, 224);
            grpResume.TabIndex = 3;
            grpResume.TabStop = false;
            grpResume.Text = "Resume";
            //
            // lblResumeMode
            //
            lblResumeMode.AutoSize = true;
            lblResumeMode.Location = new Point(10, 28);
            lblResumeMode.Name = "lblResumeMode";
            lblResumeMode.TabIndex = 0;
            lblResumeMode.Text = "&Resume video files";
            //
            // cboResumeMode
            //
            cboResumeMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cboResumeMode.FormattingEnabled = true;
            cboResumeMode.Items.AddRange(new object[] { "Yes", "Ask", "No" });
            cboResumeMode.Location = new Point(10, 46);
            cboResumeMode.Name = "cboResumeMode";
            cboResumeMode.Size = new Size(120, 23);
            cboResumeMode.TabIndex = 1;
            cboResumeMode.SelectedIndexChanged += cboResumeMode_SelectedIndexChanged;
            toolTip.SetToolTip(cboResumeMode, "What happens when you open a video file you stopped in before.\r\nYes: continue from where you stopped, without asking.\r\nAsk: ask first. Yes is chosen by itself after 10 seconds\r\nif you do not touch the mouse or the keyboard.\r\nNo: always start from the beginning,\r\nand the player does not remember where you stopped.");
            //
            // lblRewind
            //
            lblRewind.AutoSize = true;
            lblRewind.Location = new Point(10, 92);
            lblRewind.Name = "lblRewind";
            lblRewind.TabIndex = 2;
            lblRewind.Text = "Move the resume point &back by";
            //
            // nudRewind
            //
            nudRewind.Location = new Point(188, 88);
            nudRewind.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudRewind.Name = "nudRewind";
            nudRewind.Size = new Size(60, 23);
            nudRewind.TabIndex = 3;
            nudRewind.Value = new decimal(new int[] { 10, 0, 0, 0 });
            toolTip.SetToolTip(nudRewind, "The saved position is this many seconds before the point\r\nwhere you stopped, so you see a little of what came before.\r\n0 saves the exact point.\r\nExample: with 10 seconds, stopping at 2:00 saves 1:50.");
            //
            // lblSeconds
            //
            lblSeconds.AutoSize = true;
            lblSeconds.Location = new Point(254, 92);
            lblSeconds.Name = "lblSeconds";
            lblSeconds.TabIndex = 4;
            lblSeconds.Text = "seconds";
            //
            // chkResumeAudio
            //
            chkResumeAudio.AutoSize = true;
            chkResumeAudio.Location = new Point(10, 130);
            chkResumeAudio.Name = "chkResumeAudio";
            chkResumeAudio.TabIndex = 5;
            chkResumeAudio.Text = "Resume &audio files";
            chkResumeAudio.UseVisualStyleBackColor = true;
            chkResumeAudio.CheckedChanged += chkResumeAudio_CheckedChanged;
            toolTip.SetToolTip(chkResumeAudio, "Also remember where you stopped in audio files (songs, podcasts, audio books),\r\nbut only in files at least as long as the number of minutes below.\r\nVideo files are always remembered.\r\nThe position is kept in the library database\r\nthat SweWolf File Explorer uses too.");
            //
            // lblAudioMode
            //
            lblAudioMode.AutoSize = true;
            lblAudioMode.Location = new Point(28, 164);
            lblAudioMode.Name = "lblAudioMode";
            lblAudioMode.TabIndex = 6;
            lblAudioMode.Text = "When opening an audio file";
            //
            // cboAudioMode
            //
            cboAudioMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAudioMode.FormattingEnabled = true;
            cboAudioMode.Items.AddRange(new object[] { "Yes", "Ask" });
            cboAudioMode.Location = new Point(188, 160);
            cboAudioMode.Name = "cboAudioMode";
            cboAudioMode.Size = new Size(60, 23);
            cboAudioMode.TabIndex = 7;
            toolTip.SetToolTip(cboAudioMode, "Yes: continue from where you stopped, without asking.\r\nAsk: ask first. Yes is chosen by itself after 10 seconds\r\nif you do not touch the mouse or the keyboard.");
            //
            // lblAudioMinutes
            //
            lblAudioMinutes.AutoSize = true;
            lblAudioMinutes.Location = new Point(28, 194);
            lblAudioMinutes.Name = "lblAudioMinutes";
            lblAudioMinutes.TabIndex = 8;
            lblAudioMinutes.Text = "Only if the file is at least";
            //
            // nudAudioMinutes
            //
            nudAudioMinutes.Location = new Point(188, 190);
            nudAudioMinutes.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            nudAudioMinutes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAudioMinutes.Name = "nudAudioMinutes";
            nudAudioMinutes.Size = new Size(60, 23);
            nudAudioMinutes.TabIndex = 9;
            nudAudioMinutes.Value = new decimal(new int[] { 10, 0, 0, 0 });
            toolTip.SetToolTip(nudAudioMinutes, "Audio files of this length or longer get a resume point\r\n(for example podcasts and audio books).\r\nShorter ones do not.");
            //
            // lblMinutes
            //
            lblMinutes.AutoSize = true;
            lblMinutes.Location = new Point(254, 194);
            lblMinutes.Name = "lblMinutes";
            lblMinutes.TabIndex = 10;
            lblMinutes.Text = "minutes";
            //
            // grpFrames
            //
            grpFrames.Controls.Add(lblFramesFolder);
            grpFrames.Controls.Add(txtFramesFolder);
            grpFrames.Controls.Add(btnBrowseFrames);
            grpFrames.Controls.Add(lblFramesHint);
            grpFrames.Location = new Point(12, 334);
            grpFrames.Name = "grpFrames";
            grpFrames.Size = new Size(360, 116);
            grpFrames.TabIndex = 4;
            grpFrames.TabStop = false;
            grpFrames.Text = "Saved frames";
            //
            // lblFramesFolder
            //
            lblFramesFolder.AutoSize = true;
            lblFramesFolder.Location = new Point(10, 28);
            lblFramesFolder.Name = "lblFramesFolder";
            lblFramesFolder.TabIndex = 0;
            lblFramesFolder.Text = "Default &folder for saved frames";
            //
            // txtFramesFolder
            //
            txtFramesFolder.Location = new Point(10, 46);
            txtFramesFolder.Name = "txtFramesFolder";
            txtFramesFolder.Size = new Size(260, 23);
            txtFramesFolder.TabIndex = 1;
            toolTip.SetToolTip(txtFramesFolder, "The folder where the Save frame dialog starts.\r\nThe Pictures folder of Windows is the default.\r\nLeave it blank to start in the folder of the video file.\r\nA folder you choose in the dialog is used for that player window until it is closed.");
            //
            // btnBrowseFrames
            //
            btnBrowseFrames.Location = new Point(276, 45);
            btnBrowseFrames.Name = "btnBrowseFrames";
            btnBrowseFrames.Size = new Size(74, 25);
            btnBrowseFrames.TabIndex = 2;
            btnBrowseFrames.Text = "&Browse...";
            btnBrowseFrames.UseVisualStyleBackColor = true;
            btnBrowseFrames.Click += btnBrowseFrames_Click;
            //
            // lblFramesHint
            //
            lblFramesHint.ForeColor = SystemColors.GrayText;
            lblFramesHint.Location = new Point(10, 76);
            lblFramesHint.Name = "lblFramesHint";
            lblFramesHint.Size = new Size(340, 32);
            lblFramesHint.TabIndex = 3;
            lblFramesHint.Text = "Leave this blank to start in the same folder as the video file.";
            //
            // grpUpdate
            //
            grpUpdate.Controls.Add(cboNewVersionCheck);
            grpUpdate.Controls.Add(lblNewVersionCheck);
            grpUpdate.Location = new Point(12, 456);
            grpUpdate.Name = "grpUpdate";
            grpUpdate.Size = new Size(360, 90);
            grpUpdate.TabIndex = 5;
            grpUpdate.TabStop = false;
            grpUpdate.Text = "Updates";
            //
            // cboNewVersionCheck
            //
            cboNewVersionCheck.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNewVersionCheck.FormattingEnabled = true;
            cboNewVersionCheck.Items.AddRange(new object[] { "Yes", "No" });
            cboNewVersionCheck.Location = new Point(10, 46);
            cboNewVersionCheck.Name = "cboNewVersionCheck";
            cboNewVersionCheck.Size = new Size(218, 23);
            cboNewVersionCheck.TabIndex = 1;
            //
            // lblNewVersionCheck
            //
            lblNewVersionCheck.AutoSize = true;
            lblNewVersionCheck.Location = new Point(10, 28);
            lblNewVersionCheck.Name = "lblNewVersionCheck";
            lblNewVersionCheck.TabIndex = 0;
            lblNewVersionCheck.Text = "Check for &new version at startup";
            //
            // btnOK
            //
            btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOK.Location = new Point(216, 442);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(90, 27);
            btnOK.TabIndex = 6;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            //
            // btnCancel
            //
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(297, 442);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 27);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            //
            // SettingsForm
            //
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(384, 481);
            ControlBox = false;
            Controls.Add(grpPlayer);
            Controls.Add(grpFade);
            Controls.Add(grpOpen);
            Controls.Add(grpResume);
            Controls.Add(grpFrames);
            Controls.Add(grpUpdate);
            Controls.Add(btnOK);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Settings";
            Load += SettingsForm_Load;
            grpPlayer.ResumeLayout(false);
            grpPlayer.PerformLayout();
            grpFade.ResumeLayout(false);
            grpFade.PerformLayout();
            grpOpen.ResumeLayout(false);
            grpOpen.PerformLayout();
            grpResume.ResumeLayout(false);
            grpResume.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRewind).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNoticeSeconds).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAudioMinutes).EndInit();
            grpFrames.ResumeLayout(false);
            grpFrames.PerformLayout();
            grpUpdate.ResumeLayout(false);
            grpUpdate.PerformLayout();
            ResumeLayout(false);
        }

        private ToolTip toolTip;
        private GroupBox grpPlayer;
        private CheckBox chkStartFullScreen;
        private CheckBox chkSeekThumbnails;
        private CheckBox chkChapterMarks;
        private CheckBox chkShowSubtitles;
        private CheckBox chkTrackMenus;
        private Label lblCoverSize;
        private ComboBox cboCoverSize;
        private Label lblButtonLook;
        private ComboBox cboButtonLook;
        private Label lblListSide;
        private ComboBox cboListSide;
        private GroupBox grpFade;
        private CheckBox chkFadeEnabled;
        private CheckBox chkFadeClose;
        private CheckBox chkFadeTrack;
        private CheckBox chkFadeChannel;
        private CheckBox chkFadeVideo;
        private Label lblFadeOut;
        private ComboBox cboFadeOut;
        private Label lblFadeIn;
        private ComboBox cboFadeIn;
        private Label lblNoticeSeconds;
        private NumericUpDown nudNoticeSeconds;
        private GroupBox grpOpen;
        private Label lblOpenFolder;
        private TextBox txtOpenFolder;
        private Button btnBrowseOpen;
        private Label lblOpenHint;
        private Label lblPlaylistFolder;
        private TextBox txtPlaylistFolder;
        private Button btnBrowsePlaylists;
        private Label lblPlaylistHint;
        private GroupBox grpResume;
        private Label lblResumeMode;
        private ComboBox cboResumeMode;
        private Label lblRewind;
        private NumericUpDown nudRewind;
        private Label lblSeconds;
        private CheckBox chkResumeAudio;
        private Label lblAudioMode;
        private ComboBox cboAudioMode;
        private Label lblAudioMinutes;
        private NumericUpDown nudAudioMinutes;
        private Label lblMinutes;
        private GroupBox grpFrames;
        private Label lblFramesFolder;
        private TextBox txtFramesFolder;
        private Button btnBrowseFrames;
        private Label lblFramesHint;
        private GroupBox grpUpdate;
        private ComboBox cboNewVersionCheck;
        private Label lblNewVersionCheck;
        private Button btnOK;
        private Button btnCancel;
    }
}
