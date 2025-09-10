using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpressionEvaluatorApp.Operators
{
    public abstract class BinaryOperator : IOperator
    {
        public abstract string Symbol { get; }
        public abstract int Precedence { get; }
        public virtual bool IsLeftAssociative => true;
        public abstract int Apply(int left, int right);
    }
}
