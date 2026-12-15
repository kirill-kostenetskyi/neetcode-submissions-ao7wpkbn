public class Solution {
    public int MaxCoins(int[] nums) {
        var minIndex = 0;
        var maxIndex = nums.Length - 1;
        var cache = new Dictionary<(int, int), int>();

        return DFS(minIndex, maxIndex);

        int DFS(int left, int right) {
            if (cache.TryGetValue((left, right), out var ex)) {
                return ex;
            }

            var bestRes = 0;

            for (int i = left; i <= right; i++) {
                var leftSubProblem = DFS(left, i - 1);
                var rightSubProblem = DFS(i + 1, right);

                var leftBalloon = left > minIndex ? nums[left - 1] : 1;
                var rightBalloon = right < maxIndex ? nums[right + 1] : 1;

                var coins = leftBalloon * rightBalloon * nums[i];
                var res = leftSubProblem + rightSubProblem + coins;

                bestRes = Math.Max(bestRes, res);
            }

            cache[(left, right)] = bestRes;
            return bestRes;
        }
    }
}