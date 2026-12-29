public class Solution {
    public int MaxSubArray(int[] nums) {
        int sum = nums[0];
        int bestSum = sum;
        for(int i = 1; i < nums.Length; i++){
            // считаем сумму. Возможно она новый макс?
            sum = sum + nums[i];
            if(sum > bestSum){
                // новая сумма больше старой суммы. Мы точно обновляем новую bestSum
                bestSum = sum;
            }
            // но может же такое быть что само по себе число текущее и так огромное и может оно само выгоднее текущего интервала который мы тянем? (сброс интервала) Проверим:
            if(nums[i] > sum){
                sum = nums[i];
            }
            bestSum = Math.Max(sum, bestSum);
        }
        return bestSum;
    }
}