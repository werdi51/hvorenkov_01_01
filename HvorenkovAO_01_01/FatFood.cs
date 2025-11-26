using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HvorenkovAO_01_01
{//потомочный класс
    public class FatFood : Food
    {
        //поля жира
        public double Fat { get; set; }
        //конструктор потомочного класса
        public FatFood(string Pname, double belki,double ugl, double fat):base(Pname, belki, ugl)
        {
            Fat = fat;
        }
        //обращение к абстркатому методу
        public override double CalculateQ()
        {
            double Q = base.CalculateQ();

            if (Fat >= 0 && Fat <= 20)
            {
                return Q * 1.2 + Fat * 9;
            }
            else if (Fat >= 20)
            {
                return Q * 1.5 + Fat * 10;
            }
            else
            {
                return 0;
            }
        }
        //обращение к абстрактному методу
        public override string GetInfo()
        {
            return $"продукт {name}  белки: {belki} углеводы {ugl} Жир:{Fat} Q {CalculateQ()}";
        }

    }
}
