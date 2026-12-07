public class Solution {
    public int MaxProduct(int[] nums) {
        var globalMax = int.MinValue;
        (int max, int min) = DFS(0);
        return globalMax;

        (int, int) DFS(int i){ // какой мин и макс начиная с текущего ай
            if(i == nums.Length){
                return (1, 1);
            }
            (int max, int min) = DFS(i + 1);

            var newMax = Math.Max(Math.Max(nums[i], nums[i] * max), nums[i] * min);
            var newMin = Math.Min(Math.Min(nums[i], nums[i] * max), nums[i] * min);

            globalMax = Math.Max(globalMax, newMax);
            return (newMax, newMin);
        }
    }
}