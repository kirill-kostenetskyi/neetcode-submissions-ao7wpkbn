public class Solution {
    public int LengthOfLIS(int[] nums) {
        var dp = new int[nums.Length];
        Array.Fill(dp, 0);
        var finalRes = 0;
        for(int i = nums.Length - 1; i >= 0; i--){
            int bestRes = 0;
            for(int j = i + 1; j < nums.Length; j++){
                if(nums[j] > nums[i]){
                    bestRes = Math.Max(bestRes, dp[j]);
                }
            }
            bestRes += 1;
            dp[i] = bestRes;
            finalRes = Math.Max(finalRes, bestRes);
        }
        return finalRes;

        // int bestRes = 0;
        // var cache = new Dictionary<int, int>();
        // for(int i = 0; i < nums.Length; i++){
        //     var res = DFS(i);
        //     bestRes = Math.Max(bestRes, res);
        // }
        // return bestRes;

        // int DFS(int i){
        //     if(cache.TryGetValue(i, out var existing)){
        //         return existing;
        //     }
        //     int bestRes = 0;
        //     for(int j = i + 1; j < nums.Length; j++){
        //         if(nums[j] > nums[i]){
        //             var res = DFS(j);
        //             bestRes = Math.Max(bestRes, res);
        //         }
        //     }
        //     bestRes += 1;
        //     cache[i] = bestRes;
        //     return bestRes;
        // }
    }
}