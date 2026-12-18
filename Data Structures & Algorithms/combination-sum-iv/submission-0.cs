public class Solution {
    public int CombinationSum4(int[] nums, int target) {
        var memo = new Dictionary<int, int>();
        return DFS(0);

        int DFS(int carry){
            if(carry == target){
                return 1;
            }
            if(carry > target){
                return 0;
            }
            if(memo.TryGetValue(carry, out var ex)){
                return ex;
            }
            var finalRes = 0;
            foreach(var n in nums){
                var res = DFS(carry + n);
                finalRes += res;
            }
            memo[(carry)] = finalRes;
            return finalRes;
        }
    }
}