using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpressionEvaluatorApp.Operators
{
    public class MultiplyOp : BinaryOperator
    {
        public override string Symbol => "*";
        public override int Precedence => 2;
        public override int Apply(int left, int right) => left * right;
    }
}
