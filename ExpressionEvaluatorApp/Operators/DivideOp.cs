using ExpressionEvaluatorApp.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpressionEvaluatorApp.Operators
{
    public class DivideOp : BinaryOperator
    {
        public override string Symbol => "/";
    public override int Precedence => 2;
    public override int Apply(int left, int right)
    {
        if (right == 0) throw new DivisionByZeroException();
        return left / right; // integer division
    }
}
}
