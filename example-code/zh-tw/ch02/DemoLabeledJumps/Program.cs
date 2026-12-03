// 示範 C# 15 具標籤的跳躍陳述式（labeled break 與 continue）

Cell[,] grid = {
    { new(), new(IsObstacle: true), new(IsTarget: true) },
    { new(), new(IsTarget: true), new() },
    { new(), new(), new() },
};

var flagResult = FindWithFlag(grid);
var gotoResult = FindWithGoto(grid);
var labeledResult = FindWithLabeledBreak(grid);

Console.WriteLine($"旗標：{flagResult}");
Console.WriteLine($"goto：{gotoResult}");
Console.WriteLine($"labeled break：{labeledResult}");

// 不考慮障礙物時，三種方式都應在 (0, 2) 找到第一個目標。
if (flagResult != (0, 2) || gotoResult != flagResult || labeledResult != flagResult)
    throw new InvalidOperationException("三種搜尋方式的結果不符預期。");

// 加入遇到障礙物就跳過當列的規則。
Console.WriteLine("加入障礙物規則：");
var obstacleResult = FindSkippingObstacles(grid);
Console.WriteLine($"labeled continue / break：{obstacleResult}");
if (obstacleResult != (1, 1))
    throw new InvalidOperationException("障礙物搜尋結果不符預期。");

// 驗證找不到目標的情況。
Cell[,] emptyGrid = { { new(), new() } };
if (FindWithFlag(emptyGrid) != null ||
    FindWithGoto(emptyGrid) != null ||
    FindWithLabeledBreak(emptyGrid) != null ||
    FindSkippingObstacles(emptyGrid) != null)
    throw new InvalidOperationException("找不到目標時應回傳 null。");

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
                break; // 只能跳出內層迴圈
            }
        }
        if (found)
            break; // 外層還得再檢查一次旗標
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
    // 搜尋結束，傳回結果。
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

        Console.WriteLine($"第 {r} 列已完整掃描");
    }
    return targetPosition;
}

public readonly record struct Cell(bool IsObstacle = false, bool IsTarget = false);
