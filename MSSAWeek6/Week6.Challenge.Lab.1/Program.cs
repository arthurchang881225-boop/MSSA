/*
1. You are given an n x n 2D matrix representing an image, rotate the image by 90 degrees (clockwise).

You have to rotate the image in-place, which means you have to modify the input 2D matrix directly. DO NOT allocate another 2D matrix and do the rotation.

Example 1:

Input: matrix = [[1,2,3],[4,5,6],[7,8,9]]

Output: [[7,4,1],[8,5,2],[9,6,3]]

Example 2:

Input: matrix = [[5,1,9,11],[2,4,8,10],[13,3,6,7],[15,14,12,16]]

Output: [[15,13,2,5],[14,3,4,1],[12,6,8,9],[16,7,10,11]]

*/

int[][] example1 =
[
    [1, 2, 3],
    [4, 5, 6],
    [7, 8, 9]
];

int[][] example2 =
[
    [5, 1, 9, 11],
    [2, 4, 8, 10],
    [13, 3, 6, 7],
    [15, 14, 12, 16]
];

Console.WriteLine("Example 1 before: " + Format(example1));
RotateB(example1);
Console.WriteLine("Example 1 after:  " + Format(example1));
Console.WriteLine("Expected:         [[7,4,1],[8,5,2],[9,6,3]]");
Console.WriteLine();

Console.WriteLine("Example 2 before: " + Format(example2));
RotateB(example2);
Console.WriteLine("Example 2 after:  " + Format(example2));
Console.WriteLine("Expected:         [[15,13,2,5],[14,3,4,1],[12,6,8,9],[16,7,10,11]]");

// Approach B: transpose, then reverse each row.
//   Transpose:        (r, c) -> (c, r)
//   Reverse each row: (c, r) -> (c, n-1-r)
//   Together:         (r, c) -> (c, n-1-r), which is the rotation rule.
static void RotateB(int[][] matrix)
{
    int n = matrix.Length;

    // Step 1: transpose. Swap (i, j) with (j, i) across the main diagonal.
    // j starts at i + 1 so each pair is swapped once. Swapping twice would undo it.
    for (int i = 0; i < n; i++)
    {
        for (int j = i + 1; j < n; j++)
        {
            (matrix[i][j], matrix[j][i]) = (matrix[j][i], matrix[i][j]);
        }
    }

    // Step 2: reverse each row. Swap from both ends and stop when the pointers meet.
    for (int i = 0; i < n; i++)
    {
        int left = 0, right = n - 1;
        while (left < right)
        {
            (matrix[i][left], matrix[i][right]) = (matrix[i][right], matrix[i][left]);
            left++;
            right--;
        }
    }
}

static string Format(int[][] matrix) =>
    "[" + string.Join(",", matrix.Select(row => "[" + string.Join(",", row) + "]")) + "]";

// Approach A: rotate the matrix one ring (layer) at a time, moving groups of 4 cells.
// To use it: uncomment the method below, then change the two RotateB(...) calls above to RotateA(...).

// static void RotateA(int[][] matrix)
// {
//     int n = matrix.Length;
//
//     // There are n / 2 rings. If n is odd, the center cell stays where it is.
//     for (int i = 0; i < n / 2; i++)
//     {
//         // Walk along the top row of ring i. Stop before the last cell:
//         // that corner is already handled as the "right" cell of the first group.
//         for (int j = i; j < n - 1 - i; j++)
//         {
//             // The 4 cells in this group:
//             //   top    = (i, j)
//             //   right  = (j, n-1-i)
//             //   bottom = (n-1-i, n-1-j)
//             //   left   = (n-1-j, i)
//             // Values move clockwise: top -> right -> bottom -> left -> top.
//             // Save top, then fill backwards so nothing is overwritten before it's copied.
//             int temp = matrix[i][j];                                  // save top
//             matrix[i][j] = matrix[n - 1 - j][i];                      // left   -> top
//             matrix[n - 1 - j][i] = matrix[n - 1 - i][n - 1 - j];      // bottom -> left
//             matrix[n - 1 - i][n - 1 - j] = matrix[j][n - 1 - i];      // right  -> bottom
//             matrix[j][n - 1 - i] = temp;                              // top    -> right
//         }
//     }
// }
