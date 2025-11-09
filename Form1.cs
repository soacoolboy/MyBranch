namespace MyBranch
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_connect_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Connecting to MyBranch...");
            txt_msg.AppendText("Connected to MyBranch successfully!\n");
        }

    }
}
