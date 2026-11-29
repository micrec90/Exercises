namespace LeetCode.Problems
{
    public class ProcessRestrictedFriendRequestsSolution
    {
        private int[] parent;

        private int Find(int x)
        {
            while (parent[x] != x)
            {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        }

        public bool[] FriendRequests(int n, int[][] restrictions, int[][] requests)
        {
            parent = new int[n];
            for (int i = 0; i < n; i++)
                parent[i] = i;

            var result = new bool[requests.Length];

            for (int j = 0; j < requests.Length; j++)
            {
                int pu = Find(requests[j][0]);
                int pv = Find(requests[j][1]);

                if (pu == pv)
                {
                    result[j] = true;
                    continue;
                }

                bool ok = true;
                foreach (var r in restrictions)
                {
                    int px = Find(r[0]);
                    int py = Find(r[1]);
                    if ((px == pu && py == pv) || (px == pv && py == pu))
                    {
                        ok = false;
                        break;
                    }
                }

                if (ok)
                    parent[pu] = pv;
                result[j] = ok;
            }

            return result;
        }
    }
}
