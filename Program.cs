Console.WriteLine("===============================================");
Console.WriteLine("  Welcome to Islam's Carpet Cleaning Service");
Console.WriteLine("===============================================");


Console.Write("How many small carpets do you want to clean: ");
int smallCarpets = Convert.ToInt32(Console.ReadLine());
Console.Write("How many large carpets do you want to clean: ");
int largeCarpets = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("#### Your recite ####");
Console.WriteLine("250 per small");
Console.WriteLine("350 per large");
Console.WriteLine("=============");

int cost = 250 * smallCarpets + 350 * largeCarpets;
int tax = cost * 14 / 100;

Console.WriteLine($"Cost = {cost}");
Console.WriteLine($"Tax = {tax}");
Console.WriteLine($"Total estimate = {tax + cost}");
Console.WriteLine("This estimate is valid for 30 days");
