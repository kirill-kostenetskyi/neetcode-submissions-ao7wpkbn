public class Solution {
    public int Rob(int[] nums) {
        if(nums.Length == 1){
            return nums[0];
        }
        var dp = new int[2] {0, 0};
        for(int i = nums.Length - 1; i >= 1; i--){
            var res = Math.Max(dp[1] + nums[i], dp[0]);
            dp[1] = dp[0];
            dp[0] = res;
        }

        var res1 = dp[0];

        dp = new int[2] {0, 0};
        for(int i = nums.Length - 2; i >= 0; i--){
            var res = Math.Max(dp[1] + nums[i], dp[0]);
            dp[1] = dp[0];
            dp[0] = res;
        }

        var res2 = dp[0];

        return Math.Max(res1, res2);
    }
}