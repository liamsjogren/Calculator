namespace Calc
{
    public partial class MainPage : ContentPage
    {
        double firstNumber = 0;
        double secondNumber = 0;
        string currentOperator = "";
        bool newNumber = true;

        public MainPage()
        {
            InitializeComponent();
        }

        private void NumberButtons(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (newNumber)
            {
                EntryResult.Text = button.Text;
                newNumber = false;
            }
            else
            {
                EntryResult.Text += button.Text;
            }
        }

        private void OperatorButtons(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            firstNumber = Convert.ToDouble(EntryResult.Text);
            currentOperator = button.Text;

            EntryCalculations.Text = firstNumber + " " + currentOperator;
            newNumber = true;
        }

        private void EqualsButton(object sender, EventArgs e)
        {
            secondNumber = Convert.ToDouble(EntryResult.Text);
            double result = 0;

            switch (currentOperator)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;

                case "-":
                    result = firstNumber - secondNumber;
                    break;

                case "x":
                    result = firstNumber * secondNumber;
                    break;

                case "/":
                    result = firstNumber / secondNumber;
                    break;
            }

            EntryResult.Text = result.ToString();
            EntryCalculations.Text = "";
            newNumber = true;
        }

        private void CButton(object sender, EventArgs e)
        {
            EntryResult.Text = "";
            EntryCalculations.Text = "";
            firstNumber = 0;
            secondNumber = 0;
        }

        private void CEButton(object sender, EventArgs e)
        {
            EntryResult.Text = "";
        }

        private void DeleteButton(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(EntryResult.Text))
            {
                EntryResult.Text = EntryResult.Text.Substring(0, EntryResult.Text.Length - 1);
            }
        }
        private void DecimalButton(object sender, EventArgs e)
        {
            if (!EntryResult.Text.Contains("."))
            {
                EntryResult.Text += ".";
            }
        }
    }
}