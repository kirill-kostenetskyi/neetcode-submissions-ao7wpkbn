public class Solution {
    public int MinCostClimbingStairs(int[] cost) {
        var dp = new int[2] { 0, 0 };

        for(int i = cost.Length - 1; i >= 0; i--){
            var current = cost[i];
            var res1 = dp[0];
            var res2 = dp[1];
            dp[1] = dp[0];
            var res = Math.Min(res1, res2);
            res += current;
            dp[0] = res;
        }
        return Math.Min(dp[0], dp[1]);

        // var r1 = DFS(0);
        // var r2 = DFS(1);
        // return Math.Min(r1, r2);

        // int DFS(int i){
        //     if(i >= cost.Length){
        //         return 0;
        //     }
        //     var r1 = DFS(i + 1);
        //     var r2 = DFS(i + 2);
        //     var res = Math.Min(r1, r2);
        //     res += cost[i];
        //     return res;
        // }
    }
}