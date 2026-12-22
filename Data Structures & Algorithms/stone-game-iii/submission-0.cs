public class Solution {
    public string StoneGameIII(int[] stoneValue) {
        var cache = new Dictionary<int, int>();

        var aliceBestProfit = DFS(0);
        if(aliceBestProfit == 0){
            return "Tie";
        }
        if(aliceBestProfit > 0){
            return "Alice";
        } else {
            return "Bob";
        }

        int DFS(int i){
            if(i >= stoneValue.Length){
                return 0;
            }

            if(cache.TryGetValue(i, out var cachedRes)){
                return cachedRes;
            }

            var firstOption = stoneValue[i];
            var nextPlayerBestRes1 = DFS(i + 1);
            var myProfit1 = firstOption - nextPlayerBestRes1;
            var bestProfit = myProfit1;

            if(i + 1 < stoneValue.Length){
                var secondOption = stoneValue[i] + stoneValue[i + 1];
                var nextPlayerBestRes2 = DFS(i + 2);
                var myProfit2 = secondOption - nextPlayerBestRes2;
                bestProfit = Math.Max(bestProfit, myProfit2);
            }
            if(i + 2 < stoneValue.Length){
                var thirdOption = stoneValue[i] + stoneValue[i + 1] + stoneValue[i + 2];
                var nextPlayerBestRes3 = DFS(i + 3);
                var myProfit3 = thirdOption - nextPlayerBestRes3;
                bestProfit = Math.Max(bestProfit, myProfit3);
            }

            cache[i] = bestProfit;
            return bestProfit;
        }
    }
}