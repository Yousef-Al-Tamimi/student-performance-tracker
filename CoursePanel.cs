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
    public partial class CoursePanel : Form
    {
        private string course;
        public CoursePanel(string courseName)
        {
            InitializeComponent();
            label1.Text = $"Course: {courseName}";
            course = courseName;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Students st = new Students();
            this.Hide();
            //FormClosed is an event when the st closes, I used it as a trigger. The second the form closes this triggers and shows the previous form. s here being the sender "CoursePanel.cs", and args being the event trigger.
            st.FormClosed += (s, args) => this.Show();
            st.Show();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Report rep = new Report(course);
            this.Hide();
            rep.FormClosed += (s, args) => this.Show();
            rep.Show();
        }
    }
}
