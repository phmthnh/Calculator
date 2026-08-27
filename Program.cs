using System;

class Program
{
    static void Main()
    {
        Console.Write("Nhập số thứ nhất (a): ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Nhập số thứ hai  (b): ");
        double b = double.Parse(Console.ReadLine()!);

        Console.Write("Nhập phép toán (+, -, *, /, %): ");
        char op = Console.ReadLine()![0];

        string result = Calculate(a, b, op);
        Console.WriteLine($"Kết quả: {result}");
    }

    // ──────────────────────────────────────────────
    //  Switch expression + pattern matching + guard
    // ──────────────────────────────────────────────
    static string Calculate(double a, double b, char op)
    {
        try
        {
            double value = op switch
            {
                '+'                    => a + b,
                '-'                    => a - b,
                '*'                    => a * b,
                '/' when b == 0        => throw new DivideByZeroException(),
                '/' => a / b,
                '%' when b == 0        => throw new DivideByZeroException(),
                '%'                    => a % b,
                _                      => throw new InvalidOperationException($"Phép toán '{op}' không hợp lệ!")
            };

            return value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);   // 2 chữ số thập phân, luôn dùng dấu chấm
        }
        catch (DivideByZeroException)
        {
            return "Lỗi: Không thể chia cho 0!";
        }
        catch (InvalidOperationException ex)
        {
            return $"Lỗi: {ex.Message}";
        }
    }
}
