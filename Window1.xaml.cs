using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Controls;

namespace AIStudyPlanner
{
    public partial class Window1 : Window
    {
        DispatcherTimer timer;
        int timeLeft = 0;

        List<TaskItem> tasks = new List<TaskItem>();

        public Window1()
        {
            InitializeComponent();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        // TEXT FIX
        private void txtSubject_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtSubject.Text == "Subject")
                txtSubject.Text = "";

            txtSubject.Foreground = Brushes.White;
        }

        // 🔥 AUTO TIME FUNCTION (AI LOGIC)
        private int GetAutoTime(string difficulty)
        {
            if (difficulty == "Easy") return 1;
            if (difficulty == "Medium") return 2;
            return 3; // Hard
        }

        // ADD TASK
        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            string subject = txtSubject.Text.Trim();

            if (subject == "" || subject == "Subject")
            {
                MessageBox.Show("enter valid subject!");
                return;
            }

            string difficulty;

            if (cmbDifficulty.SelectedItem != null)
            {
                difficulty = ((ComboBoxItem)cmbDifficulty.SelectedItem).Content.ToString();
            }
            else
            {
                MessageBox.Show("Select difficulty!");
                return;
            }

            // 🔥 AUTO TIME SET
            int time = GetAutoTime(difficulty);

            tasks.Add(new TaskItem
            {
                Subject = subject,
                Time = time,
                Difficulty = difficulty
            });

            taskList.Items.Add(subject + " - " + time + " hrs (" + difficulty + ")");

            DrawGraph();

            txtSubject.Text = "Subject";
            txtSubject.Foreground = Brushes.Gray;
        }

        // 🔥 PLAN (IMPROVED AI SORTING)
        private void GeneratePlan_Click(object sender, RoutedEventArgs e)
        {
            planList.Items.Clear();

            var sorted = tasks
                .OrderByDescending(t => t.Difficulty == "Hard")
                .ThenByDescending(t => t.Time);

            int start = 9;

            foreach (var t in sorted)
            {
                planList.Items.Add(start + ":00 - " + (start + t.Time) + ":00 " + t.Subject);

                start += t.Time;

                // AUTO BREAK
                planList.Items.Add("Break (15 min)");
            }
        }

        // TIMER
        private void StartTimer_Click(object sender, RoutedEventArgs e)
        {
            int minutes;

            if (!int.TryParse(txtTimer.Text, out minutes))
            {
                MessageBox.Show("Enter valid time");
                return;
            }

            timeLeft = minutes * 60;
            timer.Start();
        }

        private void StopTimer_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;

                int m = timeLeft / 60;
                int s = timeLeft % 60;

                lblTimer.Text = m.ToString("D2") + ":" + s.ToString("D2");
            }
            else
            {
                timer.Stop();
                MessageBox.Show("⏰ Time Up! start next task !");
                System.Media.SystemSounds.Beep.Play();
            }
        }

        // GRAPH
        private void DrawGraph()
        {
            graphCanvas.Children.Clear();

            double x = 10;

            foreach (var t in tasks)
            {
                Rectangle bar = new Rectangle
                {
                    Width = 30,
                    Height = t.Time * 30,
                    Fill = Brushes.Green
                };

                Canvas.SetLeft(bar, x);
                Canvas.SetTop(bar, 200 - bar.Height);

                graphCanvas.Children.Add(bar);

                x += 40;
            }
        }
    }
}