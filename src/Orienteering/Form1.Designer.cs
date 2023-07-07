using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Automation;

namespace Orienteering
{
    public partial class Form1
    {
        private TextBox pathBox;
        private Label statusLabel;
        private readonly (Button run, TextBox output)[] methods = new (Button, TextBox)[4];

        private void InitializeComponent()
        {
            SuspendLayout();
            Text = "Orienteering Heuristics";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(860, 510);
            MinimumSize = new Size(580, 510);
            AutoScaleMode = AutoScaleMode.Font;
            Padding = new Padding(20, 14, 20, 20);

            var content = new TableLayoutPanel { ColumnCount = 1, RowCount = 4, Dock = DockStyle.Fill };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            content.Controls.Add(new Label
            {
                Text = "Orienteering Heuristics",
                Font = new Font(Font.FontFamily, 18, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(3, 0, 3, 12)
            }, 0, 0);

            var input = new TableLayoutPanel { ColumnCount = 3, RowCount = 1, Dock = DockStyle.Top, AutoSize = true };
            input.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            input.Controls.Add(new Label { Text = "&Instance file", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 0);
            pathBox = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, AccessibleName = "Instance file path" };
            input.Controls.Add(pathBox, 1, 0);
            var load = new Button { Text = "&Load", AutoSize = true, Padding = new Padding(9, 0, 9, 0) };
            load.Click += LoadInstance;
            input.Controls.Add(load, 2, 0);
            pathBox.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    load.PerformClick();
                    e.SuppressKeyPress = true;
                }
            };
            content.Controls.Add(input, 0, 1);

            statusLabel = new Label
            {
                Text = "Load the included sample or enter a path to another instance.",
                AccessibleRole = AccessibleRole.StatusBar,
                LiveSetting = AutomationLiveSetting.Polite,
                AutoSize = true,
                Margin = new Padding(6, 5, 6, 14)
            };
            content.Controls.Add(statusLabel, 0, 2);

            var comparison = new TableLayoutPanel { ColumnCount = 2, RowCount = 2, Dock = DockStyle.Fill, Margin = Padding.Empty };
            comparison.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            comparison.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            comparison.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            comparison.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            comparison.Controls.Add(CreateMethod(0, "Score per distance"), 0, 0);
            comparison.Controls.Add(CreateMethod(2, "Nearest with quarter-mean threshold"), 1, 0);
            comparison.Controls.Add(CreateMethod(1, "Nearest point"), 0, 1);
            comparison.Controls.Add(CreateMethod(3, "Nearest with mean minus SD threshold"), 1, 1);
            content.Controls.Add(comparison, 0, 3);
            Controls.Add(content);
            ResumeLayout();
        }

        private GroupBox CreateMethod(int index, string title)
        {
            var group = new GroupBox { Text = title, Dock = DockStyle.Fill, Padding = new Padding(8) };
            var layout = new TableLayoutPanel { ColumnCount = 1, RowCount = 2, Dock = DockStyle.Fill };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var run = new Button { Text = "Run", AccessibleName = $"Run {title}", AutoSize = true, Enabled = false };
            run.Click += (_, _) => RunMethod(index);
            var output = new TextBox
            {
                AccessibleName = $"{title} result",
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                BackColor = SystemColors.Window,
                ScrollBars = ScrollBars.Vertical
            };
            methods[index] = (run, output);
            layout.Controls.Add(run, 0, 0);
            layout.Controls.Add(output, 0, 1);
            group.Controls.Add(layout);
            return group;
        }
    }
}
