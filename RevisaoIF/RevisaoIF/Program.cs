// Execicios de If e Else

//int RestoDivisao;
//int numero;
//Console.Write("digite um numero: ");
//numero = Convert.ToInt32(Console.ReadLine());
//RestoDivisao = numero % 2;

//if (RestoDivisao == 0)
//{
//Console.WriteLine("Esse Numero é Par");
//}
//else
//{
//Console.WriteLine("Esse numero é Impar");
//}

//atividade 2
//Peça para o usuário informar a idade e mostre se ele é maior ou menor de idade.

//int idade;

//Console.Write("Informe a Idade do usuario: ");
//idade = Convert.ToInt32(Console.ReadLine());
//if (idade > 17)
//{ Console.WriteLine($"Usuario tem {idade} é maior de Idade!"); }
//else
//{ Console.WriteLine($"Usuario tem {idade} é menor de Idade!"); }



//atividade 3) Peça um número e informe se ele é positivo, negativo ou igual a zero.

//Console.Write("Informe um numero positivo ou negativo: ");
//int numero = Convert.ToInt32(Console.ReadLine());

//if (numero == 0)
//{ Console.WriteLine("O Numero é igual a ZERO!"); }
//else
//if (numero > 0) 
//{ Console.WriteLine("O Numero é positivo!"); }
//else
//{ Console.WriteLine("O Numero é negativo!"); }

//Crie uma senha fixa no programa e peça ao usuário para digitá-la.
//Mostre uma mensagem informando se a senha está correta ou incorreta.

//string senha1 = "1234567";

//Console.Write("Informe a sua senha: ");
//string senha2 = Console.ReadLine();

//if (senha1 == senha2)
//{ Console.WriteLine("Senha correta!"); }
//else
//{ Console.WriteLine("Senha incorreta!"); }


// atividade 5) Peça uma nota de 0 a 10 e mostre se o aluno foi aprovado ou reprovado


Console.Write("Informe a nota do aluno de 0 a 10: ");
int nota = Convert.ToInt32(Console.ReadLine());

if (nota >= 6)
{ Console.WriteLine("Aprovado!"); }
else
{ Console.WriteLine("Reprovado!"); }