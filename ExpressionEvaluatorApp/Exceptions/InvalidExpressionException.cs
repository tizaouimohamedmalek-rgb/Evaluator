using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpressionEvaluatorApp.Exceptions
{
    public class InvalidExpressionException : ExpressionException
    {
        public InvalidExpressionException(string expression)
            : base($"Invalid expression: {expression}")
        {
        }
    }
}
