using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator.Services.Core
{
    public interface IProgrammerServices
    {
        double ConvertToBinary(double number);

        double ConvertToOcta(double number);

        string ConvertToHexa(string number);

        int ConvertFromHexaToDecimal(string number);

        string ConvertFromHexaToBinary(string num);

        string ConvertFromOctalToBinary(string num);

        string ConvertFromOctaToDecimal(string num);

        string ConvertFromBinaryToDecimal(string num);

        double AND(double num1, double num2);

        double OR(double num1, double num2);

        double XOR(double num1, double num2);

        double NOT(double num);

        double LeftShift(double num, double CountOfShiftBits);

        double RightShift(double num, double CountOfShiftBits);

        double NOR(double num1, double num2);

        double NAND(double num1, double num2);

        int OnesCompliment(int num);

        int TwosCompliment(int num);

        #region HexaDecimal Conversion

        string ANDforHexaDecimal(string num1, string num2);

        string ORforHexaDecimal(string num1, string num2);

        string NOTforHexaDecimal(string num1);

        string NORforHexaDecimal(string num1, string num2);


        string XORforHexaDecimal(string num1, string num2);


        string NANDforHexaDecimal(string num1, string num2);


        string OnesComplimentforHexaDecimal(string num1);


        string TwosComplimentforHexaDecimal(string num1);


        string LeftShiftforHexaDecimal(string num1, string num2);


        string RightShiftforHexaDecimal(string num1, string num2);

        #endregion HexaDecimal Conversion

        #region Octal Conversion

        double ANDforOctal(string num1, string num2);


        double ORforOctal(string num1, string num2);


        double NOTforOctal(string num1);


        double NORforOctal(string num1, string num2);


        double XORforOctal(string num1, string num2);


        double NANDforOctal(string num1, string num2);


        double OnesComplimentforOctal(string num1);


        double TwosComplimentforOctal(string num1);


        double LeftShiftforOctal(string num1, string num2);


        double RightShiftforOctal(string num1, string num2);



        #endregion Octal Conversion

        #region Binary Conversion

         double ANDforBinary(string num1, string num2);


        double ORforBinary(string num1, string num2);


        double NOTforBinary(string num1);


        double NORforBinary(string num1, string num2);


        double XORforBinary(string num1, string num2);


        double NANDforBinary(string num1, string num2);


        double OnesComplimentforBinary(string num1);


        double TwosComplimentforBinary(string num1);


        double LeftShiftforBinary(string num1, string num2);


        double RightShiftforBinary(string num1, string num2);

        #endregion Binary Conversion
    }
}
