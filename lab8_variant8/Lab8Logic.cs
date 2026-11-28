using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab8
{
    public record TimeMatchResult(int LineNumber, string RawValue, bool IsValid, string Reason);

    public static class Lab8Logic
    {
        // Задание 1: Z(A) = cos(A) + sin(A) + cos(3A) + sin(3A)
        public static double CalculateZ(double a)
        {
            return Math.Cos(a) + Math.Sin(a) + Math.Cos(3.0 * a) + Math.Sin(3.0 * a);
        }

        public static bool TryParseDoubleFlexible(string text, out double value)
        {
            string normalized = text.Trim().Replace(',', '.');
            return double.TryParse(
                normalized,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value
            ) && double.IsFinite(value);
        }

        // Задание 2: сумма цифр натурального числа
        public static int SumOfDigits(ulong n)
        {
            int sum = 0;
            while (n != 0)
            {
                sum += (int)(n % 10);
                n /= 10;
            }
            return sum;
        }

        // Задание 3 (вариант 8):
        // Вещественный массив, случайное заполнение, сортировка вставками,
        // минимальный среди положительных элементов.
        public static double[] GenerateRandomDoubles(int n, double min = -50.0, double max = 50.0, Random? random = null)
        {
            if (n <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(n), "Количество элементов должно быть положительным");
            }

            Random rnd = random ?? Random.Shared;
            double[] result = new double[n];
            for (int i = 0; i < n; i++)
            {
                result[i] = Math.Round(min + rnd.NextDouble() * (max - min), 2);
            }
            return result;
        }

        public static double[] InsertionSort(double[] source)
        {
            double[] arr = (double[])source.Clone();
            for (int i = 1; i < arr.Length; i++)
            {
                double key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
            return arr;
        }

        public static double? FindMinPositive(double[] arr)
        {
            double? minPositive = null;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > 0 && (minPositive == null || arr[i] < minPositive.Value))
                {
                    minPositive = arr[i];
                }
            }
            return minPositive;
        }

        // Задание 4 (вариант 8):
        // Поменять местами первый и последний элементы каждой строки целочисленной матрицы.
        public static int[,] SwapFirstAndLastInRows(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] result = (int[,])matrix.Clone();

            if (cols <= 1)
            {
                return result;
            }

            for (int i = 0; i < rows; i++)
            {
                int temp = result[i, 0];
                result[i, 0] = result[i, cols - 1];
                result[i, cols - 1] = temp;
            }
            return result;
        }

        // Задание 5 (вариант 8):
        // Определить количество слов, состоящих не более чем из 4 букв.
        // Используем String и StringBuilder.
        public static List<string> ExtractShortWords(string text, int maxLength = 4)
        {
            List<string> shortWords = new List<string>();
            if (string.IsNullOrWhiteSpace(text))
            {
                return shortWords;
            }

            string[] tokens = text.Split(
                new[] { ' ', '\t', '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries
            );

            StringBuilder cleanWord = new StringBuilder();
            foreach (string token in tokens)
            {
                cleanWord.Clear();
                foreach (char ch in token)
                {
                    if (char.IsLetter(ch) || ch == '-')
                    {
                        cleanWord.Append(ch);
                    }
                }

                // Убираем дефисы по краям (например, одиночное тире "-")
                string word = cleanWord.ToString().Trim('-');
                int letterCount = 0;
                foreach (char ch in word)
                {
                    if (char.IsLetter(ch))
                    {
                        letterCount++;
                    }
                }

                if (letterCount > 0 && letterCount <= maxLength)
                {
                    shortWords.Add(word);
                }
            }

            return shortWords;
        }

        // Задание 6 (вариант 8):
        // Поиск времени в формате ЧЧ.ММ.СС и проверка его корректности.
        // Исключаем склейку с более длинными числами, датами (DD.MM.YYYY) и IP (10.20.30.40),
        // но разрешаем точку в конце предложения (например, "23.59.59.").
        private static readonly Regex TimeCandidateRegex =
            new Regex(@"(?<![\d.])(\d{2})\.(\d{2})\.(\d{2})(?!\d|\.\d)", RegexOptions.Compiled);

        public static bool IsValidTime(int hours, int minutes, int seconds, out string reason)
        {
            if (hours < 0 || hours > 23)
            {
                reason = $"некорректные часы ({hours:D2}, допустимо 00–23)";
                return false;
            }
            if (minutes < 0 || minutes > 59)
            {
                reason = $"некорректные минуты ({minutes:D2}, допустимо 00–59)";
                return false;
            }
            if (seconds < 0 || seconds > 59)
            {
                reason = $"некорректные секунды ({seconds:D2}, допустимо 00–59)";
                return false;
            }

            reason = "корректное время";
            return true;
        }

        public static List<TimeMatchResult> FindTimesInLines(IEnumerable<string> lines)
        {
            List<TimeMatchResult> results = new List<TimeMatchResult>();
            int lineNumber = 0;

            foreach (string line in lines)
            {
                lineNumber++;
                Match m = TimeCandidateRegex.Match(line);
                while (m.Success)
                {
                    int hh = int.Parse(m.Groups[1].Value);
                    int mm = int.Parse(m.Groups[2].Value);
                    int ss = int.Parse(m.Groups[3].Value);

                    bool valid = IsValidTime(hh, mm, ss, out string reason);
                    results.Add(new TimeMatchResult(lineNumber, m.Value, valid, reason));

                    m = m.NextMatch();
                }
            }

            return results;
        }
    }
}
