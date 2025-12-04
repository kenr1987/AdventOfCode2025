namespace Aoc2024Day01.Models;

public class PaperRollGridManager(IEnumerable<string> paperRollConfigurations)
{
    private const char RollIdentifier = '@';
    private const char EmptyIdentifier = '.';

    public char[,] PaperRollGrid { get; } = GetArray(paperRollConfigurations);

    public int FindAccessiblePaperRolls(int maxAdjacent = 4, bool removeRollsContinuously = false, bool rerunUntilAllRemoved = false)
    {
        var fullCount = 0;

        int cycleCount;
        do
        {
            cycleCount = 0;
            for (var i = 0; i < PaperRollGrid.GetLength(0); i++)
            {
                for (var j = 0; j < PaperRollGrid.GetLength(1); j++)
                {
                    var adjacentPaperRolls = 0;

                    if (!IsPositionPaperRole(PaperRollGrid, (i, j)))
                    {
                        continue;
                    }

                    var adjacentPositions = GetAdjacentPositions(PaperRollGrid, (i, j));
                    adjacentPaperRolls +=
                        adjacentPositions.Count(position => IsPositionPaperRole(PaperRollGrid, position));

                    if (adjacentPaperRolls < maxAdjacent)
                    {
                        cycleCount++;
                        if (removeRollsContinuously)
                        {
                            PaperRollGrid[i, j] = EmptyIdentifier;
                        }
                    }
                }
            }
            fullCount += cycleCount;

        } while (rerunUntilAllRemoved && cycleCount > 0);

        return fullCount;
    }

    private static bool IsPositionPaperRole(char[,] grid, (int row, int col) position)
    {
        return grid[position.row, position.col] is RollIdentifier;
    }

    public static List<(int, int)> GetAdjacentPositions(char[,] grid, (int i, int j) position)
    {
        List<(int, int)> possibleAdjacentPositions =
        [
            (position.i - 1, position.j - 1), (position.i - 1, position.j), (position.i - 1, position.j + 1),
            (position.i, position.j - 1), (position.i, position.j + 1),
            (position.i + 1, position.j - 1), (position.i + 1, position.j), (position.i + 1, position.j + 1),
        ];

        var adjacentPositions = possibleAdjacentPositions
            .Where(tuple =>
            {
                var (item1, item2) = tuple;
                return 0 <= item1 && item1 < grid.GetLength(0)
                                  && 0 <= item2 && item2 < grid.GetLength(1);
            });

        return adjacentPositions.ToList();
    }

    private static char[,] GetArray(IEnumerable<string> configuration)
    {
        var configList = configuration.ToList();
        var rows = configList.Count;
        var cols = configList[1].Length;

        var array = new char[rows, cols];
        for (var row = 0; row < rows; row++)
        {
            for (var col = 0; col < cols; col++)
            {
                array[row, col] = configList[row][col];
            }
        }

        return array;
    }
}
