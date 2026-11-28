using System;
using System.Collections.Generic;
using Lab8;

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new Exception("Test failed: " + message);
    }
}

// 1. Линейная программа: Z(0) = cos(0)+sin(0)+cos(0)+sin(0) = 2
Assert(Math.Abs(Lab8Logic.CalculateZ(0.0) - 2.0) < 1e-12, "CalculateZ(0) == 2");
Assert(Lab8Logic.TryParseDoubleFlexible("3,14", out double pi) && Math.Abs(pi - 3.14) < 1e-12, "Comma decimal parse");
Assert(Lab8Logic.TryParseDoubleFlexible(" -2.5 ", out double neg) && Math.Abs(neg + 2.5) < 1e-12, "Dot decimal parse");
Assert(!Lab8Logic.TryParseDoubleFlexible("NaN", out _), "Reject NaN");

// 2. Циклическая программа: сумма цифр
Assert(Lab8Logic.SumOfDigits(1) == 1, "SumOfDigits(1)");
Assert(Lab8Logic.SumOfDigits(123456789) == 45, "SumOfDigits(123456789)");
Assert(Lab8Logic.SumOfDigits(900010002) == 12, "SumOfDigits(900010002)");

// 3. Одномерный массив (вар. 8): сортировка вставками + min > 0
double[] arr = { -5.5, 0.0, 12.3, -1.2, 3.45, 3.45, 7.1 };
double[] sorted = Lab8Logic.InsertionSort(arr);
for (int i = 1; i < sorted.Length; i++)
{
    Assert(sorted[i - 1] <= sorted[i], "InsertionSort sorted order");
}
Assert(Math.Abs((Lab8Logic.FindMinPositive(arr) ?? -1) - 3.45) < 1e-12, "Min positive == 3.45");
Assert(Lab8Logic.FindMinPositive(new[] { -10.0, 0.0, -0.1 }) == null, "No positive elements -> null");

// 4. Двумерный массив (вар. 8): обмен 1-го и последнего элементов в каждой строке
int[,] mat =
{
    { 1, 2, 3, 4 },
    { 10, 20, 30, 40 }
};
int[,] swapped = Lab8Logic.SwapFirstAndLastInRows(mat);
Assert(swapped[0, 0] == 4 && swapped[0, 3] == 1 && swapped[0, 1] == 2, "Row 0 swapped");
Assert(swapped[1, 0] == 40 && swapped[1, 3] == 10 && swapped[1, 2] == 30, "Row 1 swapped");

int[,] singleCol = { { 7 }, { 8 } };
int[,] singleColSwapped = Lab8Logic.SwapFirstAndLastInRows(singleCol);
Assert(singleColSwapped[0, 0] == 7 && singleColSwapped[1, 0] == 8, "1-col matrix unchanged");

// 5. Строки (вар. 8): слова длиной <= 4 букв
string text = "Привет, мир! Мы пишем код — и это круто? Да, супер-тест 123.";
List<string> shortWords = Lab8Logic.ExtractShortWords(text, 4);
// Ожидаемые слова (<=4 букв): мир (3), Мы (2), код (3), и (1), это (3), Да (2) -> 6 слов
Assert(shortWords.Count == 6, $"Expected 6 short words, got {shortWords.Count}");

// 6. Регулярные выражения (вар. 8): время ЧЧ.ММ.СС и проверка корректности
string[] lines =
{
    "Смена 07.30.00 - 23.59.59, полночь 00.00.00.",
    "Ошибки: 24.00.00, 12.60.00, 12.00.60.",
    "Шум: 28.11.2026 и 192.168.10.20 и 10.20.30.40 и 1.23.45."
};
List<TimeMatchResult> times = Lab8Logic.FindTimesInLines(lines);
Assert(times.Count == 6, $"Expected 6 time candidates, got {times.Count}");
Assert(times[0].IsValid && times[0].RawValue == "07.30.00", "07.30.00 valid");
Assert(times[1].IsValid && times[1].RawValue == "23.59.59", "23.59.59 valid");
Assert(times[2].IsValid && times[2].RawValue == "00.00.00", "00.00.00 valid");
Assert(!times[3].IsValid && times[3].RawValue == "24.00.00", "24.00.00 invalid");
Assert(!times[4].IsValid && times[4].RawValue == "12.60.00", "12.60.00 invalid");
Assert(!times[5].IsValid && times[5].RawValue == "12.00.60", "12.00.60 invalid");

Console.WriteLine("ALL LAB 8 LOGIC TESTS PASSED!");
