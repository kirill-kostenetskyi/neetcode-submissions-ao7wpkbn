public class Solution {
    public bool CanJump(int[] nums) {
        var i = 0;
        var upperB = nums[0];

        while(i < nums.Length && i <= upperB){
            upperB = Math.Max(nums[i] + i, upperB);
            i++;
        }
        if(i == nums.Length){
            return true;
        }
        return false;
    }
}