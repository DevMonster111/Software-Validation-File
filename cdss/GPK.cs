using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cdss
{
    public class GPK
    {
        public static string toHex(string inp)
        {
            string outp = string.Empty;
            char[] value = inp.ToCharArray();
            foreach (char L in value)
            {
                int V = Convert.ToInt32(L);
                outp += string.Format("$c*0%r#e456]7{0:X}kdjdh$8%hfkh&hw[hf*+()", V);
            }
            return outp;
        }
    }
}
