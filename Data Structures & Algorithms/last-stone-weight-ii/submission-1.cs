public class Solution {
    public int LastStoneWeightII(int[] stones) {
        var cache = new Dictionary<(int, int), int>();
        return DFS(0, 0, 0);

        int DFS(int i, int pileA, int pileB){
            if(i == stones.Length){
                return Math.Abs(pileA - pileB);
            }
            if(cache.TryGetValue((i, pileA), out var ex)){
                return ex;
            }
            var res1 = DFS(i + 1, pileA + stones[i], pileB);
            var res2 = DFS(i + 1, pileA, pileB + stones[i]);
            var res = Math.Min(res1, res2);
            cache[(i, pileA)] = res;
            return res;
        }
    }
}