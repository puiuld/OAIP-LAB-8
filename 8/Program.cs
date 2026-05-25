using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8
{
    class Apartment
    {
        protected double pricePerMeter;
        protected double area;

        public Apartment(double pricePerMeter, double area)
        {
            this.pricePerMeter = pricePerMeter;
            this.area = area;
        }

        public virtual double GetCost()
        {
            return pricePerMeter * area;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine("Квартира");
            Console.WriteLine($"Цена за 1 м²: {pricePerMeter}");
            Console.WriteLine($"Площадь: {area}");
            Console.WriteLine($"Стоимость: {GetCost()}");
        }
    }

    class CenterApartment : Apartment
    {
        private string district;

        public CenterApartment(double pricePerMeter,
                               double area,
                               string district)
            : base(pricePerMeter, area)
        {
            this.district = district;
        }
        public override double GetCost()
        {
            double baseCost = base.GetCost();
            return baseCost + baseCost * 0.1;
        }
        public override void ShowInfo()
        {
            Console.WriteLine("\nКвартира в центре");
            Console.WriteLine($"Район: {district}");
            Console.WriteLine($"Цена за 1 м²: {pricePerMeter}");
            Console.WriteLine($"Площадь: {area}");
            Console.WriteLine($"Стоимость: {GetCost()}");
        }
    }

    class Program
    {
        static void Main()
        {
            Apartment a1 = new Apartment(1200, 50);

            CenterApartment a2 =
                new CenterApartment(1500, 70, "Центральный");
            a1.ShowInfo();
            a2.ShowInfo();
            Console.ReadLine();
        }
    }

}
