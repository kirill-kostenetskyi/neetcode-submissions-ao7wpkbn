public class Solution {
    public int CanCompleteCircuit(int[] gas, int[] cost) {
        if(gas.Sum() - cost.Sum() < 0){
            return -1;
        }
        var currentDiff = 0;
        var lowestDiff = currentDiff;
        var lowestDiffIndex = -1;
        for(int i = 0; i < gas.Length; i++){
            var diff = gas[i] - cost[i];
            currentDiff += diff;
            if(currentDiff < lowestDiff){
                lowestDiff = currentDiff;
                lowestDiffIndex = i;
            }
        }
        var answerIndex = lowestDiffIndex + 1;
        if(answerIndex == gas.Length){
            answerIndex = 0;
        }
        return answerIndex;
    }
}