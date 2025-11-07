using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrewsLibrary.MiniApps
{
    public class Cell
    {
        public int X, Y;
        public bool Visited = false;//for recursion
        public bool[] Walls = { true, true, true, true }; // top, right, bottom, left. If these become fals we wont draw a wall there
    }
    public class MazeGenerator
    {
        private int rows, cols;
        private Cell[,] grid;//2d array for maze
        private Random rand = new Random();//random generations

        public MazeGenerator(int rows, int cols)
        {//construct maze 
            this.rows = rows;
            this.cols = cols;
            grid = new Cell[rows, cols];
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    grid[r, c] = new Cell { X = c, Y = r };
        }

        public void Generate(int startRow = 0, int startCol = 0)
        {
            DFS(grid[startRow, startCol]);
        }

        private void DFS(Cell current)//recursive method to "knock down" walls
        {
            current.Visited = true;
            var directions = new[] { 0, 1, 2, 3 }.OrderBy(x => rand.Next()).ToList();

            foreach (var dir in directions){
                int nx = current.X + (dir == 1 ? 1 : dir == 3 ? -1 : 0);//if we move left or right, add or sub 1
                int ny = current.Y + (dir == 2 ? 1 : dir == 0 ? -1 : 0);//if we move up or down, add or sub 1

                if (nx >= 0 && nx < cols && ny >= 0 && ny < rows){//if we're in bounds
                    var next = grid[ny, nx];
                    if (!next.Visited)//visit next, knock down wall
                    {
                        current.Walls[dir] = false;
                        next.Walls[(dir + 2) % 4] = false;
                        DFS(next);
                    }
                }
            }
        }
        
        public Cell[,] GetGrid() => grid;
    }
}
