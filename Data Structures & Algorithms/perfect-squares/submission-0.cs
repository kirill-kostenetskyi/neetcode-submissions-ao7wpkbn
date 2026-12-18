public class Solution {
    public int NumSquares(int n) {
        var cache = new Dictionary<int, int>();
        return DFS(n);

        int DFS(int remaining){
            if(remaining == 0){
                return 0;
            }
            if(remaining < 0){
                return -1;
            }
            if(cache.TryGetValue(remaining, out var cachedRes)){
                return cachedRes;
            }
            var finalRes = 0;
            var bestSubRes = int.MaxValue;
            for(int i = 1; i < 10000; i++){
                var perfectSquare = (int) Math.Pow(i, 2);
                var res = DFS(remaining - perfectSquare);
                if(res == -1){
                    break;
                }
                bestSubRes = Math.Min(bestSubRes, res);
            }
            finalRes += bestSubRes;
            finalRes += 1;
            cache[remaining] = finalRes;
            return finalRes;
        }
    }
}