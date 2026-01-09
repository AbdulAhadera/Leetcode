using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leetcode
{
    public class AternatelyMergeStrings
    {
        public string word1;
        public string word2;
        public AternatelyMergeStrings(string word1, string word2)
        {
            this.word1 = word1;
            this.word2 = word2;
        }
        public string DisplayMergeAlternately()
        {
            string merge = "";

            for (int i = 0; i < Math.Max(word1.Length, word2.Length); i++)
            {
                if (i < word1.Length) merge += word1[i];
                if (i < word2.Length) merge += word2[i];
            }

            return merge;
        }
    }
}
