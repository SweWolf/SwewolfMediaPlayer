// IptvListsForm.cs: IPTV > List Manager. The channel lists of the IPTV menu (IptvLists.cs). Right of the list: what to do with the selected list (Open,
// Check Channels, Reset Channel List...). Under the Name and Address boxes: Add, Change, Remove and Restore Public Lists. Changes are saved at
// once, so there is only a Close button.
//
// Open and Reset Channel List... close the window and leave the choice in Command and Chosen for MainForm to carry out (both load a list into
// the player). Check Channels does not close it: the check window it opens is not a child of this one, so it stays when this one is closed.
//
// History:
//   2026-12-02  First version, as Manage Lists (add, change, remove, restore; OK / Cancel).
//   2026-12-04  Named IPTV List Manager (menu: List Manager). The three buttons right of the list are equally wide; Close is wider.
//   2026-12-03  Renamed Lists: Open, Check Channels and Reset Channel List... moved here from the IPTV menu; changes are saved at once.

namespace SwewolfMediaPlayer
{
    internal enum IptvListCommand { None, Open, Reset }

    internal sealed class IptvListsForm : Form
    {
        private readonly List<IptvList> _lists;
        private readonly Action<IptvList> _check;
        private readonly ListView _view = new();
        private readonly TextBox _txtName = new(), _txtUrl = new();
        private readonly Button _btnOpen = new(), _btnCheck = new(), _btnReset = new();
        private readonly Button _btnAdd = new(), _btnChange = new(), _btnRemove = new(), _btnDefaults = new(), _btnClose = new();

        public IptvListCommand Command { get; private set; }
        public IptvList? Chosen { get; private set; }

        // check: opens the Check Channels window for a list (MainForm owns that window).
        public IptvListsForm(Action<IptvList> check)
        {
            _check = check;
            _lists = IptvLists.Load();
            Text = "IPTV List Manager";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;
            Icon = Program.LoadIcon();

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 6, Padding = new Padding(12), AutoSize = true,
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var info = new Label
            {
                Text = "The channel lists in the IPTV menu. Favorites, hidden channels and the results of Check Channels are shared by all lists.",
                AutoSize = true, MaximumSize = new Size(760, 0), Margin = new Padding(0, 0, 0, 8),
            };
            table.Controls.Add(info, 0, 0);
            table.SetColumnSpan(info, 3);

            _view.View = View.Details;
            _view.FullRowSelect = true;
            _view.MultiSelect = false;
            _view.HideSelection = false;
            _view.Columns.Add("Name", 190);
            _view.Columns.Add("Address", 430);
            _view.Size = new Size(626, 170);
            _view.Margin = new Padding(0, 0, 8, 8);
            _view.SelectedIndexChanged += (_, _) => ShowSelected();
            _view.DoubleClick += (_, _) => DoCommand(IptvListCommand.Open);
            table.Controls.Add(_view, 0, 1);
            table.SetColumnSpan(_view, 2);

            _btnOpen.Text = "Open";
            _btnCheck.Text = "Check Channels";
            _btnReset.Text = "Reset Channel List...";
            var tips = new ToolTip();
            tips.SetToolTip(_btnOpen, "Open the selected list in the player.");
            tips.SetToolTip(_btnCheck, "Find out which channels of the selected list answer, in the background. The result is shown when you point at a channel.");
            tips.SetToolTip(_btnReset, "Forget the channels that were removed from the selected list and load the list again, as it is on the web now.");
            var actions = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, Margin = new Padding(0, 0, 0, 8) };
            actions.Controls.AddRange(new Control[] { _btnOpen, _btnCheck, _btnReset });
            table.Controls.Add(actions, 2, 1);

            AddRow(table, 2, "Name:", _txtName);
            AddRow(table, 3, "Address:", _txtUrl);
            TextBoxStyle.Apply(_txtName);
            TextBoxStyle.Apply(_txtUrl);

