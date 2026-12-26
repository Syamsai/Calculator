using Calculator.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Calculator.Tests
{
    public class TrigonometricServices_Tests
    {
        TrigonometricServices trigonometricServices = new TrigonometricServices();

        [Fact]
        public void GIVEN_An_Angle_In_Degrees_WHEN_Converted_To_Rad_THEN_Should_Return_Rad()    
        {
            double angleinRad = trigonometricServices.ConvertToRad(60);

            Assert.Equal(1.0471975511965976, angleinRad);
        }

        [Fact]
        public void GIVEN_An_Angle_In_Rad_WHEN_Sin_Function_Is_Applied_THEN_Should_Compute_Sine()
        {
            double result = trigonometricServices.ToSin(30);

            Assert.Equal(Math.Round(0.49999999999999994, 4), Math.Round(result, 4));
        }

        [Fact]
        public void GIVEN_An_Angle_In_Rad_WHEN_Cos_Function_Is_Applied_THEN_Should_Compute_Cosine()
        {
            double result = trigonometricServices.ToCos(30);        

            Assert.Equal(Math.Round(0.86602540378, 4), Math.Round(result, 4));
        }

        [Fact]
        public void GIVEN_An_Angle_In_Rad_WHEN_Tan_Function_Is_Applied_THEN_Should_Compute_Tangent()    
        {
            double result = trigonometricServices.ToTan(30);

            Assert.Equal(Math.Round(0.57735026919, 4), Math.Round(result, 4));
        }

        [Fact]
        public void GIVEN_An_Angle_In_Rad_WHEN_Cosec_Function_Is_Applied_THEN_Should_Compute_Cosecant()     
        {
            double result = trigonometricServices.ToCosec(30);  

            Assert.Equal(Math.Round(2.0000000000000004, 4), Math.Round(result, 4));
        }

        [Fact]
        public void GIVEN_An_Angle_In_Rad_WHEN_Sec_Function_Is_Applied_THEN_Should_Compute_Secant() 
        {
            double result = trigonometricServices.ToSec(30);    

            Assert.Equal(Math.Round(1.1547005383792515, 4), Math.Round(result, 4));
        }

        [Fact]
        public void GIVEN_An_Angle_In_Rad_WHEN_Cot_Function_Is_Applied_THEN_Should_Compute_Cot_Function()       
        {
            double result = trigonometricServices.ToCot(30);

            Assert.Equal(Math.Round(1.7320508075688774, 4), Math.Round(result, 4));
        }

        [Fact]
        public void GIVEN_An_Angle_In_Rad_WHEN_Sinh_Function_Is_Applied_THEN_Should_Compute_Sinh_Function() 
        {
            double result = trigonometricServices.ToSinh(1);   

            Assert.Equal(Math.Round(1.1752011936438014, 4), Math.Round(result, 4));
        }

        [Fact]
        public void GIVEN_An_Angle_In_Rad_WHEN_Cosh_Function_Is_Applied_THEN_Should_Compute_Cosh_Function() 
        {
            double result = trigonometricServices.ToCosh(1);   

            Assert.Equal(Math.Round(1.5430806348152437, 4), Math.Round(result, 4));
        }

        [Fact]
        public void GIVEN_An_Angle_In_Rad_WHEN_Tanh_Function_Is_Applied_THEN_Should_Compute_Tanh_Function() 
        {
            double result = trigonometricServices.ToTanh(30);   

            Assert.Equal(1, result);
        }

        [Fact]
        public void GIVEN_An_Angle_In_Rad_WHEN_Cosech_Function_Is_Applied_THEN_Should_Compute_Cosech_Function() 
        {
            double result = trigonometricServices.ToCosech(1); 

            Assert.Equal(Math.Round(0.85091812823932156, 4), Math.Round(result, 4));
        }

        [Fact]
        public void GIVEN_An_Angle_In_Rad_WHEN_Sech_Function_Is_Applied_THEN_Should_Compute_Sech_Function() 
        {
            double result = trigonometricServices.ToSech(1);   

            Assert.Equal(Math.Round(0.64805427366388546, 4), Math.Round(result, 4));
        }

        [Fact]
        public void GIVEN_An_Angle_In_Rad_WHEN_Coth_Function_Is_Applied_THEN_Should_Compute_Coth_Function()
        {
            double result = trigonometricServices.ToCoth(30);   

            Assert.Equal(1, result);
        }
    }
}
