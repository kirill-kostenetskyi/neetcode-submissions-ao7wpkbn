public class Solution {
    public bool CanPartition(int[] nums) {
        var cache = new Dictionary<(int, int), bool>();
        var total = nums.Sum();
        if(total % 2 > 0){
            return false;
        }
        var half = total / 2;
        return DFS(0, half);

        bool DFS(int i, int remaining){
            if(remaining == 0){
                return true;
            }
            if(remaining < 0){
                return false;
            }
            if(i >= nums.Length){
                return false;
            }
            if(cache.TryGetValue((i, remaining), out var existing)){
                return existing;
            }
            var res1 = DFS(i + 1, remaining - nums[i]);
            var res2 = DFS(i + 1, remaining);
            var res = res1 || res2;
            cache[(i, remaining)] = res;
            return res;
        }
    }
}