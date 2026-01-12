using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leetcode
{
    public class KidsWithCandies
    {
        int[] candies;
        int extraCandies;

        public KidsWithCandies(int[] candies, int extraCandies)
        {
            this.candies = candies;
            this.extraCandies = extraCandies;
        }

        public IList<bool> KidsWithMaxCandies(int[] candies, int extraCandies)
        {
            List<bool> result = new List<bool>();
            int maxCandies = candies.Max();
            for (int candy = 0; candy < candies.Length; candy++)
            {
                if (candies[candy] + extraCandies >= maxCandies) result.Add(true);
                else result.Add(false);

            }
            return result;
        }

    }
}
