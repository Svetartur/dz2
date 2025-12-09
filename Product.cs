using System;
using System.Collections.Generic;
using System.Text;

namespace dz2
{
    internal class Product
    {
        public string Name;
        public int Count;
        public double Price;

        public Product(int Count)
        {
            if (Count > 0)
                this.Count = Count;
            else
                this.Count = 0;
        }
        public static Product operator +(Product a, Product b)
        {
            return new Product(a.Count + b.Count);
        }
        public static Product operator -(Product a, Product b)
        {
            return new Product(a.Count - b.Count);
        }
        public static bool operator ==(Product a, Product b)
        {
            if (a.Count == b.Count)
            {
                return true;
            }
            else
                return false;
        }
        public static bool operator !=(Product a, Product b)
        {
            if (a.Count != b.Count)
            {
                return true;
            }
            else
                return false;
        }
        public static bool operator <(Product a, Product b)
        {
            if (a.Count < b.Count)
            {
                return true;
            }
            else
                return false;
        }
        public static bool operator >(Product a, Product b)
        {
            if (a.Count > b.Count)
            {
                return true;
            }
            else
                return false;
        }
    }
}
