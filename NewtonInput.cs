// Перечисление для типа экстремума
// Класс-инициализатор для входных данных метода Ньютона
public class NewtonInput
{
    // Целевая функция в виде строки
    public string FunctionExpression { get; set; }

    // Начальная точка
    public decimal X0 { get; set; }

    // Погрешность (критерий остановки)
    public decimal Tolerance { get; set; }

    // Малое значение для численной производной
    public decimal Epsilon { get; set; }

    // Параметр R (можно использовать для адаптивного шага)
    public decimal ParametrR { get; set; }

    // Максимальное количество итераций
    public int MaxIterations { get; set; }

    // Максимальное время выполнения (сек)
    public decimal MaxTime { get; set; }

    // Конструктор с параметрами
    public NewtonInput(string functionExpression, decimal x0, decimal tolerance, decimal epsilon,
                       decimal parametrR, int maxIterations, decimal maxTime)
    {
        FunctionExpression = functionExpression;
        X0 = x0;
        Tolerance = tolerance;
        Epsilon = epsilon;
        ParametrR = parametrR;
        MaxIterations = maxIterations;
        MaxTime = maxTime;
    }

    // Конструктор по умолчанию
    public NewtonInput()
    {
        FunctionExpression = "";
        X0 = 0m;
        Tolerance = 1e-28m;
        Epsilon = 1e-10m;
        ParametrR = 2m;
        MaxIterations = 500;
        MaxTime = 60m;
    }
}
