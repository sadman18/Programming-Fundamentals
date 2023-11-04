namespace _14LongestCommon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Solution solution = new Solution();

            string[] strs = new string[] { "flower", "flow", "flight" };

            Console.WriteLine(solution.LongestCommonPrefix(strs));
        }

        public class Solution
        {
            public string LongestCommonPrefix(string[] strs)
            {
                for (int i = 0; i < strs.Length; i++)
                {
                    string word = strs[i];
                    for (int j = 0; j < word.length; j++)
                    {
                        word[]
                    }
                }
                return "hello";
            }
        }
    }
}