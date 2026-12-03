// C# 15 のラベル付き break と continue のデモ

Cell[,] grid = {
    { new(), new(IsObstacle: true), new(IsTarget: true) },
    { new(), new(IsTarget: true), new() },
    { new(), new(), new() },
};

var flagResult = FindWithFlag(grid);
var gotoResult = FindWithGoto(grid);
var labeledResult = FindWithLabeledBreak(grid);

Console.WriteLine($"フラグ: {flagResult}");
Console.WriteLine($"goto: {gotoResult}");
Console.WriteLine($"ラベル付き break: {labeledResult}");

// 障害物を考慮しない場合、3 つとも (0, 2) を返す。
if (flagResult != (0, 2) || gotoResult != flagResult ||
    labeledResult != flagResult)
    throw new InvalidOperationException(
        "3 つの探索結果が予想と異なります。");

// 障害物に出会ったら次の行へ進む条件を追加する。
Console.WriteLine("障害物の条件を追加:");
var obstacleResult = FindSkippingObstacles(grid);
Console.WriteLine($"ラベル付き continue / break: {obstacleResult}");
if (obstacleResult != (1, 1))
    throw new InvalidOperationException(
        "障害物を考慮した探索結果が予想と異なります。");

// ターゲットがない場合を確認する。
Cell[,] emptyGrid = { { new(), new() } };
if (FindWithFlag(emptyGrid) != null ||
    FindWithGoto(emptyGrid) != null ||
    FindWithLabeledBreak(emptyGrid) != null ||
    FindSkippingObstacles(emptyGrid) != null)
    throw new InvalidOperationException(
        "ターゲットがない場合は null を返します。");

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
                break; // 内側のループだけを抜ける
            }
        }
        if (found)
            break; // 外側でもフラグを確認する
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
    // 探索を終え、結果を返す。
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

        Console.WriteLine($"行 {r} の走査が完了しました");
    }
    return targetPosition;
}

public readonly record struct Cell(
    bool IsObstacle = false, bool IsTarget = false);
