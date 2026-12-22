public class Solution {
    public int StoneGameII(int[] piles) {
        var cache = new Dictionary<(int, int), int>();

        var aliceProfit =  DFS(0, 1);

        // Alice + Bob = 26
        // Alice - Bob = -6
        // 2 times Alice = 20
        // Alice = 10

        var res = (piles.Sum() + aliceProfit) / 2;

        return res;

        int DFS(int i, int M){
            if(i >= piles.Length){
                return 0;
            }

            if(cache.TryGetValue((i, M), out var cachedRes)){
                return cachedRes;
            }

            var upperBound = Math.Min(piles.Length, i + (M * 2));
            var sum = 0;
            var bestRes = int.MinValue;
            var stonesTaken = 1;
            for(int j = i; j < upperBound; j++){
                sum += piles[j];
                var nextM = Math.Max(M, stonesTaken);
                var nextRes = DFS(j + 1, nextM);
                stonesTaken++;
                var profit = sum - nextRes;
                bestRes = Math.Max(bestRes, profit);
            }

            cache[(i, M)] = bestRes;
            return bestRes;
        }
    }
}