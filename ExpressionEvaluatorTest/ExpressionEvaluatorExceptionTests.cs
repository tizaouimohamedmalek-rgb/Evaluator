using Xunit;
using ExpressionEvaluatorApp.Exceptions;
using ExpressionEvaluatorApp;
using ExpressionEvaluatorApp.Operators;

namespace ExpressionEvaluatorTest
{
    public class ExpressionEvaluatorExceptionTests
    {
        private readonly ExpressionEvaluator _evaluator;

        public ExpressionEvaluatorExceptionTests()
        {
            _evaluator = new ExpressionEvaluator();
        }

        [Fact]
        public void Evaluate_ShouldThrowUnknownOperatorException()
        {
            Assert.Throws<UnknownOperatorException>(() => _evaluator.Evaluate("2 ^ 3"));
        }

        [Fact]
        public void Evaluate_ShouldThrowInvalidExpressionException_WhenIncomplete()
        {
            Assert.Throws<InvalidExpressionException>(() => _evaluator.Evaluate("2 +"));
        }

        [Fact]
        public void Evaluate_ShouldThrowInvalidExpressionException_WhenEmpty()
        {
            Assert.Throws<InvalidExpressionException>(() => _evaluator.Evaluate(""));
        }

        [Fact]
        public void Evaluate_ShouldThrowDivisionByZeroException()
        {
            
            Assert.Throws<DivisionByZeroException>(() => _evaluator.Evaluate("8 / 0"));
        }
    }
}
