public class Solution {
    public int MinPathSum(int[][] grid) {
        var cache = new Dictionary<(int, int), int>();
        (int, int)[] dirs = {(1, 0), (0, 1)};
        return DFS(0, 0);

        int DFS(int r, int c){
            if(r == grid.Length - 1 && c == grid[0].Length - 1){
                return grid[r][c];
            }

            if(cache.TryGetValue((r, c), out var cachedRes)){
                return cachedRes;
            }

            var bestRes = int.MaxValue;
            foreach(var dir in dirs){
                var nr = dir.Item1 + r;
                var nc = dir.Item2 + c;
                if(nr >= 0 && nr < grid.Length && nc >=0 && nc < grid[0].Length){
                    var res = DFS(nr, nc);
                    bestRes = Math.Min(res, bestRes);
                }
            }
            var finalRes = bestRes + grid[r][c];
            cache[(r, c)] = finalRes;
            return finalRes;
        }
    }
}