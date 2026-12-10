public class Solution {
    public bool IsInterleave(string s1, string s2, string s3) {
        if(s1.Length + s2.Length != s3.Length){
            return false;
        }
        var cache = new Dictionary<(int, int), bool>();
        return DFS(0, 0);
        bool DFS(int p1, int p2){
            if(p1 == s1.Length && p2 == s2.Length){
                return true;
            }
            if(cache.TryGetValue((p1, p2), out var ex)){
                return ex;
            }
            var res1 = false;
            var res2 = false;
            int p3 = p1 + p2;
            if(p1 < s1.Length &&  s1[p1] == s3[p3]){
                res1 = DFS(p1 + 1, p2);
            }
            if(p2 < s2.Length && s2[p2] == s3[p3]){
                res2 = DFS(p1, p2 + 1);
            }
            var res = res1 || res2;
            cache[(p1, p2)] = res;
            return res;
            
        }
    }
}