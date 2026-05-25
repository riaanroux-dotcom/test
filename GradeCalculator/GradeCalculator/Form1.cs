namespace GradeCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculateGrade_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtScore.Text, out int score) || score <= 1 || score >= 100)
            {
                MessageBox.Show("Please enter a correct score");
                return;
            } else if(score >= 50)
            {
                lblResult.Text = $"Pass : {score}";
                lblResult.ForeColor = Color.Green;

            } else
            {
                lblResult.Text = $"Fail : {score}";
                lblResult.ForeColor = Color.Red;
            }

        }
    }
}
