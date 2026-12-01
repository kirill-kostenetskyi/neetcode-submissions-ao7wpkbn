public class Solution {
    public double[] CalcEquation(List<List<string>> equations, double[] values, List<List<string>> queries) {
        var adjList = new Dictionary<string, List<(string Node, double Weight)>>();
        foreach(var e in equations){
            var first = e[0];
            var second = e[1];
            adjList[first] = new List<(string, double)>();
            adjList[second] = new List<(string, double)>();
        }

        for(int i = 0; i < equations.Count; i++){
            var first = equations[i][0];
            var second = equations[i][1];
            var weight = values[i];
            adjList[first].Add((second, weight)); 
            adjList[second].Add((first, 1 / weight)); 
        }

        var res = new List<double>();
        var visited = new HashSet<string>();
        var cache = new Dictionary<(string, string), double>();
        foreach(var q in queries){
            visited.Clear();
            if(adjList.ContainsKey(q[0]) == false || adjList.ContainsKey(q[1]) == false){
                res.Add(-1);
            } else {
                var qRes = DFS(q[0], q[1]);
                res.Add(qRes);
            }
        }
        return res.ToArray();

        double DFS(string current, string target){
            if(current == target){
                return 1;
            }
            if(visited.Contains(current)){
                return -1;
            }
            if(cache.TryGetValue((current, target), out var cached)){
                return cached;
            }
            visited.Add(current);

            double res = -1;
            foreach(var next in adjList[current]){
                var nextRes = DFS(next.Node, target);
                if(nextRes != -1){
                    res = nextRes * next.Weight;
                    break;
                }
            }
            if(res != -1){
                cache.Add((current, target), res);
            }
            return res;
        }
    }
}