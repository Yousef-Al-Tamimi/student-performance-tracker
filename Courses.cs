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
    public partial class Courses : Form
    {
        List<Button> courseButtons = new List<Button>();

        private void CourseButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Dynamic Button Clicked!");
        }

        public Courses()
        {
            InitializeComponent();
            button3.FlatStyle = FlatStyle.Flat;//this is so we can get rid of the button border (the box)
            button3.FlatAppearance.BorderSize = 0;
            button3.BackgroundImage = Properties.Resources.properties;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (courseButtons.Count < 4)
            {
                label1.Text = $"Courses: {courseButtons.Count + 1}/4";
                Button courseButton = new Button();
                courseButton.Text = $"Course {courseButtons.Count + 1}";
                courseButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                courseButton.Size = new Size(125, 50);
                courseButton.Location = new Point(50 + courseButtons.Count * 150, 175);//this is the formula for the distance between each created button, so they don't get created on top of each other
                courseButton.Click += courseButton_Click;
                this.Controls.Add(courseButton);
                courseButtons.Add(courseButton);
            }
            else
            {
                MessageBox.Show("Maximum number of courses reached!", "Max Courses",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (courseButtons.Count > 0)
            {
                label1.Text = $"Courses: {courseButtons.Count - 1}/4";
                Button lastButton = courseButtons[courseButtons.Count - 1];
                this.Controls.Remove(lastButton);//this is to get rid of the button from the list of controls
                lastButton.Dispose();//this is to send the button to garbage collection
                courseButtons.RemoveAt(courseButtons.Count - 1);//removing the button from the list
            }
            else
            {
                MessageBox.Show("No buttons to remove.", "Delete Buttons",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (courseButtons.Count == 0)
            {
                MessageBox.Show("No courses to configure yet.");
                return;
            }

            using (CourseNameConfig configForm = new CourseNameConfig(courseButtons))
            {
                if (configForm.ShowDialog() == DialogResult.OK)
                {
                    for (int i = 0; i < courseButtons.Count; i++)
                    {
                        courseButtons[i].Text = configForm.CourseNames[i];
                    }
                }
            }
        }
        private void courseButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;//sender is the object that triggered this event aka the button
            CoursePanel cP = new CoursePanel(clickedButton.Text);
            cP.Show();
            this.Hide();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
