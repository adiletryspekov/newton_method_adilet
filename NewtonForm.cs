using System;
using System.Drawing;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using System.IO;
using System.Runtime.InteropServices;

namespace NM_adilet
{

    public partial class NewtonForm : Form
    {
        private Excel.Application _excelApp;
        private Excel.Workbook _workbook;
        private Excel.Worksheet _worksheet;

        public NewtonForm()
        {
            InitializeComponent();
        }

        // ==========================================================
        // КНОПКА ЗАПУСКА МЕТОДА НЬЮТОНА
        // ==========================================================
        private void buttonRunNewton_Click(object sender, EventArgs e)
        {
            
        }

        // ==========================================================
        // ВАЛИДАЦИЯ ВХОДНЫХ ДАННЫХ
        // ==========================================================
        private bool ValidateInput(out NewtonInput input)
        {
            input = null;

            try
            {
                string error;

                // 1. Функция
                string function = comboBoxFunction.Text.Trim();
                if (!Validator.ValidateFunction(function, out error))
                {
                    ShowError(error);
                    return false;
                }

                // 2. x0
                if (!TryParseDecimal(textBoxStartX, "x0", out decimal x0))
                    return false;

                // 3. Tolerance
                if (!TryParseDecimal(textBoxTolerance, "Tolerance", out decimal tolerance))
                    return false;

                if (!Validator.ValidateTolerance(tolerance, out error))
                {
                    ShowError(error);
                    return false;
                }

                // 4. Epsilon
                if (!TryParseDecimal(textBoxEpsilon, "Epsilon", out decimal epsilon))
                    return false;

                if (epsilon <= 0)
                {
                    ShowError("Epsilon должно быть > 0");
                    return false;
                }

                // 5. Параметр R
                if (!TryParseDecimal(textBoxR, "R", out decimal r))
                    return false;

                if (r <= 0)
                {
                    ShowError("Параметр R должен быть положительным");
                    return false;
                }

                // 6. Итерации
                if (!int.TryParse(textBoxMaxIterations.Text, out int maxIterations))
                {
                    ShowError("Ошибка формата MaxIterations");
                    return false;
                }

                if (!Validator.ValidateIterations(maxIterations, out error))
                {
                    ShowError(error);
                    return false;
                }

                // 7. Время
                if (!TryParseDecimal(textBoxMaxTime, "MaxTime", out decimal maxTime))
                    return false;

                if (!Validator.ValidateTime(maxTime, out error))
                {
                    ShowError(error);
                    return false;
                }

                // 8. Создание input
                input = new NewtonInput
                {
                    FunctionExpression = function,
                    X0 = x0,
                    Tolerance = tolerance,
                    Epsilon = epsilon,
                    ParametrR = r,
                    MaxIterations = maxIterations,
                    MaxTime = maxTime
                };

                return true;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка валидации:\n" + ex.Message);
                return false;
            }
        }

        // ==========================================================
        // ВЫВОД РЕЗУЛЬТАТОВ
        // ==========================================================
        private void ShowResult(NewtonResult result, NewtonInput input)
        {
            textBoxMaxIterations.Text = input.MaxIterations.ToString();
            textBoxOptimalX.Text = result.XOptimal.ToString();
            textBoxFx.Text = result.FxOptimal.ToString();

            textBoxDerF.Text = result.DerF;
            textBoxDerDerF.Text = result.DerDerF;

            textBoxDerAtX.Text = result.DerAtX.ToString();
            textBoxDerDerAtX.Text = result.DerDerAtX.ToString();

            textBoxNumberOfIteration.Text = result.NumberOfIteration.ToString();
            textBoxElapsedTime.Text = result.ElapsedTime.ToString("F4");

            textBoxRealError.Text = result.RealError.ToString();

            textBoxFxMinusTolerance.Text =
                result.FxMinusTolerance.ToString();

            textBoxFxPlusTolerance.Text =
                result.FxPlusTolerance.ToString();
        }

