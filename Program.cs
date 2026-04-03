Console.WriteLine("+Escreva+");
Console.WriteLine("--Hackers usavam leet antes de virar modinha--");
string entrada = Console.ReadLine()!;
entrada = entrada.ToLower()!;

entrada = entrada.Replace("a", "4");
entrada = entrada.Replace("e", "3");
entrada = entrada.Replace("l", "1");
entrada = entrada.Replace("o", "0");
entrada = entrada.Replace("t", "7");
entrada = entrada.Replace("s", "5");


Console.WriteLine(entrada);