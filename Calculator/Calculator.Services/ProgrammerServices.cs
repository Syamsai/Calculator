using Calculator.Services.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Calculator.Services
{
    public class ProgrammerServices : IProgrammerServices
    {
        public double ConvertToBinary(double number)    
        {
            return Convert.ToDouble(Convert.ToString(Convert.ToInt32(number), 2));
        }

        public double ConvertToOcta(double number)
        {
            return Convert.ToDouble(Convert.ToString(Convert.ToInt32(number), 8));
        }

        public string ConvertToHexa(string number)  
        {
            return Convert.ToString(Convert.ToInt32(number), 16);
        }

        public double AND(double num1, double num2) 
        {
            return Convert.ToDouble(Convert.ToInt32(num1) & Convert.ToInt32(num2));
        }

        public double OR(double num1, double num2)
        {
            return Convert.ToDouble(Convert.ToInt32(num1) | Convert.ToInt32(num2));
        }

        public double XOR(double num1, double num2)
        {
            return Convert.ToDouble(Convert.ToInt32(num1) ^ Convert.ToInt32(num2));
        }

        public double NOT(double num)
        {
            return Convert.ToDouble(~Convert.ToInt32(num));
        }

        public int ConvertFromHexaToDecimal(string num)
        {
            int decValue = int.Parse(num, System.Globalization.NumberStyles.HexNumber);
            return decValue;
        }

        public string ConvertFromOctaToDecimal(string num) 
        {
            return Convert.ToString(Convert.ToInt32(num, 8), 10);
        }

        public string ConvertFromBinaryToDecimal(string num)    
        {
            return Convert.ToString(Convert.ToInt32(num, 2), 10);
        }

        public string ConvertFromHexaToBinary(string num)
        {
            return Convert.ToString(Convert.ToInt32(num, 16), 2);
        }

        public string ConvertFromOctalToBinary(string num)  
        {
            return Convert.ToString(Convert.ToInt32(num, 8), 2);
        }

        public double LeftShift(double num, double CountOfShiftBits)    
        {
            return Convert.ToDouble(Convert.ToInt32(num) << Convert.ToInt32(CountOfShiftBits));
        }

        public double RightShift(double num, double CountOfShiftBits)
        {
            return Convert.ToDouble(Convert.ToInt32(num) >> Convert.ToInt32(CountOfShiftBits));
        }

        public double NOR(double num1, double num2)
        {
            return NOT(OR(num1, num2));
        }

        public double NAND(double num1, double num2)
        {
            return NOT(AND(num1, num2));
        }

        public int OnesCompliment(int num)
        {
            int number_of_bits = (int)(Math.Floor(Math.Log(num) / Math.Log(2))) + 1;
            return ((1 << number_of_bits) - 1) ^ num;
        }

        public int TwosCompliment(int num)    
        {
            return OnesCompliment(num) + 1;
        }

        #region HexaDecimal Conversion

        public string ANDforHexaDecimal(string num1,string num2)    
        {
            var deci1 = ConvertFromHexaToDecimal(num1);
            var deci2 = ConvertFromHexaToDecimal(num2);

            var result = AND(deci1, deci2).ToString();

            var finalresult = ConvertToHexa(result);
            return finalresult;
        }

        public string ORforHexaDecimal(string num1, string num2)    
        {
            var deci1 = ConvertFromHexaToDecimal(num1);
            var deci2 = ConvertFromHexaToDecimal(num2);

            var result = OR(deci1, deci2).ToString();

            var finalresult = ConvertToHexa(result);
            return finalresult;
        }

        public string NOTforHexaDecimal(string num1)    
        {
            var deci1 = ConvertFromHexaToDecimal(num1);

            var result = NOT(deci1).ToString();

            var finalresult = ConvertToHexa(result);
            return finalresult;
        }

        public string NORforHexaDecimal(string num1, string num2)       
        {
            var deci1 = ConvertFromHexaToDecimal(num1);
            var deci2 = ConvertFromHexaToDecimal(num2);

            var result = OR(deci1, deci2).ToString();

            var finalresult = ConvertToHexa(result);
            return finalresult;
        }

        public string XORforHexaDecimal(string num1, string num2)   
        {
            var deci1 = ConvertFromHexaToDecimal(num1);
            var deci2 = ConvertFromHexaToDecimal(num2);

            var result = XOR(deci1, deci2).ToString();

            var finalresult = ConvertToHexa(result);
            return finalresult;
        }

        public string NANDforHexaDecimal(string num1, string num2)  
        {
            var deci1 = ConvertFromHexaToDecimal(num1);
            var deci2 = ConvertFromHexaToDecimal(num2);

            var result = NAND(deci1, deci2).ToString();

            var finalresult = ConvertToHexa(result);
            return finalresult;
        }

        public string OnesComplimentforHexaDecimal(string num1)    
        {
            var deci1 = ConvertFromHexaToDecimal(num1);

            var result = OnesCompliment(deci1).ToString();

            var finalresult = ConvertToHexa(result);
            return finalresult;
        }

        public string TwosComplimentforHexaDecimal(string num1) 
        {
            var deci1 = ConvertFromHexaToDecimal(num1);

            var result = TwosCompliment(deci1).ToString();

            var finalresult = ConvertToHexa(result);
            return finalresult;
        }

        public string LeftShiftforHexaDecimal(string num1, string num2)     
        {
            var deci1 = ConvertFromHexaToDecimal(num1);
            var deci2 = ConvertFromHexaToDecimal(num2);

            var result = LeftShift(deci1, deci2).ToString();

            var finalresult = ConvertToHexa(result);
            return finalresult;
        }

        public string RightShiftforHexaDecimal(string num1, string num2)    
        {
            var deci1 = ConvertFromHexaToDecimal(num1);
            var deci2 = ConvertFromHexaToDecimal(num2);

            var result = RightShift(deci1, deci2).ToString();   

            var finalresult = ConvertToHexa(result);
            return finalresult;
        }
       
        #endregion HexaDecimal Conversion

        #region Octal Conversion

        public double ANDforOctal(string num1, string num2) 
        {
            var deci1 = ConvertFromOctaToDecimal(num1);
            var deci2 = ConvertFromOctaToDecimal(num2);

            var result = AND(Convert.ToDouble(deci1), Convert.ToDouble(deci2));

            var finalresult = ConvertToOcta(result);
            return finalresult;
        }

        public double ORforOctal(string num1, string num2)  
        {
            var deci1 = ConvertFromOctaToDecimal(num1);
            var deci2 = ConvertFromOctaToDecimal(num2);

            var result = OR(Convert.ToDouble(deci1), Convert.ToDouble(deci2));  

            var finalresult = ConvertToOcta(result);
            return finalresult;
        }

        public double NOTforOctal(string num1) 
        {
            var deci1 = ConvertFromOctaToDecimal(num1);

            var result = NOT(Convert.ToDouble(deci1)); 

            var finalresult = ConvertToOcta(result);
            return finalresult;
        }

        public double NORforOctal(string num1, string num2) 
        {
            var deci1 = ConvertFromOctaToDecimal(num1);
            var deci2 = ConvertFromOctaToDecimal(num2);

            var result = NOR(Convert.ToDouble(deci1), Convert.ToDouble(deci2));

            var finalresult = ConvertToOcta(result);
            return finalresult;
        }

        public double XORforOctal(string num1, string num2)
        {
            var deci1 = ConvertFromOctaToDecimal(num1);
            var deci2 = ConvertFromOctaToDecimal(num2);

            var result = XOR(Convert.ToDouble(deci1), Convert.ToDouble(deci2));

            var finalresult = ConvertToOcta(result);
            return finalresult;
        }

        public double NANDforOctal(string num1, string num2)    
        {
            var deci1 = ConvertFromOctaToDecimal(num1);
            var deci2 = ConvertFromOctaToDecimal(num2);

            var result = NAND(Convert.ToDouble(deci1), Convert.ToDouble(deci2));    

            var finalresult = ConvertToOcta(result);
            return finalresult;
        }

        public double OnesComplimentforOctal(string num1)   
        {
            var deci1 = ConvertFromOctaToDecimal(num1);

            var result = OnesCompliment(Convert.ToInt32(deci1));   

            var finalresult = ConvertToOcta(result);
            return finalresult;
        }

        public double TwosComplimentforOctal(string num1)
        {
            var deci1 = ConvertFromOctaToDecimal(num1);

            var result = TwosCompliment(Convert.ToInt32(deci1));

            var finalresult = ConvertToOcta(result);
            return finalresult;
        }

        public double LeftShiftforOctal(string num1, string num2)   
        {
            var deci1 = ConvertFromOctaToDecimal(num1);
            var deci2 = ConvertFromOctaToDecimal(num2);

            var result = LeftShift(Convert.ToDouble(deci1), Convert.ToDouble(deci2));   

            var finalresult = ConvertToOcta(result);
            return finalresult;
        }

        public double RightShiftforOctal(string num1, string num2)  
        {
            var deci1 = ConvertFromOctaToDecimal(num1);
            var deci2 = ConvertFromOctaToDecimal(num2);

            var result = RightShift(Convert.ToDouble(deci1), Convert.ToDouble(deci2));  

            var finalresult = ConvertToOcta(result);
            return finalresult;
        }


        #endregion Octal Conversion

        #region Binary Conversion

        public double ANDforBinary(string num1, string num2)    
        {
            var deci1 = ConvertFromBinaryToDecimal(num1);   
            var deci2 = ConvertFromBinaryToDecimal(num2);

            var result = AND(Convert.ToDouble(deci1), Convert.ToDouble(deci2));  

            var finalresult = ConvertToBinary(result);  
            return finalresult;
        }

        public double ORforBinary(string num1, string num2)
        {
            var deci1 = ConvertFromBinaryToDecimal(num1);
            var deci2 = ConvertFromBinaryToDecimal(num2);

            var result = OR(Convert.ToDouble(deci1), Convert.ToDouble(deci2));  

            var finalresult = ConvertToBinary(result);
            return finalresult;
        }

        public double NOTforBinary(string num1)    
        {
            var deci1 = ConvertFromBinaryToDecimal(num1);

            var result = NOT(Convert.ToDouble(num1)); 

            var finalresult = ConvertToBinary(result);
            return result;
        }

        public double NORforBinary(string num1, string num2)    
        {
            var deci1 = ConvertFromBinaryToDecimal(num1);
            var deci2 = ConvertFromBinaryToDecimal(num2);

            var result = NOR(Convert.ToDouble(deci1), Convert.ToDouble(deci2)); 

            var finalresult = ConvertToBinary(result);
            return finalresult;
        }

        public double XORforBinary(string num1, string num2)    
        {
            var deci1 = ConvertFromBinaryToDecimal(num1);
            var deci2 = ConvertFromBinaryToDecimal(num2);

            var result = XOR(Convert.ToDouble(deci1), Convert.ToDouble(deci2)); 

            var finalresult = ConvertToBinary(result);
            return finalresult;
        }

        public double NANDforBinary(string num1, string num2)
        {
            var deci1 = ConvertFromBinaryToDecimal(num1);
            var deci2 = ConvertFromBinaryToDecimal(num2);

            var result = NAND(Convert.ToDouble(deci1), Convert.ToDouble(deci2));    

            var finalresult = ConvertToBinary(result);
            return finalresult;
        }
            
        public double OnesComplimentforBinary(string num1)
        {
            var deci1 = ConvertFromBinaryToDecimal(num1);

            var result = OnesCompliment(Convert.ToInt32(deci1));   

            var finalresult = ConvertToBinary(result);
            return finalresult;
        }

        public double TwosComplimentforBinary(string num1)
        {
            var deci1 = ConvertFromBinaryToDecimal(num1);

            var result = TwosCompliment(Convert.ToInt32(deci1));

            var finalresult = ConvertToBinary(result);
            return finalresult;
        }

        public double LeftShiftforBinary(string num1, string num2)
        {
            var deci1 = ConvertFromBinaryToDecimal(num1);
            var deci2 = ConvertFromBinaryToDecimal(num2);

            var result = LeftShift(Convert.ToDouble(deci1), Convert.ToDouble(deci2));

            var finalresult = ConvertToBinary(result);
            return finalresult;
        }

        public double RightShiftforBinary(string num1, string num2) 
        {
            var deci1 = ConvertFromBinaryToDecimal(num1);
            var deci2 = ConvertFromBinaryToDecimal(num2);

            var result = RightShift(Convert.ToDouble(deci1), Convert.ToDouble(deci2));  

            var finalresult = ConvertToBinary(result);
            return finalresult;
        }


        #endregion Binary Conversion
    }
}
