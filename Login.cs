namespace UniProject
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {//Login
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("The username/password boxes are empty. Try again.",
                    "No Account", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            string userPassCombo = textBox1.Text + ";" + textBox2.Text;
            if (File.Exists("logFile.txt"))
            {
                string[] credentials = File.ReadAllLines("logFile.txt");
                foreach (string cred in credentials)
                {
                    if (cred.Equals(userPassCombo))
                    {
                        PerfTracker form = new PerfTracker(textBox1.Text);
                        form.Show();
                        this.Hide();
                        return;
                    }
                }
                MessageBox.Show("There is no account registered with that username/password. Please register and try again.",
                    "No Account", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                MessageBox.Show("The logFile doesn't exist. Register and try again.",
                    "No Account", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {//Register
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Enter a username and password to register.",
                    "Register", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            FileStream fl = new FileStream("logFile.txt", FileMode.Append, FileAccess.Write);
            StreamWriter s = new StreamWriter(fl);
            s.WriteLine($"{textBox1.Text};{textBox2.Text}");
            s.Close();
            fl.Close();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}