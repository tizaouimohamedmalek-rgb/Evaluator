using System;
using ExpressionEvaluatorApp.Exceptions;
using ExpressionEvaluatorApp.Operators;

namespace ExpressionEvaluatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var evaluator = new ExpressionEvaluator();

            Console.WriteLine("=== Expression Evaluator Demo ===\n");

            // Demo: Valid expressions
            DemoEvaluate(evaluator, "1 + 2");
            DemoEvaluate(evaluator, "3 * 4");
            DemoEvaluate(evaluator, "11 - 2");
            DemoEvaluate(evaluator, "2 * 3 - 1");
            DemoEvaluate(evaluator, "6 - 2 * 5");
            DemoEvaluate(evaluator, "8 / 2");

            Console.WriteLine("\n--- Now testing error cases ---\n");

            // Demo: Exception cases
            DemoEvaluate(evaluator, "2 ^ 3"); // Unknown operator
            DemoEvaluate(evaluator, "2 +");   // Incomplete expression
            DemoEvaluate(evaluator, "");      // Empty expression
            DemoEvaluate(evaluator, "8 / 0"); // Division by zero

            Console.WriteLine("\n=== End of Demo ===");
        }

        static void DemoEvaluate(ExpressionEvaluator evaluator, string expression)
        {
            try
            {
                int result = evaluator.Evaluate(expression);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{expression} = {result}");
            }
            catch (ExpressionException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{expression} -> Error: {ex.Message}");
            }
            finally
            {
                Console.ResetColor();
            }
        }
    }
}
