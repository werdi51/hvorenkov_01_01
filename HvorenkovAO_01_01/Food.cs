using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HvorenkovAO_01_01
{
    public class Food
    {
        //поле имени
        public string name { get; set; }
        //поле белков
        public double belki { get; set; }
        //поле углеводов
        public double ugl { get; set; }

        //конструктор класса
        public Food(string PName, double Belki, double Ugl)
        {
            name = PName;
            belki = Belki;
            ugl = Ugl;
        }
        //метод считающий Q
        public virtual double CalculateQ()
        {
            return ugl * 8 + belki * 5;
        }
        //метод считающий информацию
        public virtual string GetInfo()
        {
            return $"продукт {name}  белки: {belki} углеводы {ugl} Q {CalculateQ()}";
        }
    }
}
