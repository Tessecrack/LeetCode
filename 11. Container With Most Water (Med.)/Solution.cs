using System.Diagnostics;

var sol = new Solution();

Debug.Assert(sol.MaxArea(new int[] { 1, 8, 6, 2, 5, 4, 8, 3, 7 }) == 49);
Debug.Assert(sol.MaxArea(new int[] { 1, 1 }) == 1);

Console.WriteLine("Done!");

public class Solution {
    public int MaxArea(int[] height) {
        int maxArea = 0;
        
        int left = 0;
        int right = height.Length - 1;

        while (left < right)
        {
            int currentLength = right - left;

            int currentHeight = Math.Min(height[left], height[right]);

            maxArea = Math.Max(maxArea, currentHeight * currentLength);

            if (height[left] < height[right])
            {
                left++;
            }
            else
            {
                right--;
            }
        }

        return maxArea;
    }
}