using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    public static class State
    {
        public static bool ClearOutputOnNextEntry { get; set; }     

        public static double Accumulator { get; set; }  

        public static string CurrentFunction { get; set; }  

        public static string CurrentNumberSystem { get; set; }    
    }
}
