public class Solution {
    public int LongestIncreasingPath(int[][] matrix) {
        var cache = new Dictionary<(int, int), int>();
        (int r, int c)[] dirs = {(0, 1), (1, 0), (-1, 0), (0, -1)};
        var bestRes = 0;
        for(int r = 0; r < matrix.Length; r++){
            for(int c = 0; c < matrix[0].Length; c++){
                var res = DFS(r, c);
                bestRes = Math.Max(bestRes, res);
            }
        }
        return bestRes;
        int DFS(int r, int c){
            if(cache.TryGetValue((r, c), out var ex)){
                return ex;
            }
            var bestRes = 0;
            foreach(var d in dirs){
                var nr = d.r + r;
                var nc = d.c + c;
                if(nr >= 0 && nr < matrix.Length && nc >= 0 && nc <matrix[0].Length) {
                    if(matrix[nr][nc] < matrix[r][c]){
                        var res = DFS(nr, nc);
                        bestRes = Math.Max(bestRes, res);
                    }
                }
            }
            bestRes += 1;
            cache[(r, c)] = bestRes;
            return bestRes;
        }
    }
}