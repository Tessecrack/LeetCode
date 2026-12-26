using System.Diagnostics;

var sol = new Solution();

Debug.Assert(sol.IsMatch("aa", "a") == false);
Debug.Assert(sol.IsMatch("aa", "a*") == true);
Debug.Assert(sol.IsMatch("aa", ".*") == true);
Debug.Assert(sol.IsMatch("aab", "c*a*b") == true);
Debug.Assert(sol.IsMatch("mississippi", "mis*is*ip*.") == true);
Debug.Assert(sol.IsMatch("abcd", "d*") == false);
Debug.Assert(sol.IsMatch("ab", ".*c") == false);
Debug.Assert(sol.IsMatch("aaa", "a*a") == true);
Debug.Assert(sol.IsMatch("aaa", "ab*a*c*a") == true);
Debug.Assert(sol.IsMatch("aaa", "aaaa") == false);
Debug.Assert(sol.IsMatch("a", "ab*") == true);
Debug.Assert(sol.IsMatch("a", "ab*a") == false);


Console.WriteLine("Done");

public class Solution
{
    public bool IsMatch(string s, string p)
    {
        var strLength = s.Length;
        var patternLength = p.Length;

        var matrix = new bool[strLength + 1, patternLength + 1];

        matrix[0, 0] = true;

        for (int j = 2; j <= patternLength; ++j)
        {
            if (p[j - 1] == '*')
            {
                matrix[0, j] = matrix[0, j - 2];
            }
        }
        for (int i = 1; i <= strLength; ++i)
        {
            for (int j = 1; j <= patternLength; ++j)
            {
                var currentCharPattern = p[j - 1];
                var currentCharStr = s[i - 1];

                if (currentCharPattern == '*')
                {
                    var prev = p[j - 2];

                    matrix[i, j] = matrix[i, j - 2] 
                        || ((prev == currentCharStr || prev == '.') && matrix[i - 1, j]);
                }
                else if (currentCharPattern == currentCharStr || currentCharPattern == '.')
                {
                    matrix[i, j] = matrix[i - 1, j - 1];
                }
            }
        }
        return matrix[strLength, patternLength];
    }
}