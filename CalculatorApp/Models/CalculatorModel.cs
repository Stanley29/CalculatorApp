namespace CalculatorApp.Models
{
    public class CalculatorModel
    {
        public double Calculate(double first, double second, string operation)
        {
            switch (operation)
            {
                case "+": return first + second;
                case "-": return first - second;
                case "*": return first * second;
                case "/": return second != 0 ? first / second : 0;
                default: return 0;
            }
        }
    }
}
