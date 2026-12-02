public class Solution {
    public int Tribonacci(int n) {
        var dp = new int[3];
        dp[0] = 0;
        dp[1] = 1;
        dp[2] = 1;
        if(n <= 2){
            return dp[n];
        }
        for(int i = 3; i <= n; i++){
            var next = dp[0] + dp[1] + dp[2];
            dp[0] = dp[1];
            dp[1] = dp[2];
            dp[2] = next;
        }
        return dp[2];
    }
}