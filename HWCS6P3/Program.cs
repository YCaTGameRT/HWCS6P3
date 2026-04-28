using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS6P3 {
    class Program {
        static void Main(string[] args) {
            StandartClient stan = new StandartClient();
            stan.FullName = "Якой Клиентович Стандартов";
            stan.Hours = 1242;
            VIPClient vip = new VIPClient();
            vip.FullName = "Новенко Випов Клеенто";
            vip.Hours = 500;
            stan.Print();
            Console.Write($"{stan.TotalCost()}\n");
            vip.Print();
            Console.Write($"{vip.TotalCost()}\n");

            Console.ReadKey();
        }
    }
}