        // ==========================================================
        // ВАЛИДАЦИЯ ЭКСТРЕМУМА
        // ==========================================================
        private void ValidateExtremum(NewtonResult result, NewtonInput input)
        {
            decimal validMinus =
                result.FxOptimal - result.FxMinusTolerance;

            decimal validPlus =
                result.FxOptimal - result.FxPlusTolerance;

            textBoxFxMinusFxMinusTolerance.Text =
                validMinus.ToString();
            textBoxFxMinusFxPlusTolerance.Text =
                validPlus.ToString();

            string message;

            if (result.DerDerAtX > 0)
            {
                // Минимум
                message =
                    "✓ Валидация пройдена: найден локальный минимум." + Environment.NewLine +
                    "X* = " + result.XOptimal + " является решением функции, так как знак:" + Environment.NewLine +
                    "Знак второй производной: f''(X*) = " + Math.Sign(result.DerDerAtX) + Environment.NewLine +
                    "[f(X*) - f(X* - h)] = " + Math.Sign(validMinus) + Environment.NewLine +
                    "[f(X*) - f(X* + h)] = " + Math.Sign(validPlus) + Environment.NewLine +
                    "Результат x* " + result.XOptimal.ToString() +
                    " был найден с ошибкой Real Error = " + result.RealError.ToString("0e+e") +
                    ", что <= чем Погрешность (Tolerance) = " + input.Tolerance.ToString("0e+0");

                textBoxValidation.BackColor = Color.LightGreen;
            }
            else if (result.DerDerAtX < 0)
            {
                // Максимум
                message =
                        "✓ Валидация пройдена: найден локальный максимум." + Environment.NewLine +
                        "X* = " + result.XOptimal + " является решением функции, так как знак:" + Environment.NewLine +
                        "Знак второй производной: f''(X*) = " + Math.Sign(result.DerDerAtX) + Environment.NewLine +
                        "[f(X*) - f(X* - h)] = " + Math.Sign(validMinus) + Environment.NewLine +
                        "[f(X*) - f(X* + h)] = " + Math.Sign(validPlus) + Environment.NewLine +
                        "Результат x* " + result.XOptimal.ToString() +
                        " был найден с ошибкой Real Error = " + result.RealError.ToString("0e+0") +
                        ", что <= чем Погрешность (Tolerance) = " + input.Tolerance.ToString("0e+0")    ;

                textBoxValidation.BackColor = Color.LightGreen;
            }
            else
            {
                message =
                    "⚠ Валидация не пройдена: экстремум не подтверждён." + Environment.NewLine +
                    "Так как вторая производная в точке X* близка к нулю:" + Environment.NewLine +
                    "f''(X*) ≈ 0." + Environment.NewLine +
                    "Возможна точка перегиба, а не экстремум.";

                textBoxValidation.BackColor = Color.LightYellow;
            }

            textBoxValidation.Text = message;

        }

