using System.Numerics;

namespace LeetCode.Problems
{
    public class SudokuSolverSolution
    {
        private readonly int[] rows = new int[9];
        private readonly int[] columns = new int[9];
        private readonly int[] boxes = new int[9];
        private const int All = 0x1FF;

        public void SolveSudoku(char[][] board)
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (board[r][c] != '.')
                        Place(r, c, board[r][c] - '1');
                }
            }

            Solve(board);
        }

        private bool Solve(char[][] board)
        {
            FindBestCell(board, out int r, out int c, out int mask, out int count);

            if (count == 10)
                return true;
            if (count == 0)
                return false;

            while (mask != 0)
            {
                int d = BitOperations.TrailingZeroCount(mask);
                mask &= mask - 1;

                board[r][c] = (char)('1' + d);
                Place(r, c, d);

                if (Solve(board))
                    return true;

                Remove(r, c, d);
                board[r][c] = '.';
            }

            return false;
        }

        private void FindBestCell(char[][] board, out int bestR, out int bestC, out int bestMask, out int bestCount)
        {
            bestR = bestC = bestMask = 0;
            bestCount = 10;

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (board[r][c] != '.')
                        continue;

                    int mask = All & ~(rows[r] | columns[c] | boxes[(r / 3) * 3 + c / 3]);
                    int count = BitOperations.PopCount((uint)mask);

                    if (count < bestCount)
                    {
                        bestR = r;
                        bestC = c;
                        bestMask = mask;
                        bestCount = count;

                        if (count <= 1)
                            return;
                    }
                }
            }
        }

        private void Place(int r, int c, int d)
        {
            int bit = 1 << d;
            rows[r] |= bit;
            columns[c] |= bit;
            boxes[(r / 3) * 3 + c / 3] |= bit;
        }

        private void Remove(int r, int c, int d)
        {
            int bit = ~(1 << d);
            rows[r] &= bit;
            columns[c] &= bit;
            boxes[(r / 3) * 3 + c / 3] &= bit;
        }
    }
}
