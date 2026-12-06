// MediaPlayerForm.FloatingBar.cs: the control bar in full screen mode.
//
// In full screen the bar (pnlControls) is not docked: it floats over the bottom edge of the video, so the picture keeps its size. It appears when the
// pointer moves into the bottom strip of the video (as high as the bar) and goes away when the pointer has left it for a moment, or has been still for
// CursorHideDelayMs. It stays while a button is held down over it or a slider is dragged (the pointer may leave the bar then), and while the
// right-click menu is open. A normal control can float over LibVLC's video window (tested 2026-11-21 in a throwaway app: no flicker, the
// video is unharmed when the bar goes away again). The pointer moves are watched by the 30 ms timer (CheckCursorIdle), as the video window does not pass them on.
//
// History:
//   2026-11-21  First version.
//   2026-11-21  Back from full screen the bar is docked last in the list again (at the very bottom, under the group boxes).
//   2026-11-22  The title bar with the close button at the top edge is the same idea (MediaPlayerForm.FloatingTitle.cs).

namespace SwewolfMediaPlayer
{
    public partial class MediaPlayerForm
    {
        private const int BarLeaveGraceMs = 600;   // how long the bar stays after the pointer has left it

        private bool _barShown;                    // the floating bar is on the screen (full screen only)
        private long _barActiveTicks;              // the last time the pointer moved or was pressed over the bar

        // Full screen on: the bar leaves the docked layout and waits, hidden. Full screen off: it is docked at the bottom again.
        private void SetFloatingBar(bool fullScreen)
        {
            SetFloatingTitle(fullScreen);   // MediaPlayerForm.FloatingTitle.cs
            if (fullScreen)
            {
                pnlControls.Visible = false;
                pnlControls.Dock = DockStyle.None;
                btnMore.Visible = false;   // its menu (Trim, Playback options) does not apply in full screen
                videoView.SizeChanged += VideoViewResized;
                videoView.LocationChanged += VideoViewResized;
                _barShown = false;
            }
            else
            {
                videoView.SizeChanged -= VideoViewResized;
                videoView.LocationChanged -= VideoViewResized;
                _barShown = false;
                // WinForms docks the control with the highest index first, so the one that goes last in the list sits at the very bottom edge,
                // with the Trim, Playback options and Stream Info group boxes above it. (A remembered index is not enough: group boxes that are
                // created later, like Stream Info, are put in between.)
                // WinForms works out the index of a control again from the order of the real windows, and a control that has not been shown yet
                // has no window (the Trim and Playback options group boxes, until they are shown the first time): it would not be counted, and the bar
                // would end up in front of them. So they get their windows first.
                foreach (Control control in Controls)
                {
                    if (!control.IsHandleCreated)
                    {
                        _ = control.Handle;
                    }
                }
                pnlControls.Dock = DockStyle.Bottom;
                Controls.SetChildIndex(pnlControls, Controls.Count - 1);
                btnMore.Visible = true;
                pnlControls.Visible = true;
            }
        }

        private void VideoViewResized(object? sender, EventArgs e)
        {
            if (_fullScreen)
            {
                PlaceFloatingBar();
                PlaceFloatingTitle();
            }
        }

        // The bar sits on the bottom edge of the video area (not under a channel list at its side).
        private void PlaceFloatingBar()
        {
            pnlControls.SetBounds(videoView.Left, videoView.Bottom - pnlControls.Height, videoView.Width, pnlControls.Height);
        }

        private void SetBarShown(bool shown)
        {
            if (shown == _barShown)
            {
                return;
            }

            _barShown = shown;
            if (shown)
            {
                PlaceFloatingBar();
                pnlControls.BringToFront();
            }
            pnlControls.Visible = shown;
            if (!shown)
            {
                toolTip.Active = false;   // a tooltip of a button that has just gone must not stay on the screen
                toolTip.Active = true;
            }
        }

        // Where the bar is (or would be) on the screen: the bottom strip of the video.
        private Rectangle BarScreenArea()
        {
            Rectangle video = videoView.RectangleToScreen(videoView.ClientRectangle);
            return new Rectangle(video.Left, video.Bottom - pnlControls.Height, video.Width, pnlControls.Height);
        }

        // True when the pointer is over the visible floating bar (so that a click or the hidden pointer there is not treated as one on the video).
        private bool IsOverFloatingBar(Point screenPoint)
        {
            return _fullScreen && ((_barShown && BarScreenArea().Contains(screenPoint)) || IsOverFloatingTitle(screenPoint));
        }

        // Called by the 30 ms timer (CheckCursorIdle) with the pointer state.
        private void UpdateFloatingBar(Point position, bool moved, bool buttonDown, long now)
        {
            if (!_fullScreen)
            {
                return;
            }

            UpdateFloatingTitle(position, moved, buttonDown, now);
            bool over = BarScreenArea().Contains(position);
            // The "Press Play" message (a file that was opened without playing) shows the bar too, so the Play button can be seen.
            bool holding = menuVideo.Visible || _pressPlayVisible || (buttonDown && pnlControls.ContainsFocus && _barShown);
            if (over && (moved || buttonDown))
            {
                _barActiveTicks = now;
                SetBarShown(true);
                return;
            }

            if (!_barShown)
            {
                return;
            }

            if (holding)
            {
                _barActiveTicks = now;
            }
            else if (over ? now - _barActiveTicks >= CursorHideDelayMs : now - _barActiveTicks >= BarLeaveGraceMs)
            {
                SetBarShown(false);
            }
        }
    }
}
