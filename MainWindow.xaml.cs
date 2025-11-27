using Maze_Solver.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

namespace Maze_Solver
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private MController controller;
        private SolverController solverController;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void txtRows_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex(@"\D");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void txtColumns_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex(@"\D");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {          
            int row = int.Parse(txtRows.Text);
            int col = int.Parse(txtColumns.Text);

            if (row % 2 == 0) // generator doesnt work with even numbers so check if even and if is then add 1
            {
                row++;
            }
            if (col % 2 == 0)
            {
                col++;
            }

            controller = new MController(MazeCanvas, row, col);
            controller.GenerateR();
            //RunMaze(row, col);        //Function mentioned in project PDF
            btnSolve.IsEnabled = true;

        }

        private async void btnSolve_Click(object sender, RoutedEventArgs e)
        {
            await controller.SolveMazeAnimated(10);

        }

        private async void RunMaze(int Rows, int Columns) //function in pdf doc, not currently used but works
        {
            if (Rows % 2 == 0) 
            {
                Rows++;
            }
            if (Columns % 2 == 0)
            {
                Columns++;
            }

            controller = new MController(MazeCanvas, Rows, Columns);
            controller.GenerateR();

            await controller.SolveMazeAnimated(10);
        }
    }
}
