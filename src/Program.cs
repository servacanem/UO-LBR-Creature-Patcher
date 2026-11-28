namespace LbrPatcher;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    private readonly TextBox folder = new() { Dock = DockStyle.Fill, ReadOnly = true };
    private readonly CheckBox main = new() { Text = "Classic creature graphics", Checked = true, AutoSize = true };
    private readonly CheckBox mounts = new() { Text = "Pre-final mountable creature graphics (optional)", AutoSize = true };
    private readonly TextBox status = new() { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical };
    private readonly Button apply = new() { Text = "Apply selected options", AutoSize = true };
    private readonly Button restore = new() { Text = "Restore originals", AutoSize = true };

    internal MainForm()
    {
        Text = "UO LBR Creature Graphics Patcher — 0.1.2 preview";
        ClientSize = new Size(740,540); MinimumSize = new Size(760,580);
        StartPosition = FormStartPosition.CenterScreen; Font = new Font("Segoe UI",10);
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1, RowCount = 10 };
        for (int i=0;i<10;i++) panel.RowStyles.Add(new RowStyle(i==8 ? SizeType.Percent : SizeType.AutoSize, i==8 ? 100 : 0));
        Controls.Add(panel);
        panel.Controls.Add(new Label { Text = "UO LBR Creature Graphics Patcher", Font = new Font(Font.FontFamily,15,FontStyle.Bold), AutoSize = true },0,0);
        panel.Controls.Add(new Label { Text = "Close Ultima Online and its launcher. Select your clean Classic Client folder.", AutoSize = true, Margin = new Padding(3,8,3,10) },0,1);
        var selection = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, RowCount = 1 };
        selection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); selection.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var browse = new Button { Text = "Browse…", AutoSize = true }; selection.Controls.Add(folder,0,0); selection.Controls.Add(browse,1,0); panel.Controls.Add(selection,0,2);
        panel.Controls.Add(main,0,3);
        panel.Controls.Add(new Label { Text = "Daemon, Balron, spiders, gargoyles, orcs, Titan and other selected legacy creatures.", AutoSize = true, Margin = new Padding(24,0,3,10) },0,4);
        panel.Controls.Add(mounts,0,5);
        panel.Controls.Add(new Label { Text = "Ki-rin, Unicorn, Ridgebacks and Giant Beetle (world creature bodies).", AutoSize = true, Margin = new Padding(24,0,3,10) },0,6);
        panel.Controls.Add(new Label
        {
            Text = "WARNING: Unauthorized client modifications violate UO Rules of Conduct. Account suspension or termination is possible. Use entirely at your own risk. See Rules 10 and 23.",
            ForeColor = Color.DarkRed, AutoSize = true, MaximumSize = new Size(650, 0),
            Font = new Font(Font.FontFamily, 10, FontStyle.Bold), Margin = new Padding(3, 4, 3, 8)
        },0,7);
        panel.Controls.Add(status,0,8);
        var buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0,8,0,0) };
        buttons.Controls.Add(apply); buttons.Controls.Add(restore); panel.Controls.Add(buttons,0,9);
        status.Text = "Ready. First apply saves exact original files. Use a clean installation baseline.";
        apply.Enabled = restore.Enabled = false;
        browse.Click += (_,_) => { using var dialog = new FolderBrowserDialog { Description = "Select the folder containing Body.def, Bodyconv.def and mobtypes.txt", UseDescriptionForTitle = true }; if (dialog.ShowDialog(this)==DialogResult.OK) { folder.Text=dialog.SelectedPath; Inspect(); } };
        apply.Click += (_,_) => Execute(false);
        restore.Click += (_,_) => Execute(true);
    }
    private void Inspect()
    {
        try
        {
            var state = PatchStore.Inspect(folder.Text);
            main.Checked = state?.Main ?? true; mounts.Checked = state?.Mounts ?? false;
            apply.Enabled = true; restore.Enabled = state is not null;
            status.Text = state is null ? "No backup yet. First apply requires clean, unmodified definition files." : "Backup verified. Current files match the last recorded configuration.";
        }
        catch (Exception ex) { apply.Enabled = restore.Enabled = false; status.Text = ex.Message; }
    }
    private void Execute(bool restoring)
    {
        try
        {
            bool first = PatchStore.Inspect(folder.Text) is null;
            var question = restoring ? "Restore the exact backed-up definition files?" : first ? "Are these your clean original definition files, and is the client/launcher closed? The first backup defines the restore baseline." : "Apply these options? Make sure the client and launcher are closed.";
            if (MessageBox.Show(this,question,Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
            if (!restoring && (main.Checked || mounts.Checked))
            {
                const string warning = "This unofficial tool modifies Ultima Online client definition files. It has no known authorization from Broadsword Online Games. Unauthorized modifications violate Rule 10 of the Ultima Online Rules of Conduct. Rule 23 also prohibits unauthorized UO utilities, including their use and distribution.\r\n\r\nUsing this patcher with the official service may result in warnings, account suspension or termination, including loss of paid access time without refund. Use entirely at your own risk. Restoring the files does not guarantee that disciplinary action will be avoided.\r\n\r\nOfficial Rules of Conduct:\r\nhttps://uo.com/support/rules-of-conduct/\r\n\r\nBy choosing Yes, you acknowledge these risks and choose to proceed. Choose No to cancel without applying the patch.";
                if (MessageBox.Show(this, warning, "Ultima Online Rules of Conduct — Use at your own risk", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            }
            string result = PatchStore.Apply(folder.Text,!restoring && main.Checked,!restoring && mounts.Checked,restoring);
            Inspect(); status.Text = result + "\r\nRestart the Classic Client.";
        }
        catch (Exception ex) { status.Text = ex.Message; MessageBox.Show(this,ex.Message,"Patch not completed",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
    }
}
