public class Solution {
    public int MinDistance(string word1, string word2) {
        var cache = new Dictionary<(int, int), int>();
        return DFS(0, 0);
        int DFS(int p1, int p2){
            if(p2 == word2.Length){
                return word1.Length - p1;
            }
            if(p1 == word1.Length){
                return word2.Length - p2;
            }
            if(cache.TryGetValue((p1, p2), out var ex)){
                return ex;
            }
            int res = 0;
            if(word1[p1] != word2[p2]){
                var replaceRes = DFS(p1 + 1, p2 + 1);
                var removeRes = DFS(p1 + 1, p2);
                var insertRes = DFS(p1, p2 + 1);
                res = Math.Min(replaceRes, Math.Min(removeRes, insertRes));
                res++;
            } else {
                res = DFS(p1 + 1, p2 + 1);
            }
            cache[(p1, p2)] = res;
            return res;
        }
    }
}