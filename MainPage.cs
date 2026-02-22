using System;
using Microsoft.Maui.Controls;

namespace BMI_Calculator
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            UnitsPicker.SelectedIndex = 0; // default to metric
        }

        void OnCalculateClicked(object? sender, EventArgs e)
        {
            if (!double.TryParse(WeightEntry.Text, out var weight) || weight <= 0 ||
                !double.TryParse(HeightEntry.Text, out var height) || height <= 0)
            {
                DisplayAlert("Invalid input", "Please enter positive numeric values for weight and height.", "OK");
                return;
            }

            var isMetric = UnitsPicker.SelectedIndex == 0;
            double bmi;

            if (isMetric)
            {
                // weight in kg, height in cm -> convert to meters
                var heightMeters = height / 100.0;
                if (heightMeters <= 0) { DisplayAlert("Invalid height", "Height must be > 0.", "OK"); return; }
                bmi = weight / (heightMeters * heightMeters);
            }
            else
            {
                // imperial: lb and inches. BMI formula uses 703 multiplier
                bmi = (weight / (height * height)) * 703.0;
            }

            var bmiRounded = Math.Round(bmi, 1);
            ResultLabel.Text = $"BMI: {bmiRounded}";
            CategoryLabel.Text = GetBmiCategory(bmi);
        }

        static string GetBmiCategory(double bmi)
        {
            if (bmi < 18.5) return "Underweight";
            if (bmi < 25.0) return "Normal weight";
            if (bmi < 30.0) return "Overweight";
            return "Obesity";
        }
    }
}   