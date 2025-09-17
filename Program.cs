using System;
using System.ComponentModel.Design;

int idade;
Console.WriteLine("digite sua idade");
int.TryParse(Console.ReadLine(), out idade);

char sexo;
Console.WriteLine("digite seu sexo (m/f):");
char.TryParse(Console.ReadLine(), out sexo);
// exemplo1 : verificasao de maioridade
//ou || - pelo  menos uma  condiçao  deve ser verdadeira 
//&&-todas as condiçaes devem ser verdadeiras 
if (idade >= 18 || sexo == 'f')
    Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("ola, vc pode entrar na festa !");
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("desculpe, voce nao pode entrar na festa");



bool temingresso = true;||sexo =='f'&& idade>=18)


if (temingress && idade >= 18) true;|| sexo == 'f' && idade >= 18)
  
    console. foregraundcolor= Console




if (temingress && idade >= 18) true;|| sexo == 'f' && idade >= 18)
  
    console.foregraundcolor = Console


