using Calculator.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Calculator.Tests
{
    public class ArithmeticServices_Tests
    {
        ArithmeticServices arithmeticServices = new ArithmeticServices();

        [Fact]
        public void GIVEN_Two_Numbers_WHEN_They_Are_Added_THEN_Should_Return_Sum()
        {
            double result = arithmeticServices.Add(2, 5);
            Assert.Equal(7, result);
        }

        [Fact]
        public void GIVEN_Two_Numbers_WHEN_They_Are_Subtracted_THEN_Should_Return_Difference()
        {
            double result = arithmeticServices.Subtract(5, 2);
            Assert.Equal(3, result);
        }

        [Fact]
        public void GIVEN_Two_Numbers_WHEN_They_Are_Multiplied_THEN_Should_Return_Product()
        {
            double result = arithmeticServices.Multiply(2, 5);
            Assert.Equal(10, result);
        }

        [Fact]
        public void GIVEN_Two_Numbers_WHEN_They_Are_Divided_THEN_Should_Return_Quotient()
        {
            double result = arithmeticServices.Divide(10, 2);
            Assert.Equal(5, result);
        }

    }
}
