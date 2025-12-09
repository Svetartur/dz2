using System;
using System.Collections.Generic;
using System.Text;

namespace dz2
{
    internal class TemperatureArray
    {
        int[] Temp = new int[6];

        public TemperatureArray(int[] temp)
        {
            this.Temp = temp;
        }

        public void Proverka()
        {
            foreach (int i in Temp)
            {
                Console.WriteLine(i);
            }
        }
        public void SetTemp()
        {
            foreach(int i in Temp)
            {
                Temp[i] = Convert.ToInt32(Console.ReadLine());
            }
        }
        public int Sredne()
        {
            int plus = 0;
            foreach(int i in Temp)
            {
                Temp[i] += plus;
            }
            return plus/7   ;
        }
    }
}
