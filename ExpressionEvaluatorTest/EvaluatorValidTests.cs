using ExpressionEvaluatorApp;
using ExpressionEvaluatorApp.Operators;

namespace ExpressionEvaluatorTest
{
    public class EvaluatorValidTests
    {
        private readonly ExpressionEvaluator _evaluator;

        public EvaluatorValidTests()
        {
            _evaluator = new ExpressionEvaluator();
        }

        [Theory]
        [InlineData("1 + 2", 3)]
        [InlineData("3 * 4", 12)]
        [InlineData("11 - 2", 9)]
        [InlineData("2 * 3 - 1", 5)]
        [InlineData("6 - 2 * 5", -4)]
        [InlineData("8 / 2", 4)]
        public void Evaluate_ShouldReturnExpectedResults(string expression, int expected)
        {
            var result = _evaluator.Evaluate(expression);
            Assert.Equal(expected, result);
        }
    }
}