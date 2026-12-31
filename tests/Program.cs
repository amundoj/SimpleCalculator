using System.Globalization;
using SimpleCalculatorGUI;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("nb-NO");
var cases = new (string Expression, string? Expected)[]
{
    ("2+3*4", "14"), ("10-3-2", "5"), ("8/2*4", "16"),
    ("1/2", "0.5"), ("0.5*4", "2"), ("-3+1", "-2"),
    ("2*-3", "-6"), ("0.1+0.2", "0.3"),
    ("1/0", null), ("0/0", null), ("2+", null),
    ("1..2", null), ("", null), ("sqrt(4)", null),
    ("79228162514264337593543950335+1", null)
};
foreach (var (expression, expected) in cases)
{
    bool ok = CalculatorEngine.TryEvaluate(expression, out string result);
    if (ok != (expected != null) || result != (expected ?? "Error"))
        throw new Exception($"Unexpected result for {expression}: {result}");
}
Console.WriteLine($"Passed {cases.Length} calculator checks.");
