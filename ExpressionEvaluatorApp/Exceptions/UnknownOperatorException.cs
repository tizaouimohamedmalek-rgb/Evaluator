using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpressionEvaluatorApp.Exceptions
{
    public class UnknownOperatorException : ExpressionException
    {
        public string Operator { get; }

        public UnknownOperatorException(string op)
            : base($"Unknown operator: {op}")
        {
            Operator = op;
        }
    }
}
