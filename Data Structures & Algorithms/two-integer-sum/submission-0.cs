public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int len = nums.Length;
        if(len == 2)
            return [0, 1];
        int complement = target - nums[0];
        int index = 0;
        for(int i = 1; i < len - 1; i++)
        {
            for(int j = i; j < len; j++)
            {
                if(nums[j] == complement)
                    return [index, j];
            }
            complement = target - nums[i];
            index++;
        }
        return [index, len - 1];
    }
}
