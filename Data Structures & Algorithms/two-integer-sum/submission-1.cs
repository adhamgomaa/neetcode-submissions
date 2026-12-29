public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int len = nums.Length;
        if(len == 2)
            return [0, 1];
        Dictionary<int, int> map = new Dictionary<int, int>();

        for (int i = 0; i < len; i++)
        {
            var diff = target - nums[i];
            if (map.ContainsKey(diff))
            {
                return [map[diff], i];
            }
            map[nums[i]] = i;
        }
        return null;
    }
}
