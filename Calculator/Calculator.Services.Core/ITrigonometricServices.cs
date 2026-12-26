using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator.Services.Core
{
    public interface ITrigonometricServices
    {
        double ConvertToRad(double angleInDegrees);

        double ToSin(double angle);

        double ToCos(double angle);

        double ToTan(double angle);

        double ToCosec(double angle);

        double ToSec(double angle);

        double ToCot(double angle); 

        double ToSinh(double angle);

        double ToCosh(double angle);

        double ToTanh(double angle);

        double ToCosech(double angle);

        double ToSech(double angle);

        double ToCoth(double angle);    
    }
}
