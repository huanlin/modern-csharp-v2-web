// C# 15 labeled break and continue

Cell[,] grid = {
    { new(), new(IsObstacle: true), new(IsTarget: true) },
    { new(), new(IsTarget: true), new() },
    { new(), new(), new() },
};

var flagResult = FindWithFlag(grid);
var gotoResult = FindWithGoto(grid);
var labeledResult = FindWithLabeledBreak(grid);

Console.WriteLine($"Flag: {flagResult}");
Console.WriteLine($"goto: {gotoResult}");
Console.WriteLine($"labeled break: {labeledResult}");

// Without obstacles, all three methods should find (0, 2).
if (flagResult != (0, 2) || gotoResult != flagResult ||
    labeledResult != flagResult)
    throw new InvalidOperationException(
        "Unexpected results from the three search methods.");

// Add the rule to skip a row on encountering an obstacle.
Console.WriteLine("With the obstacle rule:");
var obstacleResult = FindSkippingObstacles(grid);
Console.WriteLine($"labeled continue / break: {obstacleResult}");
if (obstacleResult != (1, 1))
    throw new InvalidOperationException(
        "Unexpected result with the obstacle rule.");

// Check the case where no target is found.
Cell[,] emptyGrid = { { new(), new() } };
if (FindWithFlag(emptyGrid) != null ||
    FindWithGoto(emptyGrid) != null ||
    FindWithLabeledBreak(emptyGrid) != null ||
    FindSkippingObstacles(emptyGrid) != null)
    throw new InvalidOperationException(
        "Expected null when no target is found.");

static (int Row, int Col)? FindWithFlag(Cell[,] grid)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    bool found = false;
    (int Row, int Col)? targetPosition = null;
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            if (grid[r, c].IsTarget)
            {
                targetPosition = (r, c);
                found = true;
                break; // Exits only the inner loop
            }
        }
        if (found)
            break; // The outer loop must check the flag
    }
    return targetPosition;
}

static (int Row, int Col)? FindWithGoto(Cell[,] grid)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    (int Row, int Col)? targetPosition = null;
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            if (grid[r, c].IsTarget)
            {
                targetPosition = (r, c);
                goto SearchDone;
            }
        }
    }
    SearchDone:
    // Search complete; return the result.
    return targetPosition;
}

static (int Row, int Col)? FindWithLabeledBreak(Cell[,] grid)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    (int Row, int Col)? targetPosition = null;
    searchLoop: for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            if (grid[r, c].IsTarget)
            {
                targetPosition = (r, c);
                break searchLoop;
            }
        }
    }
    return targetPosition;
}

static (int Row, int Col)? FindSkippingObstacles(Cell[,] grid)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    (int Row, int Col)? targetPosition = null;
    searchLoop: for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            if (grid[r, c].IsObstacle)
                continue searchLoop;

            if (grid[r, c].IsTarget)
            {
                targetPosition = (r, c);
                break searchLoop;
            }
        }

        Console.WriteLine($"Row {r} was fully scanned");
    }
    return targetPosition;
}

public readonly record struct Cell(
    bool IsObstacle = false, bool IsTarget = false);
