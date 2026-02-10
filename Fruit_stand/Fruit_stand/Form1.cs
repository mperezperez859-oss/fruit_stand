namespace Fruit_stand
{
    public partial class Form1 : Form
    {
        //constants for the prices
        const decimal banana_price = 0.65m;
        const decimal apple_price = 1.35m;
        const decimal orange_price = 1.60m;
        const decimal pear_price = 1.20m;

        private decimal total = 0m;




        public Form1()
        {
            InitializeComponent();
        }

        private void banana_pictureBox_Click(object sender, EventArgs e)
        {
            //adding the value of the banana to the total
            total = total + banana_price;

            // displaying the new added value 
            totallabel2.Text = total.ToString("c");
        }

        private void apple_pictureBox_Click(object sender, EventArgs e)
        {
            // adding the price value to total
            total = total + apple_price;

            // displaying new total
            totallabel2.Text = total.ToString("c");
        }

        private void orange_pictureBox_Click(object sender, EventArgs e)
        {
            // adding the price value to total
            total = total + orange_price;

            // display new total
            totallabel2.Text = total.ToString("c");
        }

        private void pear_pictureBox_Click(object sender, EventArgs e)
        {
            // add the price value to total 
            total = total + pear_price;

            // display new total
            totallabel2.Text = total.ToString("c");
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            // clear the total label box
            totallabel2.Text = "$0.00";
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // close the program
            this.Close();
        }
    }
}
