using CalculatorApp.Commands;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CalculatorApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _display = "0";
        public string Display
        {
            get { return _display; }
            set
            {
                _display = value;
                OnPropertyChanged();
            }
        }

        private string _currentInput = "";
        private string _operation = "";
        private double _firstNumber;

        public ICommand InputCommand { get; private set; }
        public ICommand ClearCommand { get; private set; }
        public ICommand CalculateCommand { get; private set; }

        public MainViewModel()
        {
            InputCommand = new RelayCommand(OnInput);
            ClearCommand = new RelayCommand(o => Clear());
            CalculateCommand = new RelayCommand(o => Calculate());
        }

        private void OnInput(object parameter)
        {
            string input = parameter.ToString();

            if ("+-*/".Contains(input))
            {
                _firstNumber = double.Parse(Display);
                _operation = input;
                _currentInput = "";
            }
            else
            {
                _currentInput += input;
                Display = _currentInput;
            }
        }

        private void Calculate()
        {
            double second = double.Parse(Display);

            double result = 0;

            switch (_operation)
            {
                case "+": result = _firstNumber + second; break;
                case "-": result = _firstNumber - second; break;
                case "*": result = _firstNumber * second; break;
                case "/": result = second != 0 ? _firstNumber / second : 0; break;
            }

            Display = result.ToString();
            _currentInput = "";
        }

        private void Clear()
        {
            Display = "0";
            _currentInput = "";
            _operation = "";
            _firstNumber = 0;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
