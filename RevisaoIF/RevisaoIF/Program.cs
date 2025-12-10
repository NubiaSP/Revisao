// Execicios de If e Else

int RestoDivisao;
int numero;
Console.Write("digite um numero: ");
numero = Convert.ToInt32(Console.ReadLine());
RestoDivisao = numero % 2;

if (RestoDivisao == 0)
{
    Console.WriteLine("Esse Numero é Par");
}
else
{
    Console.WriteLine("Esse numero é Impar");   
}
    
