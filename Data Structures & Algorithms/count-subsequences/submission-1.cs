public class Solution {
    public int NumDistinct(string s, string t) {
        var cache = new Dictionary<(int, int), int>();
        return DFS(0, 0);

        int DFS(int p1, int p2){
            if(p2 == t.Length){
                return 1;
            }
            if(p1 == s.Length){
                return 0;
            }
            if(cache.TryGetValue((p1, p2), out var ex)){
                return ex;
            }
            var res = 0;
            if(s[p1] == t[p2]){
                var res1 = DFS(p1 + 1, p2 + 1);
                res += res1;
            }
            var res2 = DFS(p1 + 1, p2);
            res += res2;
            cache[(p1, p2)] = res;
            return res;
        }
    }
}