using Maze_Solver.Generator;
using Maze_Solver.Renderer;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Maze_Solver.Controllers
{
    internal class MController
    {
        private Canvas canvas;
        private MazeGenerator generator;
        private RenderMaze renderer;
        private SolverController solver;
        private int rows;
        private int cols;
        private int[,] currentMaze;

        public MController(Canvas canvas, int Rows, int Cols)
        {
            this.canvas = canvas;
            this.rows = Rows;
            this.cols = Cols;
            generator = new MazeGenerator(rows, cols);
            renderer = new RenderMaze(canvas);
        }


        public void GenerateR()
        {
            currentMaze = generator.GenerateMaze();
            renderer.DrawMaze(currentMaze);
            solver = new SolverController(renderer, currentMaze);
        }

       
        
        public async Task SolveMazeAnimated(int delayMs = 30)
        {
            if (currentMaze == null)
            {
                System.Windows.MessageBox.Show("Please generate a maze first!");
                return;
            }

            if (solver == null)
            {
                solver = new SolverController(renderer, currentMaze);
            }

            await solver.SolveAndDrawAnimated(delayMs);
        }

   
        public int[,] GetMaze()
        {
            return currentMaze;
        }
    }
}