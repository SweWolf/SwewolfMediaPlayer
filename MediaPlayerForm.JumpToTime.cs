// MediaPlayerForm.JumpToTime.cs: double-click the time label to type a time and jump there.
//
// The dialog is built in code (it is tiny). It starts with the current time, selected, so a time can be typed over it. It accepts what
// the trim fields accept (1:23:45, 2:07, 90, 7.5 or 45%; see TryParseTime). A time past the end goes to the end. Off when the file cannot
// be sought in (a stream, SID music, see CanSeek).
//
// History:
//   2026-12-12  First version.

namespace SwewolfMediaPlayer
{
    public partial class MediaPlayerForm
    {
        private void InitJumpToTime()
        {
            lblTime.DoubleClick += (_, _) => JumpToTime();
        }

        private void JumpToTime()
        {
            if (_player == null || !CanSeek || _lengthMs <= 0 || _restoringEnd)
            {
                return;
            }

            string current = FormatTime(Math.Clamp(_labelTimeMs, 0, _lengthMs), 0);
            using var dialog = new Form
            {
                Text = "Jump to time",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                AutoScaleMode = AutoScaleMode.Dpi,
                Font = Font,
                ClientSize = new Size(330, 130),
            };
            var label = new Label { Text = "Time:", AutoSize = true, Location = new Point(12, 18) };
            var box = new TextBox { Text = current, Location = new Point(70, 14), Width = 150 };
            var hint = new Label
            {
                Text = "Use a time such as 1:23:45, 2:07, 90, 7.5 or 45%.",
                Location = new Point(12, 48),
                Size = new Size(306, 36),
            };
            var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(150, 92), Size = new Size(80, 28) };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(238, 92), Size = new Size(80, 28) };
            dialog.Controls.AddRange(new Control[] { label, box, hint, ok, cancel });
            dialog.AcceptButton = ok;
            dialog.CancelButton = cancel;
            TextBoxStyle.Apply(box);
            dialog.Shown += (_, _) => { box.Focus(); box.SelectAll(); };

            double seconds = 0;
            dialog.FormClosing += (_, e) =>
            {
                if (dialog.DialogResult == DialogResult.OK && !TryParseTime(box.Text, out seconds))
                {
                    MessageBox.Show(dialog, "That is not a time. Use a time such as 1:23:45, 2:07, 90, 7.5 or 45%.", AppName,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    box.Focus();
                    box.SelectAll();
                }
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }
            // Past the end goes to the end (a little before it, so the file does not end by itself on the seek).
            long target = (long)Math.Round(seconds * 1000);
            SeekTo(Math.Clamp(target, 0, Math.Max(_lengthMs - 100, 0)));
        }
    }
}
