using System;

class Program {
    static void Main() {
        Console.Write("Nhap so thu nhat (a): ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Nhap so thu hai (b): ");
        double b = double.Parse(Console.ReadLine()!);

        Console.Write("Nhap phep toan (+, -, *, /, %): ");
        char op = Console.ReadLine()![0];

        string result = Calculate(a, b, op);
        Console.WriteLine($"Ket qua: {result}");
    }
    static string Calculate(double a, double b, char op) {
        try {
            double value = op switch {
                '+'                    => a + b,
                '-'                    => a - b,
                '*'                    => a * b,
                '/' when b == 0        => throw new DivideByZeroException(),
                '/' => a / b,
                '%' when b == 0        => throw new DivideByZeroException(),
                '%'                    => a % b,
                _                      => throw new InvalidOperationException($"Phep toan '{op}' khong hop le!")
            };
            return value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture); 
        }
        catch (DivideByZeroException) {
            return "Loi: Khong the chia cho 0!";
        }
        catch (InvalidOperationException ex) {
            return $"Loi: {ex.Message}";
        }
    }
}
