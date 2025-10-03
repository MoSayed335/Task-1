//problem 1 = calculate a count of small carpets of cleaning
//problem 2 = calculate a count of large carpets of cleaning
//problem 3 = calculate a smallcarpetsprice and largecarpetprice
//problem 4 = calculate TotalOrder
//problem 5 = calculate Total estimate 

using System.Numerics;

Console.WriteLine("Welcome to Islam's Carpet Cleaning Service!");
Console.WriteLine("Small catpet cleaning: 25$");
Console.WriteLine("Large carpet cleaning: 35$");
Console.WriteLine("tax rate: 6%");
Console.WriteLine("Estimates are valid for 30 days");
Console.WriteLine();
Console.WriteLine("*********************************************");
Console.WriteLine("Enter the number of small carpets to be cleaned:");
int smallcarpets = Convert.ToInt32(Console.ReadLine());  //Count of small carpets
Console.WriteLine("Enter the number of large carpet to be cleaned:");
int largcarpets = Convert.ToInt32(Console.ReadLine()); //count of large carpets
int smallcarpetsprice = 25;  //smallcarpetsprice
int largecarpetprice = 35;  //largecarpetprice
int TotalOrder = (smallcarpets * smallcarpetsprice) + (largcarpets * largecarpetprice);//total order price
double tax_rate = 0.06 * TotalOrder;//total tax_rate
double totalprice = TotalOrder + tax_rate;//total price
Console.WriteLine();
Console.WriteLine("===== Invoice Details =====");
Console.WriteLine($"Small carpets cost : {smallcarpets} * $25 = {smallcarpets * smallcarpetsprice:C}");
Console.WriteLine($"Large carpets cost : {largcarpets} * $35 = {largcarpets * largecarpetprice:C}");
Console.WriteLine($"Total cost : {smallcarpets * smallcarpetsprice} + {largcarpets * largecarpetprice} = {TotalOrder:C}");
Console.WriteLine($"tax rate : 0.06 * {TotalOrder} = {tax_rate:C}");
Console.WriteLine($"Total estimate : {TotalOrder + tax_rate} = {totalprice:C}");
Console.WriteLine("This estimate are valid for 30 days");