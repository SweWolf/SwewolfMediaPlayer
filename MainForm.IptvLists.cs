// MainForm.IptvLists.cs: the top of the IPTV menu. One item for each channel list (IptvLists.cs: iptv-org and Free-TV to begin with, then the
// user's own), a separator and List Manager, which opens the IPTV List Manager window (IptvListsForm.cs: Open, Check Channels, Reset Channel List..., and adding,
// changing and removing lists). A list opens like an address typed in the box and opened, but the box is left as it is (the list is kept on disk
// and checked for changes, see M3uPlaylist.cs).
//
// What a check finds out is kept by stream address (ChannelHistory.cs), so it counts in every list that has the channel.
//
// History:
//   2026-12-02  First version (before this the menu had the one list of iptv-org, Open Playlist).
//   2026-12-03  Check Channels and Reset Channel List... moved into the IPTV Lists window (they act on one list); the menu has Lists.
//   2026-12-04  The menu item and the window are called List Manager / IPTV List Manager.

namespace SwewolfMediaPlayer
{
    public partial class MainForm
    {
        private readonly List<ToolStripItem> _iptvListItems = new();
        private CheckChannelsForm? _checkChannels;

        // "&" would make the next letter a shortcut key.
        private static string MenuText(string text) => text.Replace("&", "&&");

        private void RefreshIptvListsMenu()
        {
            foreach (ToolStripItem old in _iptvListItems)
            {
                menuIptv.DropDownItems.Remove(old);
                old.Dispose();
            }
            _iptvListItems.Clear();

            List<IptvList> lists = IptvLists.Load();
            int at = 0;
            foreach (IptvList list in lists)
            {
                string url = list.Url;
                var item = new ToolStripMenuItem(MenuText(list.Name)) { ToolTipText = url };
                item.Click += (_, _) => OpenMedia(url);
                menuIptv.DropDownItems.Insert(at++, item);
                _iptvListItems.Add(item);
            }
            if (lists.Count > 0)
            {
                var separator = new ToolStripSeparator();
                menuIptv.DropDownItems.Insert(at, separator);
                _iptvListItems.Add(separator);
            }
            MediaPlayerForm.StyleMenu(menuIptv.DropDown);
        }

        // The Check Channels window is a child of this form, not of the IPTV List Manager window, so it stays when that is closed.
        private void OpenCheckChannels(IptvList list)
        {
            if (_checkChannels == null || _checkChannels.IsDisposed)
            {
                _checkChannels = new CheckChannelsForm(list.Url, list.Name) { Icon = Icon };
                _checkChannels.Show(this);
            }
            else if (string.Equals(_checkChannels.ListUrl, list.Url, StringComparison.OrdinalIgnoreCase))
            {
                _checkChannels.Activate();
            }
            else
            {
                MessageBox.Show(this, "Channels of the list \"" + _checkChannels.ListName + "\" are being checked. Close that window first.",
                    AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                _checkChannels.Activate();
            }
        }

        private void ResetList(IptvList list)
        {
            if (MessageBox.Show(this, "Channels that the owner has removed from the list \"" + list.Name + "\", but that are still kept here, will be forgotten.\n\n"
                + "The list is then loaded again as it is on the web now. Do you want to continue?", AppName,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                ChannelMaster.Reset(list.Url);
                OpenMedia(list.Url);
            }
        }

        private void menuManageLists_Click(object? sender, EventArgs e)
        {
            using var form = new IptvListsForm(OpenCheckChannels);
            bool chosen = form.ShowDialog(this) == DialogResult.OK;
            RefreshIptvListsMenu();   // the lists may have been changed
            if (chosen && form.Chosen is IptvList list)
            {
                if (form.Command == IptvListCommand.Reset)
                {
                    ResetList(list);
                }
                else
                {
                    OpenMedia(list.Url);
                }
            }
        }
    }
}
