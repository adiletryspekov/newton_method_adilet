using org.mariuszgromada.math.mxparser;
using System;

public static class Validator
{
    private const decimal MIN_TOLERANCE = 0.00000000000000000000000000001m; // 1e-29
    private const decimal MAX_TOLERANCE = 1m;

    public static bool ValidateFunction(string expression, out string errorMsg)
    {
        errorMsg = "";

        if (string.IsNullOrWhiteSpace(expression))
        {
            errorMsg = "Ошибка функции: Функция не может быть пустой";
            return false;
        }

        try
        {
            var arg = new Argument("x=1");
            var expr = new Expression(expression, arg);
            double result = expr.calculate();

            if (!expr.checkSyntax())
            {
                errorMsg = "Ошибка функции: Некорректное математическое выражение";
                return false;
            }

            if (double.IsNaN(result) || double.IsInfinity(result))
            {
                errorMsg = "Ошибка функции: Функция возвращает недопустимое значение (NaN или Infinity)";
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            errorMsg = $"Ошибка функции: {ex.Message}";
            return false;
        }
    }

    public static bool ValidateTolerance(decimal tolerance, out string errorMsg)
    {
        errorMsg = "";
        if (tolerance <= 0)
        {
            errorMsg = "Ошибка погрешности: Tolerance должно быть положительным";
            return false;
        }
        if (tolerance < MIN_TOLERANCE)
        {
            errorMsg = $"Ошибка погрешности: Tolerance >= {MIN_TOLERANCE}";
            return false;
        }
        if (tolerance > MAX_TOLERANCE)
        {
            errorMsg = $"Ошибка погрешности: Tolerance <= {MAX_TOLERANCE}";
            return false;
        }
        return true;
    }

    public static bool ValidateIterations(int maxIterations, out string errorMsg)
    {
        errorMsg = "";
        if (maxIterations <= 0)
        {
            errorMsg = "Ошибка итераций: Количество итераций должно быть > 0";
            return false;
        }
        return true;
    }

    public static bool ValidateTime(decimal maxTime, out string errorMsg)
    {
        errorMsg = "";
        if (maxTime <= 0)
        {
            errorMsg = "Ошибка времени: Максимальное время должно быть > 0";
            return false;
        }
        return true;
    }
}
