// MainForm.IptvLists.cs: the top of the IPTV menu. One item for each channel list (IptvLists.cs: iptv-org and Free-TV to begin with, then the
// user's own), a separator, Check Channels, Reset Channel List... and Manage Lists. A list opens like an address typed in the box and opened, but
// the box is left as it is (the list is kept on disk and checked for changes, see M3uPlaylist.cs).
//
// Check Channels and Reset Channel List... work on one list: with one list they act at once, with more the item has a submenu with the lists.
// What a check finds out is kept by stream address (ChannelHistory.cs), so it counts in every list that has the channel.
//
// History:
//   2026-12-02  First version (before this the menu had the one list of iptv-org, Open Playlist).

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

            FillListChooser(menuCheckChannels, lists, list => OpenCheckChannels(list));
            FillListChooser(menuResetList, lists, list => ResetList(list));
            MediaPlayerForm.StyleMenu(menuIptv.DropDown);
        }

        // One list: the item acts on it when clicked. More lists: the item gets a submenu with one entry for each.
        private void FillListChooser(ToolStripMenuItem menu, List<IptvList> lists, Action<IptvList> act)
        {
            menu.Click -= ChooserClick;
            var old = menu.DropDownItems.Cast<ToolStripItem>().ToList();
            menu.DropDownItems.Clear();
            foreach (ToolStripItem item in old)
            {
                item.Dispose();
            }
            menu.Enabled = lists.Count > 0;
            menu.Tag = null;
            if (lists.Count == 1)
            {
                menu.Tag = (Action)(() => act(lists[0]));
                menu.Click += ChooserClick;
            }
            else
            {
                foreach (IptvList list in lists)
                {
                    IptvList chosen = list;
                    var item = new ToolStripMenuItem(MenuText(chosen.Name)) { ToolTipText = chosen.Url };
                    item.Click += (_, _) => act(chosen);
                    menu.DropDownItems.Add(item);
                }
            }
        }

        private void ChooserClick(object? sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem { Tag: Action action })
            {
                action();
            }
        }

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
            using var form = new ManageIptvListsForm(IptvLists.Load());
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                IptvLists.Save(form.Lists);
                RefreshIptvListsMenu();
            }
        }
    }
}
