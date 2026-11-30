public class Solution {
    public int[] FindRedundantConnection(int[][] edges) {
        var parents = new int[edges.Length + 1];
        var ranks = new int[edges.Length + 1];
        for(int i = 0 ; i< parents.Length; i++){
            parents[i] = i;
            ranks[i] = 1;
        }
        for(int i = 0 ; i < edges.Length; i++){
            var a = edges[i][0];
            var b = edges[i][1];
            var res = Union(a, b);
            if(res == false){
                return new int[2]{ a, b };
            }
        }
        return new int[2];

        bool Union(int a, int b){
            var parentA = Find(a);
            var parentB = Find(b);
            if(parentA == parentB){
                return false;
            } else {
                if(ranks[parentA] > ranks[parentB]){
                    parents[parentB] = parentA;
                    ranks[parentA] += ranks[parentB];
                    ranks[parentB] = 0;
                } else if(ranks[parentB] > ranks[parentA]){
                    parents[parentA] = parentB;
                    ranks[parentB] += ranks[parentA];
                    ranks[parentA] = 0;
                } else {
                    parents[parentB] = parentA;
                    ranks[parentA] += ranks[parentB];
                    ranks[parentB] = 0;
                }
                return true;
            }
        }   

        int Find(int e){
            var current = e;
            while(parents[current] != current){
                var next = parents[current];
                parents[current] = parents[next];
                current = next;
            }
            return current;
        }     
    }

}