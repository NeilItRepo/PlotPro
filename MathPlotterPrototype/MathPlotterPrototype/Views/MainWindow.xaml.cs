using MathPlotterPrototype.ViewModels;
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
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace MathPlotterPrototype.Views
{
    public partial class MainWindow : Window
    {
        private MainViewModel viewModel = new MainViewModel();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void Plot_Click(object sender, RoutedEventArgs e)
        {
            viewModel.UpdatePlot();
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            string startupPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\MathPlotter.svg";
            viewModel.ExportPlot(startupPath);
            MessageBox.Show("Exported to SVG.");
        }
    }

}
