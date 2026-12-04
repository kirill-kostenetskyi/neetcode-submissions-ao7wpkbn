public class Solution {
    public int NumDecodings(string s) {
        var dp = new int[s.Length + 1];
        dp[^1] = 1;
        for(int i = s.Length - 1; i >= 0; i--){
            if(s[i] == '0'){
                dp[i] = 0;
                continue;
            }
            var res1 = dp[i + 1];
            int res2 = 0;
            if(i < s.Length - 1 && (s[i] == '1' || (s[i] == '2' && int.Parse(s[i + 1] +"") <= 6))){
                res2 = dp[i + 2];
            }
            dp[i] = res1 + res2;
        }
        return dp[0];


        // var cache = new int[s.Length];
        // Array.Fill(cache, -1);
        // return DFS(0);

        // int DFS(int i){
        //     if(i == s.Length){
        //         return 1;
        //     }
        //     if(s[i] == '0'){
        //         return 0;
        //     }
        //     if(cache[i] != -1){
        //         return cache[i];
        //     }
        //     var res1 = DFS(i + 1);
        //     int res2 = 0;
        //     if(i < s.Length - 1 && (s[i] == '1' || (s[i] == '2' && int.Parse(s[i + 1] +"") <= 6))){
        //         res2 = DFS(i + 2);
        //     }
        //     var res = res1 + res2;
        //     cache[i] = res;
        //     return res;
        // }
    }
}