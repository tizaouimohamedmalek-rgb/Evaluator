using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpressionEvaluatorApp.Operators
{
    public interface IOperator
    {
        string Symbol { get; }
        int Precedence { get; }
        bool IsLeftAssociative { get; }
        int Apply(int left, int right);
    }
}
