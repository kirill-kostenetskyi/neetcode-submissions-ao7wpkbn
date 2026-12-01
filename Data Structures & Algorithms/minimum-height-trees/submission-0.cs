public class Solution {
    public List<int> FindMinHeightTrees(int n, int[][] edges) {
        if (n == 1)
        {
            return new List<int> { 0 };
        }   
        var adjList = new Dictionary<int, List<int>>();
        var degrees = new Dictionary<int, int>();
        for(int i = 0; i < n; i++){
            adjList[i] = new List<int>();
            degrees[i] = 0;
        }
        foreach(var e in edges){
            var a = e[0];
            var b = e[1];
            adjList[a].Add(b);
            adjList[b].Add(a);
            degrees[a]++;
            degrees[b]++;
        }

        var q = new Queue<int>();
        foreach(var kv in degrees){
            if(kv.Value == 1){
                q.Enqueue(kv.Key);
            }
        }
        var lastLayer = new List<int>();
        while(q.Count > 0){
            lastLayer.Clear();
            var currentCount = q.Count;
            for(int i = 0; i < currentCount; i++){
                var t = q.Dequeue();
                lastLayer.Add(t);
                foreach(var nei in adjList[t]){
                    degrees[nei]--;
                    if(degrees[nei] == 1){
                        q.Enqueue(nei);
                    }
                }
            }
        }
        return lastLayer;
    }
}