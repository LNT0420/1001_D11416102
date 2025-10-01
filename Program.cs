// See https://aka.ms/new-console-template for more information

using System;

class Program
{
    static void Main()
    {
        // 1. int 整數型別
        int age = 20;
        Console.WriteLine($"1. int: {age}");

        // 2. double 浮點型別
        double height = 175.5;
        Console.WriteLine($"2. double: {height}");

        // 3. float 浮點型別
        float weight = 65.2f;
        Console.WriteLine($"3. float: {weight}");

        // 4. char 字元型別
        char grade = 'A';
        Console.WriteLine($"4. char: {grade}");

        // 5. string 字串型別
        string name = "王小明";
        Console.WriteLine($"5. string: {name}");

        // 6. bool 布林型別
        bool isStudent = true;
        Console.WriteLine($"6. bool: {isStudent}");

        // 7. long 長整數型別
        long population = 23000000;
        Console.WriteLine($"7. long: {population}");

        // 8. short 短整數型別
        short temperature = -5;
        Console.WriteLine($"8. short: {temperature}");

        // 9. uint 無號整數型別
        uint score = 100;
        Console.WriteLine($"9. uint: {score}");

        // 10. ulong 無號長整數型別
        ulong distance = 384400000;
        Console.WriteLine($"10. ulong: {distance}");

        // 11. ushort 無號短整數型別
        ushort level = 65535;
        Console.WriteLine($"11. ushort: {level}");

        // 12. byte 位元組型別
        byte b = 255;
        Console.WriteLine($"12. byte: {b}");

        // 13. sbyte 型別
        sbyte sb = -128;
        Console.WriteLine($"13. sbyte: {sb}");

        // 14. decimal 型別
        decimal price = 99.99m;
        Console.WriteLine($"14. decimal: {price}");

        // 15. 變數宣告與初始化
        int x = 10;
        Console.WriteLine($"15. 宣告與初始化: {x}");

        // 16. 變數只宣告不初始化
        int y;
        y = 20;
        Console.WriteLine($"16. 宣告後賦值: {y}");

        // 17. 常數宣告
        const double Pi = 3.14159;
        Console.WriteLine($"17. 常數 Pi: {Pi}");

        // 18. 變數命名規則
        int studentAge = 18;
        Console.WriteLine($"18. 命名規則: {studentAge}");

        // 19. 變數可以重新賦值
        int number = 5;
        number = 10;
        Console.WriteLine($"19. 重新賦值: {number}");

        // 20. 變數運算
        int sum = 1 + 2;
        Console.WriteLine($"20. 運算: {sum}");

        // 21. 字串串接
        string fullName = "王" + "小明";
        Console.WriteLine($"21. 字串串接: {fullName}");

        // 22. 字串插值
        string info = $"姓名: {name}, 年齡: {age}";
        Console.WriteLine($"22. 字串插值: {info}");

        // 23. 轉型 int 轉 double
        int a = 7;
        double b2 = a;
        Console.WriteLine($"23. int 轉 double: {b2}");

        // 24. double 轉 int (強制轉型)
        double c = 8.9;
        int d = (int)c;
        Console.WriteLine($"24. double 轉 int: {d}");

        // 25. 變數作用域
        {
            int localVar = 100;
            Console.WriteLine($"25. 區域變數: {localVar}");
        }

        // 26. 變數自增
        int counter = 0;
        counter++;
        Console.WriteLine($"26. 自增: {counter}");

        // 27. 變數自減
        counter--;
        Console.WriteLine($"27. 自減: {counter}");

        // 28. 變數加法
        int add = 5;
        add += 3;
        Console.WriteLine($"28. 加法: {add}");

        // 29. 變數減法
        int sub = 10;
        sub -= 4;
        Console.WriteLine($"29. 減法: {sub}");

        // 30. 變數乘法
        int mul = 6;
        mul *= 2;
        Console.WriteLine($"30. 乘法: {mul}");

        // 31. 變數除法
        int div = 12;
        div /= 3;
        Console.WriteLine($"31. 除法: {div}");

        // 32. 變數餘數
        int mod = 10 % 3;
        Console.WriteLine($"32. 餘數: {mod}");

        // 33. 變數比較
        bool isEqual = (age == 20);
        Console.WriteLine($"33. 比較: {isEqual}");

        // 34. 變數不等
        bool isNotEqual = (age != 18);
        Console.WriteLine($"34. 不等: {isNotEqual}");

        // 35. 變數大於
        bool isGreater = (age > 15);
        Console.WriteLine($"35. 大於: {isGreater}");

        // 36. 變數小於
        bool isLess = (age < 25);
        Console.WriteLine($"36. 小於: {isLess}");

        // 37. 變數大於等於
        bool isGreaterOrEqual = (age >= 20);
        Console.WriteLine($"37. 大於等於: {isGreaterOrEqual}");

        // 38. 變數小於等於
        bool isLessOrEqual = (age <= 20);
        Console.WriteLine($"38. 小於等於: {isLessOrEqual}");

        // 39. 變數邏輯運算
        bool logic = (age > 18) && isStudent;
        Console.WriteLine($"39. 邏輯運算: {logic}");

        // 40. 變數或運算
        bool orLogic = (age < 18) || isStudent;
        Console.WriteLine($"40. 或運算: {orLogic}");

        // 41. 變數非運算
        bool notLogic = !isStudent;
        Console.WriteLine($"41. 非運算: {notLogic}");

        // 42. 變數型別推斷 var
        var city = "台北";
        Console.WriteLine($"42. var 型別推斷: {city}");

        // 43. 變數型別推斷 var (int)
        var year = 2024;
        Console.WriteLine($"43. var int: {year}");

        // 44. 變數型別推斷 var (double)
        var pi = 3.14;
        Console.WriteLine($"44. var double: {pi}");

        // 45. 變數型別推斷 var (bool)
        var isOpen = false;
        Console.WriteLine($"45. var bool: {isOpen}");

        // 46. 變數型別推斷 var (char)
        var symbol = '@';
        Console.WriteLine($"46. var char: {symbol}");

        // 47. 變數型別推斷 var (decimal)
        var money = 1000.5m;
        Console.WriteLine($"47. var decimal: {money}");

        // 48. 變數型別推斷 var (long)
        var bigNumber = 123456789L;
        Console.WriteLine($"48. var long: {bigNumber}");

        // 49. 變數型別推斷 var (float)
        var smallNumber = 0.123f;
        Console.WriteLine($"49. var float: {smallNumber}");

        // 50. 變數型別推斷 var (byte)
        var byteValue = (byte)200;
        Console.WriteLine($"50. var byte: {byteValue}");
    }
}