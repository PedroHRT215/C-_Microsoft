/*
Armazene e recupere dados usando valores literais e variáveis em C#

O que é um valor literal?

Valor constante que nunca é alterado.

Usar literais de inteiros

Se quiser exibir um valor numérico inteiro, deve se usar int. Um int literal não requer outros operadores como o string e char. 

Ex: */ 
Console.WriteLine(123);
//Saída: 123

/*Usar literais de ponto flutuante

- Um número de ponto flutuante é um número que contém uma decimal, por exemplo, 3.14159.
- O C# dá suporte para 3 tipos de dados para representar números decimais: float, double e decimal

Tipo de float             Precisão

float                     6-9 dígitos

double                    15-17 dígitos

decimal                   28-29 dígitos

Ex: */
Console.WriteLine(0.25F);

//saída: 0.25`

/*Usar literais de boolianos

- Usado para representar um valor é verdadeiro ou falso. Começará a ser usado quando começa a adicionar lógica de decisão.

Declarar Variáveis

O que é uma variável?

- É um container para armazenar um tipo de valor.
- As variáveis podem  mudar ou variar durante a execução do código, ou seja, podem ser atribuídas, lidas e alteradas.

Declarando uma variável

- Para declarar uma variável deve declarar o tipo dela, ou seja, se ela é int, string etc.
Após declarar o tipo, declara-se o nome da variável.
Ex: string primeiroNome;
- camelCase: estilo de escrita, usada para definir o nome da variável, onde a primeira palavra possuí a primeira letra em minúsculo, e cada palavra subsequente usará inicial em maiúsculo.
- Exemplo de criando, recuperando um valor armazenado na variável, reatribuindo um valor para a variável:
*/
string primeiroNome;

primeiroNome = "Bob"; //Primeiro valor

Console.WriteLine(primeiroNome); //Recuperando o valor

primeiroNome = "Pedro"; //Reatribuindo um valor

Console.WriteLine(primeiroNome);