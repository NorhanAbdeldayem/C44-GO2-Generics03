using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session3
{
    internal class Cars:IEquatable<Cars>
    {
        public int Code { get; set; }
        public string? Model { get; set; }

        public decimal Speed { get; set; }

        public Cars(int _Code, string? _Model, decimal _Speed)

            {

                Code = _Code;
                Model = _Model ;
                Speed= _Speed;
            }


        public override string ToString()
        {
            return $"{Code}::{Model}::{Speed}";

        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Code, Model, Speed);// combines the hash codes of the properties
        }

        public bool Equals(Cars? cars)
        {
            if (cars == null) return false;
            return Code == cars.Code && Model==cars.Model && Speed==cars.Speed;
        }
    }
}
