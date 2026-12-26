using Calculator.Services;
using Calculator.Services.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Calculator
{
    public class TrigonometricViewModel : ViewModelBase
    {
        IArithmeticServices arithmeticServices;// = new ArithmeticServices();
        ITrigonometricServices trigonometricServices;

        private string output;
        public string Output
        {
            get => output;
            set => SetProperty(ref output, value);
        }

        private readonly RelayCommand numericKeyPressedCommand;
        public ICommand NumericKeyPressedCommand => numericKeyPressedCommand;

        private readonly RelayCommand allClearKeyPressedCommand;
        public ICommand AllClearKeyPressedCommand => allClearKeyPressedCommand;

        private readonly RelayCommand clearKeyPressedCommand;
        public ICommand ClearKeyPressedCommand => clearKeyPressedCommand;

        private readonly RelayCommand trigonometricFunctionCommand;  
        public ICommand TrigonometricFunctionCommand => trigonometricFunctionCommand;

        private readonly RelayCommand toggleSignCommand;
        public ICommand ToggleSignCommand => toggleSignCommand;

        private readonly RelayCommand addDecimalCommand;
        public ICommand AddDecimalCommand => addDecimalCommand;

        private readonly RelayCommand arithmeticCommand;    
        public ICommand ArithmeticCommand => arithmeticCommand;

        private readonly RelayCommand showResultCommand;
        public ICommand ShowResultCommand => showResultCommand;

        public TrigonometricViewModel()
        {

        }

        public TrigonometricViewModel(IArithmeticServices arithmeticServices,
                               ITrigonometricServices trigonometricServices)
        {
            this.arithmeticServices = arithmeticServices;
            this.trigonometricServices = trigonometricServices;

            base.PropertyChanged += PropChanged;

            numericKeyPressedCommand = new RelayCommand(OnNumericKeyPressed, CanOutputChange);
            allClearKeyPressedCommand = new RelayCommand(OnAllClearKeyPressed, CanOutputChange);
            clearKeyPressedCommand = new RelayCommand(OnClearKeyPressed, CanOutputChange);
            trigonometricFunctionCommand = new RelayCommand(OnTrigonometricFunction, CanOutputChange);
            toggleSignCommand = new RelayCommand(OnToggleSign, CanOutputChange);
            addDecimalCommand = new RelayCommand(OnAddDecimal, CanOutputChange);
            arithmeticCommand = new RelayCommand(OnArithmeticFunction, CanOutputChange);
            showResultCommand = new RelayCommand(ShowResult, CanOutputChange);
        }

        private void ShowResult(object commandParameter)
        {
            switch (State.CurrentFunction)
            {
                case "add":

                    Output = arithmeticServices.Add(State.Accumulator, Convert.ToDouble(Output)).ToString();
                    break;
                case "subtract":

                    Output = arithmeticServices.Subtract(State.Accumulator, Convert.ToDouble(Output)).ToString();
                    break;
                case "multiply":

                    Output = arithmeticServices.Multiply(State.Accumulator, Convert.ToDouble(Output)).ToString();
                    break;
                case "divide":

                    Output = arithmeticServices.Divide(State.Accumulator, Convert.ToDouble(Output)).ToString();
                    break;

                default:
                    break;
            }
        }

        private void OnArithmeticFunction(object commandParameter)
        {
            if (!String.IsNullOrEmpty(Output))
            {
                State.Accumulator = Convert.ToDouble(Output);
                State.ClearOutputOnNextEntry = true;

                switch (commandParameter.ToString())
                {
                    case "add":

                        State.CurrentFunction = "add";
                        break;
                    case "subtract":

                        State.CurrentFunction = "subtract";
                        break;
                    case "multiply":

                        State.CurrentFunction = "multiply";
                        break;
                    case "divide":

                        State.CurrentFunction = "divide";
                        break;

                    default:
                        break;
                }
            }
        }

        private void OnAddDecimal(object commandParameter)
        {
            if (!Output.Contains("."))
            {
                Output += commandParameter.ToString();
            }
        }

        private void OnToggleSign(object commandParameter)
        {
            if (!String.IsNullOrEmpty(Output))
            {
                double numDouble = Convert.ToDouble(Output);

                if (numDouble > 0)
                {
                    Output = "-" + Output;
                }
                if (numDouble < 0)
                {
                    Output = Math.Abs(numDouble).ToString();
                }
            }
        }

        private void PropChanged(object sender, PropertyChangedEventArgs e)
        {
            
        }

        private void OnTrigonometricFunction(object commandParameter)
        {
            if (!String.IsNullOrEmpty(Output))
            {
                double inputAngleDouble = Convert.ToDouble(Output);

                switch (commandParameter.ToString())
                {
                    case "sin":

                        Output = trigonometricServices.ToSin(inputAngleDouble).ToString();
                        break;
                    case "cos":

                        Output = trigonometricServices.ToCos(inputAngleDouble).ToString();
                        break;
                    case "tan":

                        Output = trigonometricServices.ToTan(inputAngleDouble).ToString();
                        break;
                    case "cosec":

                        Output = trigonometricServices.ToCosec(inputAngleDouble).ToString();
                        break;
                    case "sec":

                        Output = trigonometricServices.ToSec(inputAngleDouble).ToString();
                        break;
                    case "cot":

                        Output = trigonometricServices.ToCot(inputAngleDouble).ToString();
                        break;
                    case "sinh":

                        Output = trigonometricServices.ToSinh(inputAngleDouble).ToString();
                        break;
                    case "cosh":

                        Output = trigonometricServices.ToCosh(inputAngleDouble).ToString();
                        break;
                    case "tanh":

                        Output = trigonometricServices.ToTanh(inputAngleDouble).ToString();
                        break;
                    case "cosech":

                        Output = trigonometricServices.ToCosech(inputAngleDouble).ToString();
                        break;
                    case "sech":

                        Output = trigonometricServices.ToSech(inputAngleDouble).ToString();
                        break;
                    case "coth":

                        Output = trigonometricServices.ToCoth(inputAngleDouble).ToString();
                        break;
                    default:
                        break;
                }
            }
        }

        private void OnClearKeyPressed(object commandParameter) 
        {
            if (!String.IsNullOrEmpty(Output))
            {
                Output = Output.Remove(Output.Length - 1);
            }
        }

        private void OnAllClearKeyPressed(object commandParameter)  
        {
            Output = string.Empty;
            State.Accumulator = 0;
            State.CurrentFunction = string.Empty;
        }

        private void OnNumericKeyPressed(object commandParameter)
        {
            if (State.ClearOutputOnNextEntry)
            {
                Output = string.Empty;
                State.ClearOutputOnNextEntry = false;
            }


            Output += commandParameter.ToString();
            //_changeNameCommand.InvokeCanExecuteChanged();
        }

        private bool CanOutputChange(object commandParameter)
        {

            if (commandParameter!= null && Output !="" && commandParameter.Equals("sin"))
            {
                bool isNumeric = IsNumeric(Output);

                return isNumeric;
            }

            return true;
        }

        public bool IsNumeric(string value)
        {
            if (value == "" || value == ".")
                return false;

            decimal decValue = Math.Round(Convert.ToDecimal(value),2);

            decimal number3 = 0;

            bool canConvert = decimal.TryParse(decValue.ToString(), out number3);
            if (canConvert == true)
                return true;
            else
                return false;

        }
    }
}
