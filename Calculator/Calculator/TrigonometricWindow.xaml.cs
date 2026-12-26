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
    /// Interaction logic for TrigonometricWindow.xaml
    /// </summary>
    public partial class TrigonometricWindow : Window
    {
        

        public TrigonometricWindow()
        {
            //var viewModel = new ViewModel();
            //viewModel.Output = string.Empty;

            //DataContext = viewModel;
            InitializeComponent();

            IUnityContainer container = new UnityContainer();
            container.RegisterType<IArithmeticServices, ArithmeticServices>();
            container.RegisterType<ITrigonometricServices, TrigonometricServices>();

            var viewModel = container.Resolve<TrigonometricViewModel>();
            viewModel.Output = string.Empty;

            DataContext = viewModel;

        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Mode_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            ProgrammerWindow programmerWindow = new ProgrammerWindow();
            programmerWindow.Show();
        }
    }
}
