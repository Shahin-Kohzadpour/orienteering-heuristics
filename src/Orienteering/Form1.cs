using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Orienteering
{
    public partial class Form1 : Form
    {
        private static readonly string SamplePath = Path.Combine("examples", "sample-route.txt");
        private ProblemInstance instance;

        public Form1()
        {
            InitializeComponent();
            pathBox.Text = SamplePath;
        }

        private void LoadInstance(object sender, EventArgs e)
        {
            instance = null;
            foreach (var (run, output) in methods)
            {
                run.Enabled = false;
                output.Clear();
            }

            try
            {
                string path = pathBox.Text.Trim().Trim('"');
                if (path == SamplePath && !File.Exists(path))
                    path = Path.Combine(AppContext.BaseDirectory, SamplePath);

                instance = ProblemInstance.Read(path);
                statusLabel.Text = $"Loaded {instance.PointCount} points. Budget: {instance.Budget:G29}.";
                foreach (var (run, _) in methods)
                    run.Enabled = true;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or FormatException)
            {
                statusLabel.Text = error is FormatException
                    ? error.Message
                    : "Could not open the instance. Check the file path and try again.";
            }
        }

        private void RunMethod(int method)
        {
            var timer = Stopwatch.StartNew();
            var (path, score) = instance.Solve(method);
            timer.Stop();

            var output = methods[method].output;
            output.Text = $"Score: {score:G29}\r\n" +
                $"Distance: {path[^1].currentTime:F4}   Runtime: {timer.Elapsed.TotalMilliseconds:F3} ms\r\n\r\n" +
                $"Route: {string.Join(" → ", path.Select(step => step.point.index))}";
        }
    }
}
