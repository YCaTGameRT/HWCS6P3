using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS6P3 {
    class VIPClient : IClientAntiCafe, IConsoleOut {
        private static double _hourCost = 150;
        private string _fullName;
        private int _hours;

        public string FullName {
            set {
                _fullName = value;
            }
            get {
                return _fullName;
            }
        }
        public int Hours {
            set {
                _hours = value;
            }
            get {
                return _hours;
            }
        }

        public double TotalCost() {
            return _hours * _hourCost + (_hours * _hourCost * 5 / 100);
        }

        public void Print() {
            Console.Write($"ФИО: {FullName}\nКолличество часов: {Hours}\nСтоимость сача: {_hourCost}\n");
        }
    }
}
