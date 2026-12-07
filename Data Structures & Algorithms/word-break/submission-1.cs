public class Solution {
    public bool WordBreak(string s, IList<string> wordDict) {
        var set = new HashSet<string>(wordDict);
        var cache = new Dictionary<(int, int), bool>();
        return DFS(0, 0);

        bool DFS(int i, int j){
            if(j == s.Length){
                return true;
            }
            var originalI = i;
            var originalJ = j;
            if(cache.TryGetValue((i, j), out var exist)){
                return exist;
            }
            while(j < s.Length && j - i < 20 && set.Contains(s[i..(j+1)]) == false){
                j++;
            }
            var res = false;
            if(j < s.Length && j - i < 20 && set.Contains(s[i..(j+1)]) == true){
                var res1 = DFS(i, j + 1);
                var res2 = DFS(j + 1, j + 1);
                res = res1 || res2;
            }
            cache[(originalI, originalJ)] =  res;
            return res;
        }
    }
}