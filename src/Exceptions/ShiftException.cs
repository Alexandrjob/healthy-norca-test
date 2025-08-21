using System;

namespace HealthyNorca.Exceptions
{
    public class ShiftException : Exception
    {
        public ShiftException(string message) : base(message)
        {
        }
    }
}