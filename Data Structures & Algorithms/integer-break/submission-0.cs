public class Solution {
    public int IntegerBreak(int n) {
        var cache = new Dictionary<int, int>();
        return DFS(n);

        int DFS(int num){
            if(num == 1){
                return 1;
            }
            if(cache.TryGetValue(num, out var cached)){
                return cached;
            }
            var bestRes = num == n ? 0 : num;
            for(int l = 1; l < num; l++){
                var r = num - l;
                var bestLeft = DFS(l);
                var bestRight = DFS(r);
                var thisRangeBest = bestLeft * bestRight;
                bestRes = Math.Max(bestRes, thisRangeBest);
                bestRes = Math.Max(l * r, bestRes); // избыточно, но мне так понятнее
            }
            cache[num] = bestRes;
            return bestRes;
        }
    }
}