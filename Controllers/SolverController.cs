using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Maze_Solver.Renderer;

namespace Maze_Solver.Controllers
{
    internal class SolverController
    {
        private RenderMaze renderer;
        private int[,] maze;

        public SolverController(RenderMaze renderer, int[,] maze)
        {
            this.renderer = renderer;
            this.maze = maze;
        }

        public async Task SolveAndDrawAnimated(int delayMs = 50)
        {
            renderer.DrawMaze(maze);
            var path = AStar.FindPath(maze);

            if (path != null)
            {
                await renderer.DrawPathAnimated(path, delayMs);
            }
        }
    }
}