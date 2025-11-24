using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace Maze_Solver.Generator
{
    internal class MazeGenerator
    {

        private int[,] finalMaze;
        private int rows;
        private int cols;
        private Random random;
        private DispatcherTimer timer;

        public MazeGenerator(int Rows, int Cols)
        {
            this.rows = Rows;
            this.cols = Cols;
            this.finalMaze = new int[rows, cols];
            this.random = new Random();
        }



        public int[,] GenerateMaze()
        {

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    finalMaze[i, j] = 1;
                }
            }

            CreatePath(1, 1);
            //start
            finalMaze[0, 0] = 3;
            if (random.Next(2) == 0)
            {
                finalMaze[1, 0] = 0;
            }
            else
            {
                finalMaze[0, 1] = 0;
            }
            
            //finish
            finalMaze[rows - 1, cols - 1] = 4;
            if (random.Next(2) == 0)
            {
                finalMaze[rows - 2, cols - 1] = 0;
            }
            else
            {
                finalMaze[rows - 1, cols - 2] = 0;
            }
            

            return finalMaze;
        }

        private void CreatePath(int row, int col)
        {
            finalMaze[row, col] = 0;
            int[][] direction = new int[][]
            {
                new int[] { 2, 0 },//right
                new int[] { 0, 2 },//down
                new int[] { -2, 0 },//left
                new int[] { 0, -2 },//up
            };

            Randomize(direction);

            foreach (var dir in direction)
            {
                int nrow = row + dir[1];
                int ncol = col + dir[0];

                if (nrow > 0 && nrow < rows - 1 && ncol > 0 && ncol < cols - 1 && finalMaze[nrow, ncol] == 1)
                {
                    finalMaze[row + dir[1] / 2, col + dir[0] / 2] = 0;
                    
                    CreatePath(nrow, ncol);

                }
            }
        }

        private void Randomize(int[][] array)
        {
            for(int i = array.Length - 1; i>0; i--)
            {
                int j = random.Next(i+1);
                var temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }
        }

        public int[,] getMaze()
        {
            return finalMaze;
        }
    }

}
