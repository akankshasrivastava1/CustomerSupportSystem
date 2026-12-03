using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerSupport.Application.Exceptions
{
    public sealed class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message)
        {
        }
    }
}
