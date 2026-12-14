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
    public partial class CourseNameConfig : Form
    {
        public List<string> CourseNames { get; private set; } = new List<string>();

        private List<TextBox> courseTextBoxes = new List<TextBox>();

        public CourseNameConfig(List<Button> courseButtons)
        {
            InitializeComponent();

            int y = 20;
            foreach (var courseButton in courseButtons)
            {
                Label label = new Label
                {
                    Text = courseButton.Text + ":",
                    Location = new Point(10, y),
                    AutoSize = true
                };
                TextBox tB = new TextBox
                {
                    Text = courseButton.Text,
                    Location = new Point(80, y - 3),
                    Width = 150
                };

                this.Controls.Add(label);
                this.Controls.Add(tB);

                courseTextBoxes.Add(tB);
                y += 30;
            }



            Button saveButton = new Button
            {
                Text = "Save",
                Location = new Point(80, y),
                Width = 100
            };
            saveButton.Click += SaveButton_Click;
            this.Controls.Add(saveButton);

            this.Size = new Size(260, y + 80);
        }

        private void CourseNameConfig_Load(object sender, EventArgs e)
        {


        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            CourseNames = new List<string>();  

            foreach (TextBox tb in courseTextBoxes)
            {
                CourseNames.Add(tb.Text);  
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
