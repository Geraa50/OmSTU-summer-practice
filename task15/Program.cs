using System.Diagnostics;
using System.Globalization;
using System.Text;
using ScottPlot;
using task14;

// Исследование оптимальных параметров многопоточного вычисления интеграла
// sin(x) на отрезке [-100, 100] с точностью 1e-4.

const double a = -100.0;
const double b = 100.0;
const double targetError = 1e-4;

var invariant = CultureInfo.InvariantCulture;
var sin = (double x) => Math.Sin(x);
double exact = Math.Cos(a) - Math.Cos(b); // точное значение интеграла sin(x)

var report = new StringBuilder();
void Line(string text = "")
{
    Console.WriteLine(text);
    report.AppendLine(text);
}

string Sci(double value) => value.ToString("0.0e0", invariant);
string Ms(double value) => value.ToString("F4", invariant);

Line("## Отчёт по задаче 15");
Line();

// --- 1. Подбор шага (фиксировано 8 потоков) ---
Line("### Замеры по шагам (8 потоков)");
Line();
Line("| Шаг | Среднее время, мс | Погрешность |");
Line("| --- | --- | --- |");

double[] steps = { 1e-1, 1e-2, 1e-3, 1e-4, 1e-5, 1e-6 };
double optimalStep = steps[^1];
bool optimalStepFound = false;

foreach (double step in steps)
{
    double result = 0;
    double ms = Measure(() => result = DefiniteIntegral.Solve(a, b, sin, step, 8), 3);
    double error = Math.Abs(result - exact);
    Line($"| {Sci(step)} | {Ms(ms)} | {Sci(error)} |");

    if (!optimalStepFound && error <= targetError)
    {
        optimalStep = step;
        optimalStepFound = true;
    }
}

Line();
Line($"**Оптимальный шаг** (самый крупный, дающий точность {Sci(targetError)}): **{Sci(optimalStep)}**");
Line();

// --- 2. Подбор числа потоков ---
// На грубом шаге нагрузка мала и накладные расходы на потоки не окупаются,
// поэтому масштабируемость показываем на вычислительно тяжёлом шаге.
double workloadStep = 1e-5;
Line($"### Замеры по числу потоков (шаг {Sci(workloadStep)})");
Line();
Line("| Потоков | Среднее время, мс |");
Line("| --- | --- |");

int[] threadCounts = { 1, 2, 4, 8, 16, 32, 64, 128 };
var times = new List<double>();

foreach (int threads in threadCounts)
{
    double ms = Measure(() => DefiniteIntegral.Solve(a, b, sin, workloadStep, threads), 3);
    times.Add(ms);
    Line($"| {threads} | {Ms(ms)} |");
}

int bestIndex = times.IndexOf(times.Min());
int optimalThreads = threadCounts[bestIndex];
double bestMultiMs = times[bestIndex];

Line();
Line($"**Оптимальное число потоков:** **{optimalThreads}** (среднее время {Ms(bestMultiMs)} мс)");
Line();

// --- 3. Сравнение с однопоточной реализацией ---
double singleMs = Measure(() => DefiniteIntegral.SolveSingleThread(a, b, sin, workloadStep), 5);
double speedupPercent = (singleMs - bestMultiMs) / singleMs * 100.0;
double speedupTimes = singleMs / bestMultiMs;

Line("### Сравнение с однопоточной реализацией");
Line();
Line($"- Однопоточная версия (без потоков): {Ms(singleMs)} мс");
Line($"- Многопоточная версия ({optimalThreads} потоков): {Ms(bestMultiMs)} мс");
Line($"- Выигрыш по времени: **{speedupPercent.ToString("F1", invariant)} %** (в {speedupTimes.ToString("F2", invariant)} раза)");
Line();

// --- 4. График: OX — время выполнения, OY — число потоков ---
var plot = new Plot();
plot.Add.ScatterLine(times.ToArray(), threadCounts.Select(t => (double)t).ToArray());
plot.XLabel("Время выполнения Solve, мс");
plot.YLabel("Количество потоков");
plot.Title($"Зависимость времени от числа потоков (шаг {Sci(workloadStep)})");

string pngPath = Path.Combine(AppContext.BaseDirectory, "task15_plot.png");
plot.SavePng(pngPath, 800, 500);

// --- сохранение отчёта в текстовый файл ---
string reportPath = Path.Combine(AppContext.BaseDirectory, "reportTask15.md");
File.WriteAllText(reportPath, report.ToString());

Console.WriteLine();
Console.WriteLine($"Отчёт сохранён: {reportPath}");
Console.WriteLine($"График сохранён: {pngPath}");

static double Measure(Action action, int repeats)
{
    action(); // прогрев, не учитывается в замере
    double total = 0;
    for (int i = 0; i < repeats; i++)
    {
        var stopwatch = Stopwatch.StartNew();
        action();
        stopwatch.Stop();
        total += stopwatch.Elapsed.TotalMilliseconds;
    }

    return total / repeats;
}
