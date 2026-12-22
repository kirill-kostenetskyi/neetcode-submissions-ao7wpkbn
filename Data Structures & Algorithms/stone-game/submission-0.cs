public class Solution {
    public bool StoneGame(int[] piles) {
        var cache = new Dictionary<(int, int), int>();

        var res = DFS(0, piles.Length - 1);
        if(res > 0){
            return true;
        }
        return false;

        int DFS(int i, int j){
            if(i > j){
                return 0;
            }

            if(cache.TryGetValue((i, j), out var cachedRes)){
                return cachedRes;
            }

            var currPlayerFirstOption = piles[i];
            var nextPlayerBestScoreForFirst = DFS(i + 1, j);
            var bestProfit = currPlayerFirstOption - nextPlayerBestScoreForFirst;

            var currPlayerSecondOption = piles[j];
            var nextPlayerBestScoreForSecond = DFS(i, j - 1);
            bestProfit = Math.Max(bestProfit, currPlayerSecondOption - nextPlayerBestScoreForSecond);

            cache[(i, j)] = bestProfit;
            return bestProfit;
        }
    }
}