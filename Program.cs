using OOP_Task3;
using System.Text;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var number = new DecimalNumber(255);
Console.WriteLine($"Десяткове: {number.Value}");
Console.WriteLine($"Двійкове: {number.ToBinary()}");
Console.WriteLine($"Вісімкове: {number.ToOctal()}");
Console.WriteLine($"Шістнадцяткове: {number.ToHex()}");
