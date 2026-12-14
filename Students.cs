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
    public partial class Students : Form
    {
        private int counter = 0;
        private List<Label> studentLabels = new List<Label>();
        private List<Button> gearButtons = new List<Button>();
        private List<string> studentInfoList = new List<string>();

        public Students()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (counter >= 15)
            {
                MessageBox.Show("Maximum number of students reached.", "Max Students",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            counter++;
            string studentText = $"Name: Student {counter} | Student ID: 2023100{counter:D2} | Grade: 0/100 | Attendance: 0/48";

            Label stdLabel = new Label();
            stdLabel.Text = studentText;
            stdLabel.Font = new Font("Consolas", 12);
            stdLabel.BorderStyle = BorderStyle.Fixed3D;
            stdLabel.Size = new Size(800, 30);
            stdLabel.Location = new Point(50, 100 + counter * 25);
            this.Controls.Add(stdLabel);
            studentLabels.Add(stdLabel);
            studentInfoList.Add(studentText);

            Button gearButton = new Button();
            gearButton.Size = new Size(30, 30);
            gearButton.Location = new Point(15, 100 + counter * 25);
            gearButton.BackgroundImage = Properties.Resources.properties;
            gearButton.BackgroundImageLayout = ImageLayout.Stretch;
            gearButton.FlatStyle = FlatStyle.Flat;
            gearButton.FlatAppearance.BorderSize = 0;
            gearButton.Tag = counter - 1;
            gearButton.Click += GearButton_Click;
            this.Controls.Add(gearButton);
            gearButtons.Add(gearButton);

            label1.Text = $"Students: {counter}/15";
        }
        private void GearButton_Click(object sender, EventArgs e)
        {
            Button gearButton = sender as Button;
            int index = gearButtons.IndexOf(gearButton);

            if (index >= 0 && index < studentLabels.Count)
            {
                Label targetLabel = studentLabels[index];
                string currentText = targetLabel.Text;

                using (StudentConfig sg = new StudentConfig(currentText))
                {
                    if (sg.ShowDialog() == DialogResult.OK)
                    {
                        targetLabel.Text = sg.StudentFormattedInfo;
                        studentInfoList[index] = sg.StudentFormattedInfo;
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (counter == 0)
            {
                MessageBox.Show("No students to remove.", "Delete Students",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Label lastLabel = studentLabels[studentLabels.Count - 1];
            Button lastGear = gearButtons[gearButtons.Count - 1];
            this.Controls.Remove(lastLabel);
            this.Controls.Remove(lastGear);
            lastLabel.Dispose();
            lastGear.Dispose();
            studentLabels.RemoveAt(studentLabels.Count - 1);
            gearButtons.RemoveAt(gearButtons.Count - 1);
            studentInfoList.RemoveAt(studentInfoList.Count - 1);
            counter--;
            label1.Text = $"Students: {counter}/15";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (studentInfoList.Count == 0)
            {
                MessageBox.Show("No students to save.", "Invalid Student Number",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            FileStream fs = new FileStream("students.txt", FileMode.Create, FileAccess.Write);
            StreamWriter sW = new StreamWriter(fs);

            foreach (string student in studentInfoList) 
            {
                string finalStr = "";
                string[] parts = student.Split('|');
                finalStr += parts[0].Replace("Name: ", "");
                finalStr += $",{parts[1].Replace("Student ID: ", "")}";
                finalStr += $",{parts[2].Replace("Grade: ", "").Replace("/100", "")}";
                finalStr += $",{parts[3].Replace("Attendance: ", "")}";
                sW.WriteLine(finalStr);
            }
            sW.Close();
            fs.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (studentInfoList.Count == 0)
            {
                MessageBox.Show("No students to calculate average for.", "Invalid Student Number",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            int total = 0;
            int count = 0;

            foreach (string student in studentInfoList)
            {
                string[] parts = student.Split('|');
                if (parts.Length >= 3)
                {
                    string gradePart = parts[2].Trim();
                    string gradeString = gradePart.Replace("Grade:", "").Replace("/100", "").Trim();
                    int grade = int.Parse(gradeString);
                    total += grade;
                    count++;
                }
            }
            double average = (double)total / count;
            MessageBox.Show($"Average Grade: {average:F2}/100", "Average Grade", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
