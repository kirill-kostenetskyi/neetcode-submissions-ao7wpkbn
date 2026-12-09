public class Solution {
    public int FindTargetSumWays(int[] nums, int target) {
        var cache = new Dictionary<(int, int), int>();
        return DFS(0, 0);
        int DFS(int i, int sum){
            if(i == nums.Length){
                return sum != target ? 0 : 1;
            }
            if(cache.TryGetValue((i, sum), out var ex)){
                return ex;
            }
            var res1 = DFS(i + 1, sum + nums[i]);
            var res2 = DFS(i + 1, sum - nums[i]);
            var res = res1 + res2;
            cache[(i, sum)] = res;
            return res;
        }
    }
}