using ExpressionEvaluatorApp.Exceptions;
using System;
using System.Globalization;


namespace ExpressionEvaluatorApp
{
    public class ExpressionEvaluator
    {
        private readonly OperatorRegistry _registry;

        public ExpressionEvaluator(OperatorRegistry? registry = null)
        {
            _registry = registry ?? new OperatorRegistry();
        }

        // Tokens are assumed to be separated by spaces
        public int Evaluate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new InvalidExpressionException(expression ?? "null");
            var tokens = Tokenize(expression);
            var rpn = ConvertToRpn(tokens);
            return EvaluateRpn(rpn);
        }

        private static string[] Tokenize(string expression)
        {
            // requirement: tokens are separated with spaces
            return expression.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        }

        private List<string> ConvertToRpn(string[] tokens)
        {
            var output = new List<string>();
            var ops = new Stack<string>();

            foreach (var token in tokens)
            {
                // integer?
                if (int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                {
                    output.Add(token);
                    continue;
                }

                // operator?
                if (_registry.IsOperator(token))
                {
                    _registry.TryGet(token, out var currentOp);

                    while (ops.Count > 0 && _registry.IsOperator(ops.Peek()))
                    {
                        _registry.TryGet(ops.Peek(), out var topOp);

                        var shouldPop = (currentOp.IsLeftAssociative && currentOp.Precedence <= topOp.Precedence)
                                        || (!currentOp.IsLeftAssociative && currentOp.Precedence < topOp.Precedence);

                        if (shouldPop)
                        {
                            output.Add(ops.Pop());
                        }
                        else break;
                    }

                    ops.Push(token);
                    continue;
                }

                throw new UnknownOperatorException(token);
            }

            while (ops.Count > 0)
            {
                var op = ops.Pop();
                if (!_registry.IsOperator(op))
                    throw new InvalidExpressionException("Mismatched parentheses or invalid operator state");
                output.Add(op);
            }

            return output;
        }

        private int EvaluateRpn(List<string> rpn)
        {
            var stack = new Stack<int>();

            foreach (var token in rpn)
            {
                if (int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
                {
                    stack.Push(value);
                    continue;
                }

                if (!_registry.TryGet(token, out var op)) throw new InvalidOperationException($"Unknown operator in RPN: '{token}'");

                if (stack.Count < 2) throw new InvalidExpressionException("Insufficient values in expression");


                var right = stack.Pop();
                var left = stack.Pop();

                var result = op.Apply(left, right);
                stack.Push(result);
            }

            if (stack.Count != 1) throw new InvalidOperationException("Expression evaluation resulted in an unexpected number of values");


            return stack.Pop();
        }
    }

}
