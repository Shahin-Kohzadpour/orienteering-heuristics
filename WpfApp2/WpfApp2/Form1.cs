using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows;

using System.Windows.Input;

using System.IO;
using System.Runtime;
using System.Threading;

namespace WpfApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<Node> nodes = new List<Node>();
        public static decimal tmax;
        public double Time;
        private void button0_Click(object sender, EventArgs e)
        {

            nodes.Clear();

            double x, y, z;
            string file;
            Node node;
            file = textBox1.Text.ToString();
            string[] lines = File.ReadAllLines(Directory.GetCurrentDirectory() + "\\" + file);
            int n = 1;
            int index = 1;
            foreach (string line in lines)
            {
                string[] subs = line.Split('\t');
            if (n == 1)
            {
                Time = Convert.ToDouble(subs[0]);
                tmax = Convert.ToDecimal(Time);
                n++;
                continue;

            }
            node = new Node();
            node.index = index++;

            try
            {
                node.x = Convert.ToDecimal(subs[0]);
            }
            catch
            {
                string[] subs2 = subs[0].Split('.');
                decimal a, b;
                a = Convert.ToDecimal(subs2[0]);

                try
                {
                    double bl;
                    bl = subs2[1].Length;
                    bl = bl * -1;
                    bl = Math.Pow(10, bl);

                    b = Convert.ToDecimal(subs2[1]);
                    b = b * Convert.ToDecimal(bl);


                }
                catch
                {
                    b = 0;
                }
                node.x = a + b;
            }


            try
            {
                node.y = Convert.ToDecimal(subs[1]);
            }
            catch
            {
                string[] subs2 = subs[1].Split('.');
                decimal a, b;
                a = Convert.ToDecimal(subs2[0]);

                try
                {
                    double bl;
                    bl = subs2[1].Length;
                    bl = bl * -1;
                    bl = Math.Pow(10, bl);

                    b = Convert.ToDecimal(subs2[1]);
                    b = b * Convert.ToDecimal(bl);


                }
                catch
                {
                    b = 0;
                }
                node.y = a + b;
            }
            try
            {
                node.score = Convert.ToDecimal(subs[2]);
            }
            catch
            {
                string[] subs2 = subs[2].Split('.');
                decimal a, b;
                a = Convert.ToDecimal(subs2[0]);

                try
                {
                    double bl;
                    bl = subs2[1].Length;
                    bl = bl * -1;
                    bl = Math.Pow(10, bl);

                    b = Convert.ToDecimal(subs2[1]);
                    b = b * Convert.ToDecimal(bl);


                }
                catch
                {
                    b = 0;
                }
                node.score = a + b;
            }


            nodes.Add(node);

        }

            label18.Text = "Done";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime dateTime1 = DateTime.Now;
            var problem = new OrienteeringProblem(nodes, tmax);
            var (solution, totalScore) = problem.Solve();

            DateTime dateTime2 = DateTime.Now;
            richTextBox1.AppendText(" Path:");
            foreach (var (solutionPoint, currentTime) in solution)
            {
                richTextBox1.AppendText($"{solutionPoint.index},");
            }
            richTextBox1.AppendText("\n");
            // Print the current time at the end
            richTextBox1.AppendText($" The covered distance at the end: {solution.Last().currentTime.ToString("F4")}");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText($" Total score of the path: {totalScore}");
            TimeSpan timeSpan = dateTime2 - dateTime1;
            label8.Text = timeSpan.TotalSeconds.ToString() + " second";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DateTime dateTime1 = DateTime.Now;
            var problem = new OrienteeringProblem2(nodes, tmax);
            var (solution, totalScore) = problem.Solve();

            DateTime dateTime2 = DateTime.Now;
            richTextBox2.AppendText(" Path:");
            foreach (var (solutionPoint, currentTime) in solution)
            {
                richTextBox2.AppendText($"{solutionPoint.index},");
            }
            richTextBox2.AppendText("\n");
            // Print the current time at the end
            richTextBox2.AppendText($" The covered distance at the end: {solution.Last().currentTime.ToString("F4")}");
            richTextBox2.AppendText("\n");
            richTextBox2.AppendText($" Total score of the path: {totalScore}");
            TimeSpan timeSpan = dateTime2 - dateTime1;
            label10.Text = timeSpan.TotalSeconds.ToString() + " second";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DateTime dateTime1 = DateTime.Now;
            var problem = new OrienteeringProblem3(nodes, tmax);
            var (solution, totalScore) = problem.Solve();

            DateTime dateTime2 = DateTime.Now;
            richTextBox3.AppendText(" Path:");
            foreach (var (solutionPoint, currentTime) in solution)
            {
                richTextBox3.AppendText($"{solutionPoint.index},");
            }
            richTextBox3.AppendText("\n");
            // Print the current time at the end
            richTextBox3.AppendText($" The covered distance at the end: {solution.Last().currentTime.ToString("F4")}");
            richTextBox3.AppendText("\n");
            richTextBox3.AppendText($" Total score of the path: {totalScore}");
            TimeSpan timeSpan = dateTime2 - dateTime1;
            label12.Text = timeSpan.TotalSeconds.ToString() + " second";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DateTime dateTime1 = DateTime.Now;
            var problem = new OrienteeringProblem4(nodes, tmax);
            var (solution, totalScore) = problem.Solve();

            DateTime dateTime2 = DateTime.Now;
            richTextBox4.AppendText(" Path:");
            foreach (var (solutionPoint, currentTime) in solution)
            {
                richTextBox4.AppendText($"{solutionPoint.index},");
            }
            richTextBox4.AppendText("\n");
            // Print the current time at the end
            richTextBox4.AppendText($" The covered distance at the end: {solution.Last().currentTime.ToString("F4")}");
            richTextBox4.AppendText("\n");
            richTextBox4.AppendText($" Total score of the path: {totalScore}");
            TimeSpan timeSpan = dateTime2 - dateTime1;
            label14.Text = timeSpan.TotalSeconds.ToString() + " second";
        }
    }
}
