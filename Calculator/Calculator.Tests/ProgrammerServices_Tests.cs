using Calculator.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Calculator.Tests
{
    public class ProgrammerServices_Tests
    {
        ProgrammerServices programmerServices = new ProgrammerServices();

        [Fact]
        public void GIVEN_A_Number_In_Decimal_WHEN_Converted_To_Binary_THEN_Should_Compute_Binary()     
        {
            double result = programmerServices.ConvertToBinary(8);  

            Assert.Equal(1000, result); 
        }

        [Fact]
        public void GIVEN_A_Number_In_Decimal_WHEN_Converted_To_Octa_THEN_Should_Compute_Octa()     
        {
            double result = programmerServices.ConvertToOcta(8);

            Assert.Equal(10, result);
        }

        [Fact]
        public void GIVEN_A_Number_In_Decimal_WHEN_Converted_To_Hexa_THEN_Should_Compute_Hexa()     
        {
            string result = programmerServices.ConvertToHexa("12");

            Assert.Equal("c", result);
        }

        [Fact]
        public void GIVEN_A_Number_In_HexaDecimal_WHEN_Converted_To_Decimal_THEN_Should_Compute_Decimal()   
        {
            int result = programmerServices.ConvertFromHexaToDecimal("A");  

            Assert.Equal(10, result);
        }

        [Fact]
        public void GIVEN_A_Number_In_HexaDecimal_WHEN_Converted_To_Binary_THEN_Should_Compute_Binary() 
        {
            string result = programmerServices.ConvertFromHexaToBinary("A");

            Assert.Equal("1010", result);
        }

        [Fact]
        public void GIVEN_A_Number_In_Octal_WHEN_Converted_To_Binary_THEN_Should_Compute_Binary()   
        {
            string result = programmerServices.ConvertFromOctalToBinary("377");   

            Assert.Equal("11111111", result);
        }


        [Fact]
        public void GIVEN_Two_Numbers_WHEN_AND_Operator_Is_Applied_THEN_Should_Compute_AND()        
        {
            double result = programmerServices.AND(14, 11); 

            Assert.Equal(10, result);
        }

        [Fact]
        public void GIVEN_Two_Numbers_WHEN_OR_Operator_Is_Applied_THEN_Should_Compute_OR()  
        {
            double result = programmerServices.OR(14, 11);

            Assert.Equal(15, result);
        }

        [Fact]
        public void GIVEN_A_Number_WHEN_NOT_Operator_Is_Applied_THEN_Should_Compute_NOT()           
        {
            double result = programmerServices.NOT(26);

            Assert.Equal(-27, result);
        }

        [Fact]
        public void GIVEN_Two_Numbers_WHEN_XOR_Operator_Is_Applied_THEN_Should_Compute_XOR()        
        {
            double result = programmerServices.XOR(14, 11);

            Assert.Equal(5, result);
        }

        [Fact]
        public void GIVEN_Two_Numbers_WHEN_NOR_Operator_Is_Applied_THEN_Should_Compute_NOR()        
        {
            double result = programmerServices.NOR(14, 11);

            Assert.Equal(-16, result);
        }

        [Fact]
        public void GIVEN_Two_Numbers_WHEN_NAND_Operator_Is_Applied_THEN_Should_Compute_NAND()  
        {
            double result = programmerServices.NAND(14, 11);

            Assert.Equal(-11, result);
        }

        [Fact]
        public void GIVEN_Two_Numbers_WHEN_LeftShift_Operator_Is_Applied_THEN_Should_Compute_LeftShift()    
        {
            double result = programmerServices.LeftShift(60, 2);

            Assert.Equal(240, result);
        }

        [Fact]
        public void GIVEN_Two_Numbers_WHEN_RightShift_Operator_Is_Applied_THEN_Should_Compute_RightShift()  
        {
            double result = programmerServices.RightShift(60, 2);

            Assert.Equal(15, result);
        }

        [Fact]
        public void GIVEN_A_Number_WHEN_OnesCompliment_Operator_Is_Applied_THEN_Should_Compute_OnesCompliment() 
        {
            int result = programmerServices.OnesCompliment(22);

            Assert.Equal(9, result);
        }

        [Fact]
        public void GIVEN_A_Number_WHEN_TwosCompliment_Operator_Is_Applied_THEN_Should_Compute_TwosCompliment()
        {
            int result = programmerServices.TwosCompliment(22);

            Assert.Equal(10,result);
        }

        [Fact]
        public void GIVEN_A_Number_WHEN_ByteFlip_Operator_Is_Applied_THEN_Should_Compute_ByteFlip() 
        {
           
        }

    }
}
