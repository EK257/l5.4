namespace l5._4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Triangle t1 = new Triangle(3, 4, 5);
            Triangle t2 = new Triangle(1, 2, 4);

            label1.Text = $"{t1.PrintSides()}, {t1.IsValid()}\n{t2.PrintSides()}, {t2.IsValid()}";
        }
    }
}
