public class Solution {
    public int CountSubstrings(string s) {
        int ans = 0, n = s.Length;
        for(int i=0; i<s.Length; i++)
        {
            int start=i, end=i;
            while(start>=0 && end<n && s[start] == s[end])
            {
                ans++;
                start--;
                end++;
            }

            start = i;
            end = i+1;
            while(start>=0 && end<n && s[start] == s[end])
            {
                ans++;
                start--;
                end++;
            }
        }

        return ans;
    }
}
