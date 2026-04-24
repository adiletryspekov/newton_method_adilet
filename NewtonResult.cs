using System;

public class NewtonResult
{
    // Найденная оптимальная точка x*
    public decimal XOptimal { get; set; }

    // Значение функции в найденной точке f(x*)
    public decimal FxOptimal { get; set; }

    // Длина конечного интервала |b-a| (если применимо)
    public decimal RealError { get; set; }

    // Количество выполненных итераций
    public int NumberOfIteration { get; set; }

    // Затраченное время в секундах
    public decimal ElapsedTime { get; set; }

    // Флаг успешного завершения
    public bool Success { get; set; }

    // Сообщение об ошибке (если есть)
    public string ErrorMessage { get; set; }

    // Значение f(x* - tolerance)
    public decimal FxMinusTolerance { get; set; }

    // Значение f(x* + tolerance)
    public decimal FxPlusTolerance { get; set; }

    // Первая производная в виде строки
    public string DerF { get; set; }

    // Значение первой производной в точке
    public decimal DerAtX { get; set; }

    // Вторая производная в виде строки
    public string DerDerF { get; set; }

    // Значение второй производной в точке
    public decimal DerDerAtX { get; set; }

    // Конструктор по умолчанию
    public NewtonResult()
    {
        XOptimal = 0;
        FxOptimal = 0;
        RealError = 0;
        NumberOfIteration = 0;
        ElapsedTime = 0;
        Success = false;
        ErrorMessage = "";
        FxMinusTolerance = 0;
        FxPlusTolerance = 0;
        DerF = "";
        DerAtX = 0;
        DerDerF = "";
        DerDerAtX = 0;
    }

    // Метод для получения строкового представления результата
    public override string ToString()
    {
        if (!Success)
        {
            return $"Ошибка: {ErrorMessage}";
        }

        return $"Результат поиска:" + Environment.NewLine +
               $"X* = {XOptimal}" + Environment.NewLine +
               $"f(X*) = {FxOptimal}" + Environment.NewLine +
               $"|b-a| = {RealError:E}" + Environment.NewLine +
               $"Итераций: {NumberOfIteration}" + Environment.NewLine +
               $"Время: {ElapsedTime:F4} сек" + Environment.NewLine +
               $"f'(x*) = {DerF}" + Environment.NewLine +
               $"f'({XOptimal}) = {DerAtX}" + Environment.NewLine +
               $"f''(x*) = {DerDerF}" + Environment.NewLine +
               $"f''({XOptimal}) = {DerDerAtX}" + Environment.NewLine +
               $"Fx - Tolerance: {FxMinusTolerance}" + Environment.NewLine +
               $"Fx + Tolerance: {FxPlusTolerance}" + Environment.NewLine +
               $"Статус: Найден";
    }
}
