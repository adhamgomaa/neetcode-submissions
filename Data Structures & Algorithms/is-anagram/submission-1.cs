public class Solution {
    public bool IsAnagram(string s, string t) {
        Dictionary<char, int> map = new Dictionary<char, int>();
        foreach(char c in s)
        {
            if (map.ContainsKey(c))
            {
                map[c]++;
            }
            else
            {
                map[c] = 1;
            }
        }
        foreach(char c in t)
        {
            if (map.ContainsKey(c))
            {
                map[c]--;
            }
            else
            {
                return false;
            }
        }
        foreach(var kvp in map)
        {
            if (kvp.Value != 0)
            {
                return false;
            }
        }
        return true;
    }
}
