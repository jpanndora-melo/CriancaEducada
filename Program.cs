string palavraCensurada = "&$#@!";
string fraseDigitada, fraseCensurada;

Console.Write("Digite uma frase: ");
fraseDigitada = Console.ReadLine()!;

fraseCensurada = fraseDigitada.Replace("boboca", palavraCensurada)
                                 .Replace("piranha", palavraCensurada)
                                 .Replace("chato", palavraCensurada);
Console.WriteLine("Frase censurada: " + fraseCensurada);


