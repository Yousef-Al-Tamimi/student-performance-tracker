using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UniProject
{
    public partial class Report : Form
    {
        string courseName;
        int yOffset = 100;
        public Report(string course)
        {
            InitializeComponent();
            courseName = course;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] lines = File.ReadAllLines("students.txt");
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');

                string name = parts[0].Trim();
                string id = parts[1].Trim();
                string gradeStr = parts[2].Trim();
                string attendance = parts[3].Trim();
                int grade = int.Parse(gradeStr);

                string verdict = grade < 50 ? "Fail" : "Pass";

                string display = $"{courseName} | Name: {name} | Student ID: {id} | Grade Accumulation: {grade}/100 | Attendance: {attendance} | Verdict: {verdict}";

                Label studentLabel = new Label
                {
                    Text = display,
                    AutoSize = true,
                    Location = new Point(100, yOffset)
                };

                this.Controls.Add(studentLabel);
                yOffset += 25;
            }

        }
    }
}
