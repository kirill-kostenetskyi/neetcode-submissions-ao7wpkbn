public class Solution {
    public int CoinChange(int[] coins, int amount) {
        var cache = new int[amount + 1];
        Array.Fill(cache, -2);

        return DFS(amount);

        int DFS(int remaining){
            if(remaining == 0){
                return 0;
            }
            if(remaining < 0){
                return -1;
            }
            if(cache[remaining] != -2){
                return cache[remaining];
            }
            var bestRes = int.MaxValue;
            foreach(var c in coins){
                var res = DFS(remaining - c);
                if(res == -1){
                    continue;
                }
                if(res >= 0){
                    bestRes = Math.Min(bestRes, res);
                }
            }
            int finalRes = 0; 
            if(bestRes == int.MaxValue){
                finalRes = -1;
            } else {
                finalRes = bestRes + 1;
            }
            cache[remaining] = finalRes;
            return finalRes;
        }
    }
}