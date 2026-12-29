public class Solution {
    public int Jump(int[] nums) {
        if(nums.Length == 1){
            return 0;
        }
        var currentEnd = nums[0];
        var jumps = 0;
        var i = 0;
        while(true){
            if(i == nums.Length - 1){
                return jumps;
            }
            var loopEnd = currentEnd;
            if(loopEnd >= nums.Length - 1){
                loopEnd = nums.Length - 1;
            }
            for(int j = i + 1; j <= loopEnd; j++){
                currentEnd = Math.Max(currentEnd, nums[j] + j);
            }
            i = loopEnd;
            jumps++;
        }
        return jumps;
    }
}