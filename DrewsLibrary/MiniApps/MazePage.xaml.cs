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

namespace DrewsLibrary.MiniApps
{

    /// <summary>
    /// Interaction logic for MazePage.xaml
    /// </summary>
    public partial class MazePage : Page
    {
        private Cell[,] lastMaze;//help keep track of last maze generated
        private const int MaxMazeSize = 50;//max size for the maze
        public MazePage()
        {
            InitializeComponent();
            MazeCanvas.SizeChanged += (s, e) => ReDrawMaze();//in case the user resizes, redraw the maze

        }
        private void GenerateMaze_Click(object sender, RoutedEventArgs e)//button to generate
        {
            if (!int.TryParse(RowsInput.Text, out int rows) || rows <= 0)//error handling
            {
                ErrorText.Text = "Enter a valid number of rows.";
                return;
            }

            if (!int.TryParse(ColsInput.Text, out int cols) || cols <= 0)
            {
                ErrorText.Text = "Enter a valid number of columns.";
                return;
            }

            if (rows > MaxMazeSize || cols > MaxMazeSize)
            {
                ErrorText.Text = $"Maximum allowed maze size is {MaxMazeSize}×{MaxMazeSize}.";
                return;
            }

            //clear on success
            ErrorText.Text = "";

            //generate and draw the maze
            //Check MazeGenerator.cs for recursive generator alg
            var generator = new MazeGenerator(rows, cols);
            generator.Generate();
            var grid = generator.GetGrid();
            lastMaze = grid;
            DrawMaze(grid);
        }

        private void ReDrawMaze()//redraw method
        {
            if (lastMaze != null)
                DrawMaze(lastMaze);
        }


        private void DrawMaze(Cell[,] grid)
        {
            //clear maze, get grid size
            MazeCanvas.Children.Clear();
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            // compute maximum possible cell size that fits in the canvas
            double cellSizeX = MazeCanvas.ActualWidth / cols;
            double cellSizeY = MazeCanvas.ActualHeight / rows;
            double cellSize = Math.Min(cellSizeX, cellSizeY);

            double mazeWidth = cols * cellSize;//useful for centering maze
            double mazeHeight = rows * cellSize;

            // Center offset
            double offsetX = (MazeCanvas.ActualWidth / 2) - (mazeWidth / 2);
            double offsetY = (MazeCanvas.ActualHeight / 2) - (mazeHeight / 2);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    var cell = grid[r, c];
                    double x = c * cellSize + offsetX;
                    double y = r * cellSize + offsetY;


                    // draw walls
                    if (cell.Walls[0]) DrawLine(x, y, x + cellSize, y);
                    if (cell.Walls[1]) DrawLine(x + cellSize, y, x + cellSize, y + cellSize);
                    if (cell.Walls[2]) DrawLine(x, y + cellSize, x + cellSize, y + cellSize);
                    if (cell.Walls[3]) DrawLine(x, y, x, y + cellSize);
                }
            }

            var startMarker = new Ellipse
            {
                Width = cellSize * 0.6,
                Height = cellSize * 0.6,
                Fill = Brushes.Green
            };
            Canvas.SetLeft(startMarker, offsetX + cellSize * 0.2);
            Canvas.SetTop(startMarker, offsetY + cellSize * 0.2);
            MazeCanvas.Children.Add(startMarker);

            // Add exit (bottom-right)
            var exitMarker = new Ellipse
            {
                Width = cellSize * 0.6,
                Height = cellSize * 0.6,
                Fill = Brushes.Red
            };
            Canvas.SetLeft(exitMarker, offsetX + (cols - 1) * cellSize + cellSize * 0.2);
            Canvas.SetTop(exitMarker, offsetY + (rows - 1) * cellSize + cellSize * 0.2);
            MazeCanvas.Children.Add(exitMarker);
        }

        private void DrawLine(double x1, double y1, double x2, double y2)
        {
            var line = new Line
            {
                X1 = x1,
                Y1 = y1,
                X2 = x2,
                Y2 = y2,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            MazeCanvas.Children.Add(line);
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HomePage());
        }
    }
}
