using Calculator.Services.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator.Services
{
    public class TrigonometricServices : ITrigonometricServices
    {
        public double ConvertToRad(double angleInDegrees)   
        {
            return angleInDegrees * (Math.PI / 180.0);
        }

        public double ToSin(double angle)
        {
            double angleInRad = ConvertToRad(angle);            
            return Math.Sin(angleInRad);
        }

        public double ToCos(double angle)   
        {
            double angleInRad = ConvertToRad(angle);
            return Math.Cos(angleInRad);    
        }

        public double ToTan(double angle)
        {
            double angleInRad = ConvertToRad(angle);
            return Math.Tan(angleInRad);    
        }

        public double ToCosec(double angle)
        {
            double angleInRad = ConvertToRad(angle);
            return (1 / Math.Sin(angleInRad));
        }

        public double ToSec(double angle)
        {
            double angleInRad = ConvertToRad(angle);
            return (1 / Math.Cos(angleInRad));  
        }

        public double ToCot(double angle)
        {
            double angleInRad = ConvertToRad(angle);
            return (1 / Math.Tan(angleInRad));
        }

        public double ToSinh(double angle)
        {
            return Math.Sinh(angle);
        }

        public double ToCosh(double angle)
        {
            return Math.Cosh(angle);
        }

        public double ToTanh(double angle)
        {
            return Math.Tanh(angle);
        }

        public double ToCosech(double angle)
        {
            return (1 / Math.Sinh(angle));
        }

        public double ToSech(double angle)
        {
            return (1 / Math.Cosh(angle));
        }

        public double ToCoth(double angle)
        {
            return (1 / Math.Tanh(angle));
        }
    }
}
