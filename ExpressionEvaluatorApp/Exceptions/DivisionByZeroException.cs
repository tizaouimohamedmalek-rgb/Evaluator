using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpressionEvaluatorApp.Exceptions
{
    public class DivisionByZeroException : ExpressionException
    {
        public DivisionByZeroException()
            : base("Attempted to divide by zero in the expression.")
        {
        }
    }
}
