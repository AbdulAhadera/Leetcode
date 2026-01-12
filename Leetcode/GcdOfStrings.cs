using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leetcode
{
    public class GcdOfStrings
    {
        string str1;
        string str2;
        public string GCDofStrings(string str1, string str2)
        {
            if (str1 + str2 != str2 + str1) return "";

            int s1Len = str1.Length;
            int s2Len = str2.Length;

            if (s2Len == 0) return str1;
            else
            {
                while (s2Len != 0)
                {
                    int temp = s2Len;
                    s2Len = s1Len % s2Len;
                    s1Len = temp;
                }
            }
            return str1.Substring(0, s1Len);

        }
    }
}
