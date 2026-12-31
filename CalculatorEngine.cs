using System;
using System.Globalization;

namespace SimpleCalculatorGUI;

// Basic decimal arithmetic with standard operator precedence, independent of the UI.
public static class CalculatorEngine
{
    public static bool TryEvaluate(string expression, out string result)
    {
        result = "Error";
        if (string.IsNullOrEmpty(expression) || expression.Length > 128)
            return false;

        try
        {
            var parser = new Parser(expression);
            decimal value = parser.Expression();
            if (!parser.AtEnd) return false;
            result = value.ToString("0.############################", CultureInfo.InvariantCulture);
            return true;
        }
        catch (Exception ex) when (ex is FormatException or DivideByZeroException or OverflowException)
        {
            return false;
        }
    }

    private sealed class Parser(string input)
    {
        private int position;
        public bool AtEnd => position == input.Length;

        public decimal Expression()
        {
            decimal value = Term();
            while (!AtEnd && input[position] is '+' or '-')
            {
                char op = input[position++];
                decimal right = Term();
                value = op == '+' ? value + right : value - right;
            }
            return value;
        }

        private decimal Term()
        {
            decimal value = Number();
            while (!AtEnd && input[position] is '*' or '/')
            {
                char op = input[position++];
                decimal right = Number();
                value = op == '*' ? value * right : value / right;
            }
            return value;
        }

        private decimal Number()
        {
            int sign = 1;
            if (!AtEnd && input[position] is '+' or '-')
                sign = input[position++] == '-' ? -1 : 1;

            int start = position;
            while (!AtEnd && (input[position] is >= '0' and <= '9' || input[position] == '.'))
                position++;

            if (!decimal.TryParse(input.AsSpan(start, position - start),
                    NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal number))
                throw new FormatException();

            return sign * number;
        }
    }
}
