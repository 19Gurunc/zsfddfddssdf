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
            foreach (String check in checkedListBox1.CheckedItems)
            {
                if (check == "add")
                {
                    score++;
                }
                else if (check == "subtract")
                {
                    score--;
                }
            }
            score++;
            label1.Text = (score).ToString();
        }
    }
}