            _btnAdd.Text = "Add";
            _btnChange.Text = "Change";
            _btnRemove.Text = "Remove";
            _btnDefaults.Text = "Restore Public Lists";
            tips.SetToolTip(_btnDefaults, "Adds iptv-org and Free-TV again if you have removed them.");
            _btnClose.Text = "Close";
            _btnClose.DialogResult = DialogResult.Cancel;
            foreach (Button b in new[] { _btnOpen, _btnCheck, _btnReset, _btnAdd, _btnChange, _btnRemove, _btnDefaults, _btnClose })
            {
                b.AutoSize = true;
                b.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                b.MinimumSize = new Size(80, 28);
                b.Margin = new Padding(0, 0, 8, 6);
            }
            _btnClose.MinimumSize = new Size(100, 28);   // wider than the others (they are 80)
            // The three buttons right of the list are all as wide as the widest of them.
            int actionWidth = new[] { _btnOpen, _btnCheck, _btnReset }.Max(b => b.GetPreferredSize(Size.Empty).Width);
            foreach (Button b in new[] { _btnOpen, _btnCheck, _btnReset })
            {
                b.AutoSize = false;
                b.Size = new Size(actionWidth, 28);
            }
            var editButtons = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 4, 0, 8) };
            editButtons.Controls.AddRange(new Control[] { _btnAdd, _btnChange, _btnRemove, _btnDefaults });
            table.Controls.Add(editButtons, 1, 4);
            var closeButtons = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Dock = DockStyle.Right };
            closeButtons.Controls.Add(_btnClose);
            table.Controls.Add(closeButtons, 0, 5);
            table.SetColumnSpan(closeButtons, 3);

            Controls.Add(table);
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            CancelButton = _btnClose;

            _btnOpen.Click += (_, _) => DoCommand(IptvListCommand.Open);
            _btnReset.Click += (_, _) => DoCommand(IptvListCommand.Reset);
            _btnCheck.Click += (_, _) =>
            {
                if (Selected is IptvList list)
                {
                    _check(list);
                }
            };
            _btnAdd.Click += (_, _) => AddList();
            _btnChange.Click += (_, _) => ChangeList();
            _btnRemove.Click += (_, _) => RemoveList();
            _btnDefaults.Click += (_, _) => RestoreDefaults();

            FillView(_lists.FirstOrDefault());
        }

        private static void AddRow(TableLayoutPanel table, int row, string label, TextBox box)
        {
            table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 8, 0) }, 0, row);
            box.Dock = DockStyle.Fill;
            box.Margin = new Padding(0, 2, 8, 2);
            table.Controls.Add(box, 1, row);
        }

        private void DoCommand(IptvListCommand command)
        {
            if (Selected is IptvList list)
            {
                Command = command;
                Chosen = list;
                DialogResult = DialogResult.OK;
            }
        }

        private void FillView(IptvList? select)
        {
            _view.BeginUpdate();
            _view.Items.Clear();
            foreach (IptvList list in _lists)
            {
                var item = new ListViewItem(list.Name) { Tag = list };
                item.SubItems.Add(list.Url);
                item.Selected = ReferenceEquals(list, select);
                _view.Items.Add(item);
            }
            _view.EndUpdate();
            if (_view.SelectedItems.Count == 0)
            {
                _txtName.Clear();
                _txtUrl.Clear();
            }
            UpdateButtons();
        }

        private IptvList? Selected => _view.SelectedItems.Count == 1 ? (IptvList?)_view.SelectedItems[0].Tag : null;

        private void ShowSelected()
        {
            IptvList? list = Selected;
            if (list != null)
            {
                _txtName.Text = list.Name;
                _txtUrl.Text = list.Url;
            }
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            _btnOpen.Enabled = _btnCheck.Enabled = _btnReset.Enabled = _btnChange.Enabled = _btnRemove.Enabled = Selected != null;
        }

        // The name and address as typed, or null (with a message) when they cannot be used.
        private IptvList? ReadFields()
        {
            string name = _txtName.Text.Trim();
            string url = _txtUrl.Text.Trim().Trim('"');
            if (name.Length == 0)
            {
                MessageBox.Show(this, "Type a name for the list.", MainForm.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                _txtName.Focus();
                return null;
            }
            if (!IptvLists.IsWebAddress(url))
            {
                MessageBox.Show(this, "The address must be a web address that starts with http:// or https://.\n\n" +
                    "A playlist file on your computer does not belong here: put it in the folder for saved IPTV playlists (Tools > Settings).",
                    MainForm.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                _txtUrl.Focus();
                return null;
            }
            return new IptvList { Name = name, Url = url };
        }

        private void AddList()
        {
            IptvList? list = ReadFields();
            if (list == null)
            {
                return;
            }
            if (_lists.Any(l => string.Equals(l.Url, list.Url, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(this, "That address is already in the list.", MainForm.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _lists.Add(list);
            Changed(list);
        }

        private void ChangeList()
        {
            IptvList? old = Selected;
            IptvList? list = old == null ? null : ReadFields();
            if (old == null || list == null)
            {
                return;
            }
            old.Name = list.Name;
            old.Url = list.Url;
            Changed(old);
        }

        private void RemoveList()
        {
            IptvList? old = Selected;
            if (old != null)
            {
                _lists.Remove(old);
                Changed(null);
            }
        }

        private void RestoreDefaults()
        {
            foreach (IptvList list in IptvLists.Defaults())
            {
                if (!_lists.Any(l => string.Equals(l.Url, list.Url, StringComparison.OrdinalIgnoreCase)))
                {
                    _lists.Add(list);
                }
            }
            Changed(null);
        }

        // Saved at once. The IPTV menu is refreshed by MainForm when this window is closed.
        private void Changed(IptvList? select)
        {
            IptvLists.Save(_lists);
            FillView(select);
        }
    }
}
