using System;
using System.Collections.Generic;

namespace adventofcode2018.Day16
{
    internal class Register : IEquatable<Register>
    {
        private const int LENGTH = 4;
        private readonly int[] values = new int[LENGTH];

        public Register(int a, int b, int c, int d)
        {
            values[0] = a;
            values[1] = b;
            values[2] = c;
            values[3] = d;
        }

        public Register(Register other)
        {
            for(int i = 0; i < LENGTH; i++)
            {
                values[i] = other.values[i];
            }
        }

        internal int GetValue(int index)
        {
            if (index < 0 || index >= LENGTH)
            {
                throw new ArgumentOutOfRangeException(nameof(index), $"Value {index}");
            }

            return values[index];
        }

        internal void SetValue(int index, int value)
        {
            if (index < 0 || index >= LENGTH)
            {
                throw new ArgumentOutOfRangeException(nameof(index), $"Value {index}");
            }

            values[index] = value;
        }

        public static bool operator ==(Register a, Register b)
        {
            for (int i = 0; i < LENGTH; i++)
            {
                if (a.values[i] != b.values[i])
                {
                    return false;
                }
            }

            return true;
        }

        public static bool operator !=(Register a, Register b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Register);
        }

        public bool Equals(Register other)
        {
            return other != null &&
                   other == this;
        }

        public override int GetHashCode()
        {
            return 1649527923 + EqualityComparer<int[]>.Default.GetHashCode(values);
        }
    }
}