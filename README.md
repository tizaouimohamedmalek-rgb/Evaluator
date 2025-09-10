# ExpressionEvaluatorApp

A simple **C# Expression Evaluator** that supports evaluating integer expressions with the operators:

- Addition (`+`)
- Subtraction (`-`)
- Multiplication (`*`)
- Division (`/`) with proper `DivisionByZeroException`

The evaluator is designed to be **extensible**, so you can add new operators easily.  
Custom exceptions are used for **invalid expressions**, **unknown operators**, and **division by zero**.

---

## Features

- Evaluates expressions like:
  - `1 + 2`
  - `2 * 3 - 1`
  - `6 - 2 * 5`
  - `8 / 2`
- Handles errors gracefully using custom exceptions:
  - `InvalidExpressionException`
  - `UnknownOperatorException`
  - `DivisionByZeroException`
- Fully tested with **xUnit**.
- Easily extensible to add new operators.

---

## Getting Started

### Requirements

- .NET 6 / .NET 7 / .NET 8
- Visual Studio 2022 or later (or VS Code with C# extension)

### Running the Demo

1. Clone the repository:

```bash
git clone https://github.com/<your-username>/ExpressionEvaluatorApp.git
