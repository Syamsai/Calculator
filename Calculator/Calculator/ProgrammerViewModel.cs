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
    public class ProgrammerViewModel : ViewModelBase
    {
        IArithmeticServices arithmeticServices;
        IProgrammerServices programmerServices;

        #region Properties

        private string output;
        public string Output
        {
            get => output;
            set => SetProperty(ref output, value);
        }

        private string binaryOutput;        
        public string BinaryOutput  
        {
            get => binaryOutput;
            set => SetProperty(ref binaryOutput, value);
        }

        private string periodForegroundColor;
        public string PeriodForegroundColor 
        {
            get => periodForegroundColor;
            set => SetProperty(ref periodForegroundColor, value);
        }

        private string aKeyForegroundColor;
        public string AkeyForegroundColor       
        {
            get => aKeyForegroundColor;
            set => SetProperty(ref aKeyForegroundColor, value);
        }

        private string bKeyForegroundColor;
        public string BkeyForegroundColor       
        {
            get => bKeyForegroundColor;
            set => SetProperty(ref bKeyForegroundColor, value);
        }

        private string cKeyForegroundColor;
        public string CkeyForegroundColor   
        {
            get => cKeyForegroundColor;
            set => SetProperty(ref cKeyForegroundColor, value);
        }

        private string dKeyForegroundColor;
        public string DkeyForegroundColor   
        {
            get => dKeyForegroundColor;
            set => SetProperty(ref dKeyForegroundColor, value);
        }

        private string eKeyForegroundColor;
        public string EkeyForegroundColor
        {
            get => eKeyForegroundColor;
            set => SetProperty(ref eKeyForegroundColor, value);
        }

        private string fKeyForegroundColor;
        public string FkeyForegroundColor   
        {
            get => fKeyForegroundColor;
            set => SetProperty(ref fKeyForegroundColor, value);
        }

        private string nineKeyForegroundColor;
        public string NinekeyForegroundColor
        {
            get => nineKeyForegroundColor;
            set => SetProperty(ref nineKeyForegroundColor, value);
        }

        private string eightKeyForegroundColor;
        public string EightkeyForegroundColor
        {
            get => eightKeyForegroundColor;
            set => SetProperty(ref eightKeyForegroundColor, value);
        }

        private string sevenKeyForegroundColor;
        public string SevenkeyForegroundColor
        {
            get => sevenKeyForegroundColor;
            set => SetProperty(ref sevenKeyForegroundColor, value);
        }

        private string sixKeyForegroundColor;
        public string SixkeyForegroundColor
        {
            get => sixKeyForegroundColor;
            set => SetProperty(ref sixKeyForegroundColor, value);
        }

        private string fiveKeyForegroundColor;
        public string FivekeyForegroundColor
        {
            get => fiveKeyForegroundColor;
            set => SetProperty(ref fiveKeyForegroundColor, value);
        }

        private string fourKeyForegroundColor;
        public string FourkeyForegroundColor
        {
            get => fourKeyForegroundColor;
            set => SetProperty(ref fourKeyForegroundColor, value);
        }

        private string threeKeyForegroundColor;
        public string ThreekeyForegroundColor
        {
            get => threeKeyForegroundColor;
            set => SetProperty(ref threeKeyForegroundColor, value);
        }

        private string twoKeyForegroundColor;
        public string TwokeyForegroundColor
        {
            get => twoKeyForegroundColor;
            set => SetProperty(ref twoKeyForegroundColor, value);
        }

        private bool nineKeyEnabled;
        public bool NineKeyEnabled
        {
            get => nineKeyEnabled;
            set => SetProperty(ref nineKeyEnabled, value);
        }

        private bool eightKeyEnabled;
        public bool EightKeyEnabled
        {
            get => eightKeyEnabled;
            set => SetProperty(ref eightKeyEnabled, value);
        }

        private bool sevenKeyEnabled;
        public bool SevenKeyEnabled
        {
            get => sevenKeyEnabled;
            set => SetProperty(ref sevenKeyEnabled, value);
        }

        private bool sixKeyEnabled;
        public bool SixKeyEnabled
        {
            get => sixKeyEnabled;
            set => SetProperty(ref sixKeyEnabled, value);
        }

        private bool fiveKeyEnabled;
        public bool FiveKeyEnabled
        {
            get => fiveKeyEnabled;
            set => SetProperty(ref fiveKeyEnabled, value);
        }

        private bool fourKeyEnabled;
        public bool FourKeyEnabled
        {
            get => fourKeyEnabled;
            set => SetProperty(ref fourKeyEnabled, value);
        }

        private bool threeKeyEnabled;
        public bool ThreeKeyEnabled
        {
            get => threeKeyEnabled;
            set => SetProperty(ref threeKeyEnabled, value);
        }

        private bool twoKeyEnabled;
        public bool TwoKeyEnabled
        {
            get => twoKeyEnabled;
            set => SetProperty(ref twoKeyEnabled, value);
        }

        private bool aKeyEnabled;
        public bool AKeyEnabled
        {
            get => aKeyEnabled;
            set => SetProperty(ref aKeyEnabled, value);
        }

        private bool bKeyEnabled;       
        public bool BKeyEnabled     
        {
            get => bKeyEnabled;
            set => SetProperty(ref bKeyEnabled, value);
        }

        private bool cKeyEnabled;
        public bool CKeyEnabled
        {
            get => cKeyEnabled;
            set => SetProperty(ref cKeyEnabled, value);
        }

        private bool dKeyEnabled;
        public bool DKeyEnabled
        {
            get => dKeyEnabled;
            set => SetProperty(ref dKeyEnabled, value);
        }

        private bool eKeyEnabled;
        public bool EKeyEnabled
        {
            get => eKeyEnabled;
            set => SetProperty(ref eKeyEnabled, value);
        }

        private bool fKeyEnabled;
        public bool FKeyEnabled
        {
            get => fKeyEnabled;
            set => SetProperty(ref fKeyEnabled, value);
        }

        #endregion Properties

        private void EnableHexaKepad()
        {
            AKeyEnabled = true;
            BKeyEnabled = true;
            CKeyEnabled = true;
            DKeyEnabled = true;
            EKeyEnabled = true;
            FKeyEnabled = true;
            NineKeyEnabled = true;
            EightKeyEnabled = true;
            SevenKeyEnabled = true;
            SixKeyEnabled = true;
            FiveKeyEnabled = true;
            FourKeyEnabled = true;
            ThreeKeyEnabled = true;
            TwoKeyEnabled = true;

            AkeyForegroundColor = "WhiteSmoke";
            BkeyForegroundColor = "WhiteSmoke";
            CkeyForegroundColor = "WhiteSmoke";
            DkeyForegroundColor = "WhiteSmoke";
            EkeyForegroundColor = "WhiteSmoke";
            FkeyForegroundColor = "WhiteSmoke";
            NinekeyForegroundColor = "WhiteSmoke";
            EightkeyForegroundColor = "WhiteSmoke";
            SevenkeyForegroundColor = "WhiteSmoke";
            SixkeyForegroundColor = "WhiteSmoke";
            FivekeyForegroundColor = "WhiteSmoke";
            FourkeyForegroundColor = "WhiteSmoke";
            ThreekeyForegroundColor = "WhiteSmoke";
            TwokeyForegroundColor = "WhiteSmoke";
        }

        private void DisableHexaKeypad() 
        {
            AKeyEnabled = false;
            BKeyEnabled = false;
            CKeyEnabled = false;
            DKeyEnabled = false;
            EKeyEnabled = false;
            FKeyEnabled = false;
            NineKeyEnabled = false;
            EightKeyEnabled = false;
            SevenKeyEnabled = false;
            SixKeyEnabled = false;
            FiveKeyEnabled = false;
            FourKeyEnabled = false;
            ThreeKeyEnabled = false;
            TwoKeyEnabled = false;

            AkeyForegroundColor = "Transparent";
            BkeyForegroundColor = "Transparent";
            CkeyForegroundColor = "Transparent";
            DkeyForegroundColor = "Transparent";
            EkeyForegroundColor = "Transparent";
            FkeyForegroundColor = "Transparent";
            NinekeyForegroundColor = "Transparent";
            EightkeyForegroundColor = "Transparent";
            SevenkeyForegroundColor = "Transparent";
            SixkeyForegroundColor = "Transparent";
            FivekeyForegroundColor = "Transparent";
            FourkeyForegroundColor = "Transparent";
            ThreekeyForegroundColor = "Transparent";
            TwokeyForegroundColor = "Transparent";
        }

        private void EnableDecimalKeypad()
        {
            AKeyEnabled = false;
            BKeyEnabled = false;
            CKeyEnabled = false;
            DKeyEnabled = false;
            EKeyEnabled = false;
            FKeyEnabled = false;

            AkeyForegroundColor = "DarkGray";
            BkeyForegroundColor = "DarkGray";
            CkeyForegroundColor = "DarkGray";
            DkeyForegroundColor = "DarkGray";
            EkeyForegroundColor = "DarkGray";
            FkeyForegroundColor = "DarkGray";
        }

        private void DisableDecimalKeypad() 
        {
            AKeyEnabled = true;
            BKeyEnabled = true;
            CKeyEnabled = true;
            DKeyEnabled = true;
            EKeyEnabled = true;
            FKeyEnabled = true;

            AkeyForegroundColor = "DarkGray";
            BkeyForegroundColor = "DarkGray";
            CkeyForegroundColor = "DarkGray";
            DkeyForegroundColor = "DarkGray";
            EkeyForegroundColor = "DarkGray";
            FkeyForegroundColor = "DarkGray";
        }

        private void EnableOctalKeypad()
        {
            AKeyEnabled = false;
            BKeyEnabled = false;
            CKeyEnabled = false;
            DKeyEnabled = false;
            EKeyEnabled = false;
            FKeyEnabled = false;
            NineKeyEnabled = false;
            EightKeyEnabled = false;

            AkeyForegroundColor = "DarkGray";
            BkeyForegroundColor = "DarkGray";
            CkeyForegroundColor = "DarkGray";
            DkeyForegroundColor = "DarkGray";
            EkeyForegroundColor = "DarkGray";
            FkeyForegroundColor = "DarkGray";
            NinekeyForegroundColor = "DarkGray";
            EightkeyForegroundColor = "DarkGray";
        }

        private void DisableOctalKeypad()
        {
            AKeyEnabled = true;
            BKeyEnabled = true;
            CKeyEnabled = true;
            DKeyEnabled = true;
            EKeyEnabled = true;
            FKeyEnabled = true;
            NineKeyEnabled = true;
            EightKeyEnabled = true;

            AkeyForegroundColor = "Gray";
            BkeyForegroundColor = "Gray";
            CkeyForegroundColor = "Gray";
            DkeyForegroundColor = "Gray";
            EkeyForegroundColor = "Gray";
            FkeyForegroundColor = "Gray";
            NinekeyForegroundColor = "Gray";
            EightkeyForegroundColor = "Gray";
        }

        private void EnableBinaryKeypad()
        {
            AKeyEnabled = false;
            BKeyEnabled = false;
            CKeyEnabled = false;
            DKeyEnabled = false;
            EKeyEnabled = false;
            FKeyEnabled = false;
            NineKeyEnabled = false;
            EightKeyEnabled = false;
            SevenKeyEnabled = false;
            SixKeyEnabled = false;
            FiveKeyEnabled = false;
            FourKeyEnabled = false;
            ThreeKeyEnabled = false;
            TwoKeyEnabled = false;

            AkeyForegroundColor = "DarkGray";
            BkeyForegroundColor = "DarkGray";
            CkeyForegroundColor = "DarkGray";
            DkeyForegroundColor = "DarkGray";
            EkeyForegroundColor = "DarkGray";
            FkeyForegroundColor = "DarkGray";
            NinekeyForegroundColor = "DarkGray";
            EightkeyForegroundColor = "DarkGray";
            SevenkeyForegroundColor = "DarkGray";
            SixkeyForegroundColor = "DarkGray";
            FivekeyForegroundColor = "DarkGray";
            FourkeyForegroundColor = "DarkGray";
            ThreekeyForegroundColor = "DarkGray";
            TwokeyForegroundColor = "DarkGray";
        }

        private readonly RelayCommand numericKeyPressedCommand;
        public ICommand NumericKeyPressedCommand => numericKeyPressedCommand;

        private readonly RelayCommand binaryKeyPressedCommand;
        public ICommand BinaryKeyPressedCommand => binaryKeyPressedCommand; 

        private readonly RelayCommand octaKeyPressedCommand;
        public ICommand OctaKeyPressedCommand => octaKeyPressedCommand; 

        private readonly RelayCommand decimalKeyPressedCommand;
        public ICommand DecimalKeyPressedCommand => decimalKeyPressedCommand;   

        private readonly RelayCommand hexaKeyPressedCommand;    
        public ICommand HexaKeyPressedCommand => hexaKeyPressedCommand;     

        private readonly RelayCommand alphabeticKeyPressedCommand;  
        public ICommand AlphabeticKeyPressedCommand => alphabeticKeyPressedCommand; 

        private readonly RelayCommand allClearKeyPressedCommand;
        public ICommand AllClearKeyPressedCommand => allClearKeyPressedCommand;

        private readonly RelayCommand clearKeyPressedCommand;
        public ICommand ClearKeyPressedCommand => clearKeyPressedCommand;

        private readonly RelayCommand shiftFunctionsCommand;    
        public ICommand ShiftFunctionsCommand => shiftFunctionsCommand;     

        private readonly RelayCommand bitwiseFunctionsCommand;  
        public ICommand BitwiseFunctionsCommand => bitwiseFunctionsCommand;             

        private readonly RelayCommand byteFlipCommand;    
        public ICommand ByteFlipCommand => byteFlipCommand;         

        private readonly RelayCommand wordFlipCommand;  
        public ICommand WordFlipCommand => wordFlipCommand;         

        private readonly RelayCommand toggleSignCommand;
        public ICommand ToggleSignCommand => toggleSignCommand;

        private readonly RelayCommand addDecimalCommand;
        public ICommand AddDecimalCommand => addDecimalCommand;

        private readonly RelayCommand arithmeticCommand;
        public ICommand ArithmeticCommand => arithmeticCommand;

        private readonly RelayCommand showResultCommand;
        public ICommand ShowResultCommand => showResultCommand;

        public ProgrammerViewModel()
        {

        }

        public ProgrammerViewModel(IArithmeticServices arithmeticServices,
                                    IProgrammerServices programmerServices)
        {
            this.arithmeticServices = arithmeticServices;
            this.programmerServices = programmerServices;

            base.PropertyChanged += PropChanged;

            numericKeyPressedCommand = new RelayCommand(OnNumericKeyPressed, CanOutputChange);
            allClearKeyPressedCommand = new RelayCommand(OnAllClearKeyPressed, CanOutputChange);
            clearKeyPressedCommand = new RelayCommand(OnClearKeyPressed, CanOutputChange);
            toggleSignCommand = new RelayCommand(OnToggleSign, CanOutputChange);
            addDecimalCommand = new RelayCommand(OnAddDecimal, CanOutputChange);
            arithmeticCommand = new RelayCommand(OnArithmeticFunction, CanOutputChange);
            showResultCommand = new RelayCommand(ShowResult, CanOutputChange);
            shiftFunctionsCommand = new RelayCommand(OnShiftFunction, CanOutputChange);
            bitwiseFunctionsCommand = new RelayCommand(OnBitwiseFunction, CanOutputChange);

            binaryKeyPressedCommand = new RelayCommand(OnBinaryKeyPressed, CanOutputChange);
            octaKeyPressedCommand = new RelayCommand(OnOctaKeyPressed, CanOutputChange);
            decimalKeyPressedCommand = new RelayCommand(OnDecimalKeyPressed, CanOutputChange);
            hexaKeyPressedCommand = new RelayCommand(OnHexaKeyPressed, CanOutputChange);

            alphabeticKeyPressedCommand = new RelayCommand(OnAlphabeticKeyPressed, CanOutputChange);
            //byteFlipCommand = new RelayCommand(OnByteFlip, CanOutputChange);
            //wordFlipCommand = new RelayCommand(OnWordFlip, CanOutputChange);

        }

        private void OnAlphabeticKeyPressed(object commandParameter)
        {
            if (State.ClearOutputOnNextEntry)
            {
                Output = string.Empty;
                State.ClearOutputOnNextEntry = false;
            }

            Output += commandParameter.ToString();
        }

        private void OnBinaryKeyPressed(object commandParameter)
        {
            EnableBinaryKeypad();
            State.CurrentNumberSystem = "Binary";
            Output = string.Empty;
            BinaryOutput = string.Empty;
        }

        private void OnHexaKeyPressed(object commandParameter)
        {
            EnableHexaKepad();
            State.CurrentNumberSystem = "HexaDecimal";
            Output = string.Empty;
            BinaryOutput = string.Empty;
        }   

        private void OnDecimalKeyPressed(object commandParameter)
        {
            EnableHexaKepad();
            EnableDecimalKeypad();
            State.CurrentNumberSystem = "Decimal";
            Output = string.Empty;
            BinaryOutput = string.Empty;
        }

        private void OnOctaKeyPressed(object commandParameter)
        {
            EnableHexaKepad();
            EnableOctalKeypad();
            State.CurrentNumberSystem = "Octal";
            Output = string.Empty;
            BinaryOutput = string.Empty;
        }

        private void PropChanged(object sender, PropertyChangedEventArgs e)
        {
            if (!String.IsNullOrEmpty(Output))
            {
                switch (State.CurrentNumberSystem)
                {
                    case "Binary":

                        BinaryOutput = Output;
                        break;
                    case "Decimal":

                        BinaryOutput = programmerServices.ConvertToBinary(Convert.ToDouble(Output)).ToString();
                        break;
                    case "Octal":

                        BinaryOutput = programmerServices.ConvertFromOctalToBinary(Output).ToString();
                        break;
                    case "HexaDecimal":

                        BinaryOutput = programmerServices.ConvertFromHexaToBinary(Output).ToString();
                        break;
                    default:
                        break;
                }
            }
        }

        private void OnBitwiseFunction(object commandParameter) 
        {
            if (!String.IsNullOrEmpty(Output))
            {
                State.Accumulator = Convert.ToDouble(Output);
                State.ClearOutputOnNextEntry = true;

                switch (commandParameter.ToString())
                {
                    case "AND":
                        State.CurrentFunction = "and";
                        break;
                    case "OR":
                        State.CurrentFunction = "or";
                        break;
                    case "XOR":
                        State.CurrentFunction = "xor";
                        break;
                    case "NOT":

                        if (State.CurrentNumberSystem == "HexaDecimal")
                        {
                            Output = programmerServices.NOTforHexaDecimal(Output).ToString(); 
                        }
                        else if (State.CurrentNumberSystem == "Octal")
                        {
                            Output = programmerServices.NOTforOctal(Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Binary")
                        {
                            Output = programmerServices.NOTforBinary(Output).ToString();
                        }
                        else
                        {
                            Output = programmerServices.NOT(Convert.ToDouble(Output)).ToString();
                        }
                        break;
                    case "NOR":
                        State.CurrentFunction = "nor";
                        break;
                    case "NAND":
                        State.CurrentFunction = "nand";
                        break;
                    case "OnesCompliment":

                        if (State.CurrentNumberSystem == "HexaDecimal")
                        {
                            Output = programmerServices.OnesComplimentforHexaDecimal(Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Octal")
                        {
                            Output = programmerServices.OnesComplimentforOctal(Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Binary")
                        {
                            Output = programmerServices.OnesComplimentforBinary(Output).ToString();
                        }
                        else
                        {
                            Output = programmerServices.OnesCompliment(Convert.ToInt32(Output)).ToString();
                        }
                        break;
                    case "TwosCompliment":

                        if (State.CurrentNumberSystem == "HexaDecimal")
                        {
                            Output = programmerServices.TwosComplimentforHexaDecimal(Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Octal")
                        {
                            Output = programmerServices.TwosComplimentforOctal(Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Binary")
                        {
                            Output = programmerServices.TwosComplimentforBinary(Output).ToString();
                        }
                        else
                        {
                            Output = programmerServices.TwosCompliment(Convert.ToInt32(Output)).ToString();
                        }
                        break;
                    default:
                        break;
                }
            }
        }

        private void OnShiftFunction(object commandParameter)   
        {
            if (!String.IsNullOrEmpty(Output))
            {
                State.Accumulator = Convert.ToDouble(Output);
                State.ClearOutputOnNextEntry = true;

                switch (commandParameter.ToString())
                {
                    case "LeftShift":

                        State.CurrentFunction = "leftshift";
                        break;
                    case "RightShift":
                        State.CurrentFunction = "rightshift";
                        break;

                    default:
                        break;
                }
            }
        }

        private void ShowResult(object commandParameter)
        {
            if (!String.IsNullOrEmpty(Output))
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
                    case "leftshift":

                        if (State.CurrentNumberSystem == "HexaDecimal")
                        {
                            Output = programmerServices.LeftShiftforHexaDecimal(Convert.ToString(State.Accumulator), Output).ToString();    
                        }
                        else if (State.CurrentNumberSystem == "Octal")
                        {
                            Output = programmerServices.LeftShiftforOctal(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Binary")
                        {
                            Output = programmerServices.LeftShiftforBinary(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else
                        {
                            Output = programmerServices.LeftShift(State.Accumulator, Convert.ToDouble(Output)).ToString();
                        }
                        break;
                    case "rightshift":

                        if (State.CurrentNumberSystem == "HexaDecimal")
                        {
                            Output = programmerServices.RightShiftforHexaDecimal(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Octal")
                        {
                            Output = programmerServices.RightShiftforOctal(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Binary")
                        {
                            Output = programmerServices.RightShiftforBinary(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else
                        {
                            Output = programmerServices.RightShift(State.Accumulator, Convert.ToDouble(Output)).ToString();
                        }
                        break;
                    case "and":
                        
                        if (State.CurrentNumberSystem == "HexaDecimal")
                        {
                            Output = programmerServices.ANDforHexaDecimal(Convert.ToString(State.Accumulator), Output).ToString();  
                        }
                        else if (State.CurrentNumberSystem == "Octal")
                        {
                            Output = programmerServices.ANDforOctal(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Binary")
                        {
                            Output = programmerServices.ANDforBinary(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else
                        {
                            Output = programmerServices.AND(State.Accumulator, Convert.ToDouble(Output)).ToString();
                        }
                        break;
                    case "or":

                        if (State.CurrentNumberSystem == "HexaDecimal")
                        {
                            Output = programmerServices.ORforHexaDecimal(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Octal")
                        {
                            Output = programmerServices.ORforOctal(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Binary")
                        {
                            Output = programmerServices.ORforBinary(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else
                        {
                            Output = programmerServices.OR(State.Accumulator, Convert.ToDouble(Output)).ToString();
                        }
                        break;
                    case "xor":

                        if (State.CurrentNumberSystem == "HexaDecimal")
                        {
                            Output = programmerServices.XORforHexaDecimal(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Octal")
                        {
                            Output = programmerServices.XORforOctal(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Binary")
                        {
                            Output = programmerServices.XORforBinary(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else
                        {
                            Output = programmerServices.XOR(State.Accumulator, Convert.ToDouble(Output)).ToString();
                        }
                        break;
                    case "nor":

                        if (State.CurrentNumberSystem == "HexaDecimal")
                        {
                            Output = programmerServices.NORforHexaDecimal(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Octal")
                        {
                            Output = programmerServices.NORforOctal(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Binary")
                        {
                            Output = programmerServices.NORforBinary(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else
                        {
                            Output = programmerServices.NOR(State.Accumulator, Convert.ToDouble(Output)).ToString();
                        }
                        break;
                    case "nand":

                        if (State.CurrentNumberSystem == "HexaDecimal")
                        {
                            Output = programmerServices.NANDforHexaDecimal(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Octal")
                        {
                            Output = programmerServices.NANDforOctal(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else if (State.CurrentNumberSystem == "Binary")
                        {
                            Output = programmerServices.NANDforBinary(Convert.ToString(State.Accumulator), Output).ToString();
                        }
                        else
                        {
                            Output = programmerServices.NAND(State.Accumulator, Convert.ToDouble(Output)).ToString();
                        }
                        break;
                    default:
                        break;
                }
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

        private void OnClearKeyPressed(object commandParameter)
        {
            if (!String.IsNullOrEmpty(Output))
                Output = Output.Remove(Output.Length - 1);
            if (!String.IsNullOrEmpty(BinaryOutput))
            BinaryOutput = BinaryOutput.Remove(BinaryOutput.Length - 1);
        }

        private void OnAllClearKeyPressed(object commandParameter)
        {
            Output = string.Empty;
            BinaryOutput = string.Empty;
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
            return true;
        }
    }
}
