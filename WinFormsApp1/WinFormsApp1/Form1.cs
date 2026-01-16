namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int score = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            score++;
            label1.Text = (score).ToString();
        }
    }
}
