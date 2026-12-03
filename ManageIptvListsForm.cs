// ManageIptvListsForm.cs: IPTV > Manage Lists. The channel lists of the IPTV menu (IptvLists.cs): add one (a name and a web address), change or
// remove the selected one, or bring back the two public lists. Nothing is saved until OK.
//
// History:
//   2026-12-02  First version.

namespace SwewolfMediaPlayer
{
    internal sealed class ManageIptvListsForm : Form
    {
        private readonly List<IptvList> _lists;
        private readonly ListView _view = new();
        private readonly TextBox _txtName = new(), _txtUrl = new();
        private readonly Button _btnAdd = new(), _btnChange = new(), _btnRemove = new(), _btnDefaults = new(), _btnOk = new(), _btnCancel = new();

        public List<IptvList> Lists => _lists;

        public ManageIptvListsForm(List<IptvList> lists)
        {
            _lists = lists.Select(l => new IptvList { Name = l.Name, Url = l.Url }).ToList();
            Text = "Manage Lists";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;
            Icon = Program.LoadIcon();

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6, Padding = new Padding(12), AutoSize = true,
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var info = new Label
            {
                Text = "The channel lists in the IPTV menu. Favorites, hidden channels and the results of Check Channels are shared by all lists.",
                AutoSize = true, MaximumSize = new Size(620, 0), Margin = new Padding(0, 0, 0, 8),
            };
            table.Controls.Add(info, 0, 0);
            table.SetColumnSpan(info, 2);

            _view.View = View.Details;
            _view.FullRowSelect = true;
            _view.MultiSelect = false;
            _view.HideSelection = false;
            _view.Columns.Add("Name", 190);
            _view.Columns.Add("Address", 430);
            _view.Size = new Size(626, 170);
            _view.Margin = new Padding(0, 0, 0, 8);
            _view.SelectedIndexChanged += (_, _) => ShowSelected();
            table.Controls.Add(_view, 0, 1);
            table.SetColumnSpan(_view, 2);

            AddRow(table, 2, "Name:", _txtName);
            AddRow(table, 3, "Address:", _txtUrl);
            TextBoxStyle.Apply(_txtName);
            TextBoxStyle.Apply(_txtUrl);

            _btnAdd.Text = "Add";
            _btnChange.Text = "Change";
            _btnRemove.Text = "Remove";
            _btnDefaults.Text = "Restore Public Lists";
            new ToolTip().SetToolTip(_btnDefaults, "Adds iptv-org and Free-TV again if you have removed them.");
            _btnOk.Text = "OK";
            _btnCancel.Text = "Cancel";
            _btnOk.DialogResult = DialogResult.OK;
            _btnCancel.DialogResult = DialogResult.Cancel;
            foreach (Button b in new[] { _btnAdd, _btnChange, _btnRemove, _btnDefaults, _btnOk, _btnCancel })
            {
                b.AutoSize = true;
                b.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                b.MinimumSize = new Size(80, 28);
                b.Margin = new Padding(0, 0, 8, 0);
            }
            var editButtons = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 4, 0, 8) };
            editButtons.Controls.AddRange(new Control[] { _btnAdd, _btnChange, _btnRemove, _btnDefaults });
            table.Controls.Add(editButtons, 1, 4);
            var okButtons = new FlowLayoutPanel { AutoSize = true, WrapContents = false, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Right };
            okButtons.Controls.AddRange(new Control[] { _btnCancel, _btnOk });
            table.Controls.Add(okButtons, 0, 5);
            table.SetColumnSpan(okButtons, 2);

            Controls.Add(table);
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            AcceptButton = _btnOk;
            CancelButton = _btnCancel;

            _btnAdd.Click += (_, _) => AddList();
            _btnChange.Click += (_, _) => ChangeList();
            _btnRemove.Click += (_, _) => RemoveList();
            _btnDefaults.Click += (_, _) => RestoreDefaults();

            FillView(null);
        }

        private static void AddRow(TableLayoutPanel table, int row, string label, TextBox box)
        {
            table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 8, 0) }, 0, row);
            box.Dock = DockStyle.Fill;
            box.Margin = new Padding(0, 2, 0, 2);
            table.Controls.Add(box, 1, row);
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
            _btnChange.Enabled = _btnRemove.Enabled = Selected != null;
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
            FillView(list);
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
            FillView(old);
        }

        private void RemoveList()
        {
            IptvList? old = Selected;
            if (old != null)
            {
                _lists.Remove(old);
                FillView(null);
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
            FillView(null);
        }
    }
}
