# Calculator — C# Switch Expression & Pattern Matching

[![GitHub](https://img.shields.io/badge/GitHub-Calculator-blue?logo=github)](https://github.com/phmthnh/Calculator)

🔗 **Repo:** https://github.com/phmthnh/Calculator

Ung dung console C# minh hoa switch expression, pattern matching voi guard clause, va xu ly ngoai le chia cho 0.

## Tinh nang

- Nhap 2 so thuc (double) va phep toan (+, -, *, /, %)
- Tinh toan bang switch expression (C# 8+)
- Guard clause `when b == 0` bat loi chia / chia du cho 0
- Wildcard `_` bat phep toan khong hop le
- Ket qua luon hien thi dau cham thap phan (F2, InvariantCulture)

## Chay chuong trinh

```bash
dotnet run
```

## Test Cases

| a  | b | op | Ket qua                         |
|----|---|----|----------------------------------|
| 10 | 4 | +  | 14.00                            |
| 10 | 3 | -  | 7.00                             |
| 10 | 3 | *  | 30.00                            |
| 10 | 3 | /  | 3.33                             |
| 10 | 0 | /  | Loi: Khong the chia cho 0!       |
| 10 | 3 | %  | 1.00                             |
| 10 | 0 | %  | Loi: Khong the chia cho 0!       |
| 10 | 5 | ?  | Loi: Phep toan '?' khong hop le! |

## Ky thuat su dung

### Switch Expression

```csharp
double value = op switch
{
    '+'             => a + b,
    '-'             => a - b,
    '*'             => a * b,
    '/' when b == 0 => throw new DivideByZeroException(),
    '/'             => a / b,
    '%' when b == 0 => throw new DivideByZeroException(),
    '%'             => a % b,
    _               => throw new InvalidOperationException($"Phep toan '{op}' khong hop le!")
};
```

### Bat ngoai le

```csharp
catch (DivideByZeroException)
{
    return "Loi: Khong the chia cho 0!";
}
```

## Yeu cau

- .NET 8 SDK tro len: https://aka.ms/dotnet/download

## Cau truc

```
Calculator/
├── Program.cs          # Source code chinh
├── Calculator.csproj   # Project file
└── README.md
```
