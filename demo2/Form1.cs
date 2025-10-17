using API_Lib;

namespace demo2
{
    public partial class Main_Form : Form
    {
        Form2 form;
        public Main_Form()
        {
            InitializeComponent();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            form = new Form2();
            form.Show();
            this.Hide(); 
        }

        private async void button3_Click(object sender, EventArgs e)
        {
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
