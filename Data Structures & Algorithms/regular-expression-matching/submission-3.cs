public class Solution {
    public bool IsMatch(string s, string p) {
        var memo = new Dictionary<(int, int), bool>();

        return DFS(0, 0);

        bool DFS(int p1, int p2){
            if(p2 == p.Length){
                return p1 == s.Length;
            }

            if(memo.TryGetValue((p1, p2), out var cached)){
                return cached;
            }

            bool isNextStar = false;
            if(p2 < p.Length - 1){
                if(p[p2 + 1] == '*')
                    isNextStar = true;
            }

            bool res1 = false;
            bool res2 = false;
            bool res3 = false;

            if(isNextStar){
                // Берём текущий элемент паттерна 0 раз
                res1 = DFS(p1, p2 + 2);

                // Потребляем один символ, если он совпадает
                if(p1 < s.Length && (s[p1] == p[p2] || p[p2] == '.')){
                    res2 = DFS(p1 + 1, p2);
                }
            } else {
                if(p1 < s.Length && (s[p1] == p[p2] || p[p2] == '.')){
                    res3 = DFS(p1 + 1, p2 + 1);
                }
            }

            var res = res1 || res2 || res3;
            memo[(p1, p2)] = res;

            return res;
        }
    }
}