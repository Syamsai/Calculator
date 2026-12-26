using Calculator.Services;
using Calculator.Services.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Unity;

namespace Calculator
{
    /// <summary>
    /// Interaction logic for ProgrammerWindow.xaml
    /// </summary>
    public partial class ProgrammerWindow : Window
    {
        public ProgrammerWindow()
        {
            InitializeComponent();

            IUnityContainer container = new UnityContainer();
            container.RegisterType<IArithmeticServices, ArithmeticServices>();
            container.RegisterType<IProgrammerServices, ProgrammerServices>();

            var viewModel = container.Resolve<ProgrammerViewModel>();
            viewModel.Output = string.Empty;
            viewModel.BinaryOutput = string.Empty;

            //viewModel.AKeyEnabled = true;
            //viewModel.BKeyEnabled = true;
            //viewModel.CKeyEnabled = true;
            //viewModel.DKeyEnabled = true;
            //viewModel.EKeyEnabled = true;
            //viewModel.FKeyEnabled = true;
            viewModel.NineKeyEnabled = true;
            viewModel.EightKeyEnabled = true;
            viewModel.SevenKeyEnabled = true;
            viewModel.SixKeyEnabled = true;
            viewModel.FiveKeyEnabled = true;
            viewModel.FourKeyEnabled = true;
            viewModel.ThreeKeyEnabled = true;
            viewModel.TwoKeyEnabled = true;

            viewModel.AkeyForegroundColor = "DarkGray";
            viewModel.BkeyForegroundColor = "DarkGray";
            viewModel.CkeyForegroundColor = "DarkGray";
            viewModel.DkeyForegroundColor = "DarkGray";
            viewModel.EkeyForegroundColor = "DarkGray";
            viewModel.FkeyForegroundColor = "DarkGray";
            viewModel.PeriodForegroundColor = "DarkGray";
            viewModel.NinekeyForegroundColor = "WhiteSmoke";
            viewModel.EightkeyForegroundColor = "WhiteSmoke";
            viewModel.SevenkeyForegroundColor = "WhiteSmoke";
            viewModel.SixkeyForegroundColor = "WhiteSmoke";
            viewModel.FivekeyForegroundColor = "WhiteSmoke";
            viewModel.FourkeyForegroundColor = "WhiteSmoke";
            viewModel.ThreekeyForegroundColor = "WhiteSmoke";
            viewModel.TwokeyForegroundColor = "WhiteSmoke";

            State.CurrentNumberSystem = "Decimal";

            DataContext = viewModel;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Mode_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            TrigonometricWindow trigonometricWindow = new TrigonometricWindow();
            trigonometricWindow.Show();
        }

        #region Numbers 0 to 9 and ABCDEF

        private void Zero_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("0");
        }

        private void One_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("1");
        }

        private void Two_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("2");
        }

        private void Three_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("3");
        }

        private void Four_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("4");
        }

        private void Five_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("5");
        }

        private void Six_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("6");
        }

        private void Seven_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("7");
        }

        private void Eight_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("8");
        }

        private void Nine_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("9");
        }

        private void F_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("F");
        }

        private void E_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("E");
        }

        private void D_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("D");
        }

        private void C_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("C");
        }

        private void B_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("B");
        }

        private void A_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("A");
        }

        #endregion Numbers 0 to 9 and ABCDEF

        #region ShiftOperators

        private void RightShift_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText(">>");
        }

        private void LeftShift_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("<<");
        }

        #endregion ShiftOperators

        #region Programmer Functions

        private void Byteflip_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void Wordflip_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Nand_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("nand");
        }

        private void Nor_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("nor");
        }

        private void Not_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("not");
        }

        private void Xor_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("xor");
        }

        private void Or_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("or");
        }

        private void And_Click(object sender, RoutedEventArgs e)
        {
            OutputScreen.AppendText("and");
        }

        private void TwosCompliment_Click(object sender, RoutedEventArgs e) 
        {
         
        }

        private void OnesCompliment_Click(object sender, RoutedEventArgs e)
        {
            
        }

        #endregion Programmer Functions

        #region NumberSystems

        private void Octa_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void Decimal_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void Hexa_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void ToggleBinary_Click(object sender, RoutedEventArgs e)
        {
            if (ToggleBinary.Content.ToString().Contains("show binary"))
            {
                ToggleBinary.Content = "hide binary";
            }
            else
            {
                ToggleBinary.Content = "show binary";
            }
        }

        #endregion NumberSystems
    }
}