        // ==========================================================
        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // ==========================================================
        private bool TryParseDecimal(TextBox box, string name, out decimal value)
        {
            try
            {
                value = ScientificParser.Parse(box.Text);
                return true;
            }
            catch
            {
                ShowError($"Ошибка формата {name}");
                value = 0;
                return false;
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message,
                "Ошибка ввода",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void NewtonForm_Load(object sender, EventArgs e)
        {
            comboBoxFunction.SelectedIndex = 0;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            CloseExcel();
        }


        private void buttonRunNewton_Click_1(object sender, EventArgs e)
        {
            buttonClearOutputs_Click(sender, e);

            try
            {
                if (!ValidateInput(out NewtonInput input))
                    return;

                NewtonResult result = NewtonSolver.Solve(input);

                if (!result.Success)
                {
                    MessageBox.Show(result.ErrorMessage,
                        "Ошибка выполнения",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                ShowResult(result, input);
                ValidateExtremum(result, input);
                // Показываем сообщение об успехе
                MessageBox.Show(result.ToString(), "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Ошибка формата данных!\nПроверьте правильность ввода чисел.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Неожиданная ошибка:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        
        private void buttonClearOutputs_Click(object sender, EventArgs e)
        {
            // ===== 1. Очистка выходных данных =====
            textBoxOptimalX.Clear();
            textBoxFx.Clear();

            textBoxDerF.Clear();
            textBoxDerAtX.Clear();

            textBoxDerDerF.Clear();
            textBoxDerDerAtX.Clear();

            textBoxElapsedTime.Clear();
            textBoxRealError.Clear();
            textBoxNumberOfIteration.Clear();

            // ===== 2. Очистка данных валидации =====
            textBoxFxMinusFxMinusTolerance.Clear();
            textBoxFxMinusFxPlusTolerance.Clear();

            textBoxFxMinusTolerance.Clear();
            textBoxFxPlusTolerance.Clear();

            textBoxValidation.Clear();

            // ===== 3. Сброс визуального оформления валидации =====
            textBoxValidation.BackColor = SystemColors.Window;
        }

        private void buttonTutorial_Click(object sender, EventArgs e)
        {
            string tutorial =
                "ИНСТРУКЦИЯ ПО РАБОТЕ С ПРОГРАММОЙ\n" +
                "Метод Ньютона–Рафсона для поиска экстремумов функции\n\n" +

                "1. Целевая функция f(x)\n" +
                "   Введите функцию одной переменной x.\n" +
                "   Примеры допустимых выражений:\n" +
                "   • x^2 + 3*x - 5\n" +
                "   • (x^2 - 2)^2\n" +
                "   • sin(x) + x^2\n\n" +

                "2. Начальная точка x₀\n" +
                "   Начальное приближение к точке экстремума.\n" +
                "   Важно выбирать x₀ как можно ближе к ожидаемому экстремуму.\n\n" +

                "3. Tolerance (δ)\n" +
                "   Критерий остановки метода.\n" +
                "   Итерации прекращаются, когда относительная погрешность\n" +
                "   становится меньше или равна δ.\n\n" +

                "4. Epsilon (ε)\n" +
                "   Малое положительное число для защиты от деления на ноль.\n" +
                "   Используется при проверке второй производной f''(x).\n\n" +

                "5. Параметр R\n" +
                "   Коэффициент демпфирования шага Ньютона.\n" +
                "   Применяется при автоколебаниях метода.\n" +
                "   Рекомендуемое значение: R = 2.\n\n" +

                "6. Максимальное число итераций\n" +
                "   Ограничивает количество шагов алгоритма.\n\n" +

                "7. Максимальное время\n" +
                "   Ограничивает время выполнения метода (в секундах).\n\n" +

                "РЕЗУЛЬТАТЫ:\n" +
                "• X* — найденная точка экстремума\n" +
                "• f(X*) — значение функции в точке X*\n" +
                "• f'(X*), f''(X*) — значения первой и второй производных\n" +
                "• Тип экстремума определяется по знаку f''(X*)\n" +
                "   f''(X*) > 0  → минимум\n" +
                "   f''(X*) < 0  → максимум\n\n" +

                "ПРИМЕЧАНИЯ:\n" +
                "• Метод Ньютона имеет квадратичную скорость сходимости\n" +
                "• Чувствителен к начальному приближению x₀\n" +
                "• Требует существования первой и второй производных\n\n" +

                "Авторская реализация: Метод Ньютона–Рафсона для экстремумов";

            MessageBox.Show(
                tutorial,
                "Инструкция",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        private void buttonDrawGraph_Click(object sender, EventArgs e)
        {
            try
            {
                if (!InitExcel())
                    return;

                string function = comboBoxFunction.Text.Trim();
                if (!Validator.ValidateFunction(function, out string error))
                {
                    ShowError(error);
                    return;
                }

                if (!TryParseDecimal(textBoxStartX, "x0", out decimal x0))
                    return;

                decimal left = x0;
                decimal right = x0 + 3m;

                string lower = function.ToLower();
                if ((lower.Contains("ln") || lower.Contains("log")) &&
                    (left <= 0 || right <= 0))
                {
                    ShowError("Для логарифмов x > 0");
                    return;
                }

                _worksheet.Cells[2, 1] = "f(x)=" + function;
                _worksheet.Cells[4, 9] = left;
                _worksheet.Cells[4, 10] = right;

                string excelFormula = function
                    .Replace("exp", "§EXP§")
                    .Replace("x", "D4")
                    .Replace("§EXP§", "EXP")
                    .ToUpper();

                _worksheet.Range["E4:E10003"].Formula =
                    "=" + excelFormula;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка построения:\n" + ex.Message);
            }
        }

        private bool InitExcel()
        {
            try
            {
                if (_excelApp != null)
                    return true;

                string excelPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "MO_LookingForOnePoint.xlsm");

                if (!File.Exists(excelPath))
                {
                    ShowError("Excel-файл не найден:\n" + excelPath);
                    return false;
                }

                _excelApp = new Excel.Application();
                _workbook = _excelApp.Workbooks.Open(excelPath);
                _worksheet = _workbook.Sheets["Russian"];

                _excelApp.Visible = true;
                _worksheet.Activate();

                return true;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка инициализации Excel:\n" + ex.Message);
                CloseExcel();
                return false;
            }
        }

        private void CloseExcel()
        {
            try
            {
                _workbook?.Close(false);
                _excelApp?.Quit();
            }
            catch { }

            ReleaseComObject(_worksheet);
            ReleaseComObject(_workbook);
            ReleaseComObject(_excelApp);

            _worksheet = null;
            _workbook = null;
            _excelApp = null;
        }

        private void ReleaseComObject(object obj)
        {
            try
            {
                if (obj != null)
                    Marshal.ReleaseComObject(obj);
            }
            catch { }
            finally
            {
                obj = null;
            }
        }

        private void buttonSetPoints_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверка наличия функции
                if (string.IsNullOrWhiteSpace(comboBoxFunction.Text))
                {
                    MessageBox.Show(
                        "Поле с целевой функцией пусто! Пожалуйста, введите данные и постройте график.",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Проверка существования файла
                string excelFilePath = Path.Combine(Directory.GetCurrentDirectory(), "MO_LookingForOnePoint.xlsm");
                if (!System.IO.File.Exists(excelFilePath))
                {
                    MessageBox.Show(
                        "Файл Excel не найден! Сначала постройте график.",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                Excel.Application xlsApp = null;
                Excel.Workbook workbook = null;
                Excel.Worksheet worksheet = null;

                try
                {
                    // Открываем Excel
                    xlsApp = new Excel.Application();
                    xlsApp.Visible = false;
                    workbook = xlsApp.Workbooks.Open(excelFilePath);
                    worksheet = (Excel.Worksheet)workbook.Sheets["Russian"];

                    // Считываем значение из ячейки (4,9)
                    object leftValue = worksheet.Cells[4, 9].Value;

                    if (leftValue != null)
                    {
                        // Указываем полное пространство имен для TextBox
                        System.Windows.Forms.TextBox tbStartX = textBoxStartX;
                        tbStartX.Text = leftValue.ToString();

                        MessageBox.Show(
                            "Начальная точка успешно установлена из графика!",
                            "Успех",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(
                            "В графике не найдено значение начальной точки!",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }

                    // Закрываем Excel без сохранения
                    workbook.Close(false);
                    xlsApp.Quit();

                    // Освобождаем COM-объекты
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlsApp);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Ошибка при чтении данных из Excel:\n{ex.Message}",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    if (workbook != null) workbook.Close(false);
                    if (xlsApp != null) xlsApp.Quit();

                    System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlsApp);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Неожиданная ошибка: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    }
}
