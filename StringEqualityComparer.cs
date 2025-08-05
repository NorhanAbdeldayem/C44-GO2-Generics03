using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session3
{
    internal class StringEqualityComparer : IEqualityComparer<string>
    {
        //for hashtable
        //public new bool Equals(object? x, object? y)
        //{
        //    string? X = x as string;
        //    string? Y = y as string;
        //    return X?.ToLower().Equals(Y?.ToLower()) ?? false;
        //}

        // for dictionary
        public bool Equals(string? X, string? Y)
        {
            return X?.ToLower().Equals(Y?.ToLower()) ?? false;
        }

        //for hashtable
        //public int GetHashCode(object obj)
        //{
        //    string? Value = obj as string;
        //    return Value?.ToLower().GetHashCode()?? throw  new ArgumentException("obj is not a string") ;
        //}

        // for dictionary
        public int GetHashCode([DisallowNull] string Value)
        {
            return Value.ToLower().GetHashCode();
        }
    }
}
