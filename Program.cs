using Desafio3.Models;

Console.WriteLine("---Teste com Nokia---");
Smartphone nokia1 = new Nokia(numero: "123456789", modelo: "Nokia Tijolão", imei: "123456789012345", memoria: 128);
nokia1.Ligar();
nokia1.ReceberLigacao();
nokia1.InstalarAplicativo("Orkut");

Console.WriteLine("------------------------------");

Console.WriteLine("---Teste com Iphone---");
Smartphone iphone1 = new Iphone(numero: "987654321", modelo: "iPhone 16", imei: "987654321098765", memoria: 256);
iphone1.Ligar();
iphone1.ReceberLigacao();
iphone1.InstalarAplicativo("WhatsApp");