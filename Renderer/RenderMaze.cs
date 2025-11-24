using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Maze_Solver.Renderer
{
    internal class RenderMaze
    {
        private int cell = 20; //Cell size
        private Canvas MazeCanvas;

        public RenderMaze(Canvas canvas)
        {
            this.MazeCanvas = canvas;
        }

        public void DrawMaze(int[,] maze)
        {
            MazeCanvas.Children.Clear();
            int rows = maze.GetLength(0);
            int cols = maze.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Brush fillColor;
                    switch (maze[i, j])
                    {
                        case 1:
                            fillColor = Brushes.Black;
                            break;
                        case 0:
                            fillColor = Brushes.White;
                            break;
                        case 2: // Path
                            fillColor = Brushes.Yellow;
                            break;
                        case 3:
                            fillColor = Brushes.Cyan;
                            break;
                        case 4:
                            fillColor = Brushes.Green;
                            break;
                        default:
                            fillColor = Brushes.Black;
                            break;
                    }

                    Rectangle rect = new Rectangle
                    {
                        Width = cell,
                        Height = cell,
                        Fill = fillColor,
                        Stroke = Brushes.Gray,
                        StrokeThickness = 0.5
                    };

                    Canvas.SetLeft(rect, j * cell);
                    Canvas.SetTop(rect, i * cell);
                    MazeCanvas.Children.Add(rect);
                }
            }
        }
      
        public async Task DrawPathAnimated(List<(int, int)> path, int delayMs = 50)
        {
            if (path == null || path.Count == 0)
                return;
            
            for (int i = 1; i < path.Count - 1; i++)
            {
                var (row, col) = path[i];

                Rectangle rect = new Rectangle
                {
                    Width = cell,
                    Height = cell,
                    Fill = Brushes.Yellow,
                    Stroke = Brushes.Orange,
                    StrokeThickness = 1
                };

                Canvas.SetLeft(rect, col * cell);
                Canvas.SetTop(rect, row * cell);
                MazeCanvas.Children.Add(rect);

                await Task.Delay(delayMs);
            }
        }      
    }
}