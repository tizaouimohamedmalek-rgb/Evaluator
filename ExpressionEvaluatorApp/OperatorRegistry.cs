using ExpressionEvaluatorApp.Operators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ExpressionEvaluatorApp
{
    public class OperatorRegistry
    {
        private readonly Dictionary<string, IOperator> _operators = new Dictionary<string, IOperator>();

        public OperatorRegistry()
        {
            // register default operators
            Register(new PlusOp());
            Register(new MinusOp());
            Register(new MultiplyOp());
            Register(new DivideOp());//add division
        }

        public void Register(IOperator op)
        {
            _operators[op.Symbol] = op;
        }

        public bool TryGet(string symbol, out IOperator op)
        {
            return _operators.TryGetValue(symbol, out op);
        }

        public bool IsOperator(string token) => _operators.ContainsKey(token);
    }

}
