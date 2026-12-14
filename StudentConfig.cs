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
    public partial class StudentConfig : Form
    {
        public string StudentFormattedInfo { get; private set; }
        public StudentConfig()
        {
            InitializeComponent();
        }
        public StudentConfig(string currentInfo = "")
        {
            InitializeComponent();

            if (!string.IsNullOrEmpty(currentInfo))
            {
                string[] parts = currentInfo.Split('|');
                if (parts.Length == 4)
                {
                    textBox1.Text = parts[0].Replace("Name:", "");
                    textBox2.Text = parts[1].Replace("Student ID:", "");
                    textBox3.Text = parts[2].Replace("Grade:", "").Replace("/100", "");
                    textBox4.Text = parts[3].Replace("Attendance:", "");
                }
            }
        }
        private void StudentConfig_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string studentId = textBox2.Text;
            string grade = textBox3.Text;
            string attendance = textBox4.Text;

            StudentFormattedInfo = $"Name: {name} | Student ID: {studentId} | Grade: {grade}/100 | Attendance: {attendance}";

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
