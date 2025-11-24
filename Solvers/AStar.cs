using System;
using System.Collections.Generic;
using System.Linq;

namespace Maze_Solver.Controllers
{
    public class AStar
    {
        public class Node : IComparable<Node>
        {
            public int Row { get; set; }
            public int Col { get; set; }
            public int GScore { get; set; }
            public int FScore { get; set; }
            public Node Parent { get; set; }

            public Node(int row, int col)
            {
                Row = row;
                Col = col;
                GScore = int.MaxValue;
                FScore = int.MaxValue;
            }

            public int CompareTo(Node other)
            {
                int result = FScore.CompareTo(other.FScore);
                if (result == 0)
                {                 
                    result = Row.CompareTo(other.Row);
                    if (result == 0)
                        result = Col.CompareTo(other.Col);
                }
                return result;
            }

            public override bool Equals(object obj)
            {
                if (obj is Node node)
                    return Row == node.Row && Col == node.Col;
                return false;
            }

            public override int GetHashCode()
            {
                return Row * 10000 + Col;
            }
        }

        public static List<(int, int)> FindPath(int[,] grid)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
           
            (int, int)? start = null;
            (int, int)? end = null;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (grid[r, c] == 3)
                        start = (r, c);
                    else if (grid[r, c] == 4)
                        end = (r, c);
                }
            }

            if (start == null || end == null)
                return null;

            
            int Heuristic((int, int) pos)
            {
                return Math.Abs(pos.Item1 - end.Value.Item1) + Math.Abs(pos.Item2 - end.Value.Item2);
            }

            
            var openSet = new SortedSet<Node>();
            var allNodes = new Dictionary<(int, int), Node>();
            var closedSet = new HashSet<(int, int)>();

            var startNode = new Node(start.Value.Item1, start.Value.Item2);
            startNode.GScore = 0;
            startNode.FScore = Heuristic(start.Value);

            openSet.Add(startNode);
            allNodes[(start.Value.Item1, start.Value.Item2)] = startNode;

            
            var directions = new (int, int)[] { (-1, 0), (1, 0), (0, -1), (0, 1) };

            while (openSet.Count > 0)
            {
                var current = openSet.Min;
                openSet.Remove(current);

                var currentPos = (current.Row, current.Col);
                closedSet.Add(currentPos);

                
                if (current.Row == end.Value.Item1 && current.Col == end.Value.Item2)
                {
                    return ReconstructPath(current);
                }

                
                foreach (var (dr, dc) in directions)
                {
                    int newRow = current.Row + dr;
                    int newCol = current.Col + dc;
                   
                    if (newRow < 0 || newRow >= rows || newCol < 0 || newCol >= cols)
                        continue;
                
                    if (grid[newRow, newCol] == 1)
                        continue;

                    var neighborKey = (newRow, newCol);
                    
                    if (closedSet.Contains(neighborKey))
                        continue;

                    if (!allNodes.ContainsKey(neighborKey))
                    {
                        allNodes[neighborKey] = new Node(newRow, newCol);
                    }

                    var neighbor = allNodes[neighborKey];
                    int tentativeGScore = current.GScore + 1;

                    if (tentativeGScore < neighbor.GScore)
                    {                        
                        openSet.Remove(neighbor);

                        neighbor.Parent = current;
                        neighbor.GScore = tentativeGScore;
                        neighbor.FScore = tentativeGScore + Heuristic(neighborKey);

                        openSet.Add(neighbor);
                    }
                }
            }

            return null;
        }

        private static List<(int, int)> ReconstructPath(Node endNode)
        {
            var path = new List<(int, int)>();
            var current = endNode;

            while (current != null)
            {
                path.Add((current.Row, current.Col));
                current = current.Parent;
            }

            path.Reverse();
            return path;
        }
    }
}
