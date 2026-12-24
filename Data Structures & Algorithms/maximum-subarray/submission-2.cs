public class Solution {
    public int MaxSubArray(int[] nums) {
        var currentSum = nums[0];
        var maximum = currentSum;
        for(int R = 1; R < nums.Length; R++){
            currentSum += nums[R];
            if(nums[R] > currentSum){
                // shift L
                currentSum = nums[R];
            }
            maximum = Math.Max(currentSum, maximum);
        }
        return maximum;
    }
}