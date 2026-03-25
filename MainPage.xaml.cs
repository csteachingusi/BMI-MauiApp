namespace BMI_MauiApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            // 1. Validate input
            if (!double.TryParse(WeightEntry.Text, out double weight) ||
                !double.TryParse(HeightEntry.Text, out double heightCm))
            {
                ResultLabel.Text = "Please enter valid numbers!";
                ResultLabel.TextColor = Colors.Red;
                return;
            }

            // 2. Convert height to meters
            double heightM = heightCm / 100.0;

            // 3. Calculate BMI
            double bmi = weight / (heightM * heightM);

            // 4. Get category
            string category;
            Color categoryColor;

            if (bmi < 18.5)
            {
                category = "Underweight";
                categoryColor = Colors.Blue;
            }
            else if (bmi < 25)
            {
                category = "Normal";
                categoryColor = Colors.Green;
            }
            else if (bmi < 30)
            {
                category = "Overweight";
                categoryColor = Colors.Orange;
            }
            else
            {
                category = "Obese";
                categoryColor = Colors.Red;
            }

            // 5. Display result
            ResultLabel.Text = $"BMI: {bmi:F2} → {category}";
            ResultLabel.TextColor = categoryColor;
        }
    }

}
