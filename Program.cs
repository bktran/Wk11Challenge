namespace Wk11Challenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Question 1
            int[] nums1 = new int[] { 2, 0, 2, 1, 1,0 };
            sortColor(nums1);

            foreach (int n in nums1)
            {

                Console.Write(n + " ");

            };
            Console.WriteLine();

            //Question 2
            string text1 = "nlaebolko";
            Console.WriteLine(NumOfBallon(text1));
        }

        //Question1
        public static void sortColor(int[] nums)
        {
            List<int> zeroes = new List<int>();
            List<int> ones = new List<int>();
            List<int> twos = new List<int>();

            foreach (int num in nums)
            {
                if (num == 0) zeroes.Add(num);
                else if (num == 1) ones.Add(num);
                else twos.Add(num);
            }
            List<int> sorted = new List<int>();
            sorted.AddRange(zeroes);
            sorted.AddRange(ones);
            sorted.AddRange(twos);
            //copy back to original array
            for (int i = 0; i < nums.Length; i++)
            {
                nums[i] = sorted[i];
            }
        }

        //Question 2
        public static int NumOfBallon(string text)
        {
            Dictionary<char, int> dict = new Dictionary<char, int>()
            {
                {'b', 0 },
                {'a', 0 },
                {'l', 0 },
                {'o', 0 },
                {'n', 0 },
            };
            foreach (char c in text)
            {
                if (c == 'b' || c == 'a' || c == 'l' || c == 'o' || c == 'n')
                {
                    dict[c]++;
                }
            }

            dict['l'] /= 2;
            dict['o'] /= 2;

            return dict.Values.Min();
        }
    }
}