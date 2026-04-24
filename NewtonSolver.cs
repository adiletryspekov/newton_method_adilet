using System;
using System.Diagnostics;
using MathNet.Symbolics;
using Expr = MathNet.Symbolics.SymbolicExpression;
using aziretParser;
using MathNet.Numerics.LinearAlgebra.Factorization;
using MathNet.Numerics.LinearAlgebra.Solvers;
using System.Windows.Forms;

public static class NewtonSolver
{
    public static NewtonResult Solve(NewtonInput input)
    {
        var result = new NewtonResult();
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // === Символьная подготовка ===
            Expr x = Expr.Variable("x");
            Expr f = Expr.Parse(input.FunctionExpression);
            Expr df = f.Differentiate(x);
            Expr ddf = df.Differentiate(x);

            // Сохраняем аналитические производные (для вывода)
            result.DerF = df.ToString();
            result.DerDerF = ddf.ToString();

            // === Инициализация ===
            decimal x0 = input.X0;
            decimal fx0 = F(input.FunctionExpression, x0);
            decimal dfx0 = F(df.ToString(), x0);
            decimal ddfx0 = F(ddf.ToString(), x0);

            decimal dp = 0m;
            decimal dpPrev = 0m;
            decimal x1 = x0;
            decimal fx1 = fx0;
            decimal dfx1 = dfx0;
            decimal ddfx1 = ddfx0;
            decimal relError = 0m;

            int k = 0;

            // === Основной цикл ===
            while (k < input.MaxIterations)
            {
                k++;

                // Проверка деления на ноль (f'' ≈ 0)
                if (Math.Abs(ddfx0) <= input.Epsilon)
                {
                    result.Success = false;
                    result.ErrorMessage = "Остановка: f''(x) ≈ 0 (деление на ноль или точка перегиба)";
                    break;
                }

                // Шаг Ньютона
                dp = dfx0 / ddfx0;

                // Демпфирование при автоколебаниях
                if (k > 1 && Math.Sign(dp) != Math.Sign(dpPrev))
                {
                    x1 = x0 - dp / input.ParametrR;
                }
                else
                {
                    x1 = x0 - dp;
                }

                dpPrev = dp;

                // Новые значения
                fx1 = F(input.FunctionExpression, x1);
                dfx1 = F(df.ToString(), x1);
                ddfx1 = F(ddf.ToString(), x1);

                // Относительная погрешность
                relError = 2m * Math.Abs(dp) / (Math.Abs(x1) + input.Epsilon);

                // Проверка критерия сходимости
                if (relError <= input.Tolerance)
                {
                    result.Success = true;
                    break;
                }

                // Подготовка к следующей итерации
                x0 = x1;
                fx0 = fx1;
                dfx0 = dfx1;
                ddfx0 = ddfx1;

                if (k == input.MaxIterations)
                {
                    var response = MessageBox.Show(
                        $"Достигнуто максимальное количество итераций ({k}), " +
                        $"но требуемая точность ({input.Tolerance}) не достигнута. " +
                        $"Текущая точность: {relError}" + Environment.NewLine + Environment.NewLine +
                        "Увеличить количество итераций в 2 раза?",
                        "Итерации исчерпаны",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (response == DialogResult.Yes)
                    {
                        input.MaxIterations *= 2;
                        stopwatch.Restart();
                    }
                }
            }

            stopwatch.Stop();

            // === Заполнение результата ===
            result.XOptimal = x1;
            result.FxOptimal = fx1;
            result.DerAtX = dfx1;
            result.DerDerAtX = ddfx1;
            result.RealError = relError;
            result.NumberOfIteration = k;
            result.ElapsedTime = (decimal)stopwatch.Elapsed.TotalSeconds;

            // === Валидация экстремума ===
            result.FxMinusTolerance =
                F(input.FunctionExpression, x1 - input.Tolerance);

            result.FxPlusTolerance =
                F(input.FunctionExpression, x1 + input.Tolerance);
            
            if (result.Success == false && string.IsNullOrEmpty(result.ErrorMessage))
            {
                result.ErrorMessage = "Превышено максимальное число итераций";
            }

            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            result.Success = false;
            result.ErrorMessage = "Ошибка метода Ньютона: " + ex.Message;
            result.ElapsedTime = (decimal)stopwatch.Elapsed.TotalSeconds;
            return result;
        }
    }

    // === Вычисление функции через aziretParser ===
    private static decimal F(string expression, decimal x)
    {
        return ParserDecimal.Compute(expression, x);
    }
}
