//Desafio 1

Console.WriteLine("Hello, World!");

//Desafio 2

string text = "This is a text";
Console.WriteLine(text);

//Desafio 3

bool on = true;
if (on == true)
{
Console.WriteLine("Encendido " + on);
}

//Desafio 4

string pi = "3.1416";
Convert.ToSingle(pi);
Console.WriteLine(pi);

//Desafio 5

int number = -5;
if (number > 0)
{
    Console.WriteLine("El numero es positivo");
}
else 
{
    Console.WriteLine("El numero no es positivo");
}

//Desafio 6

int number2 = 0;

if (number2 > 0)
{
    Console.WriteLine("El numero es positivo");
}

else if (number2 < 0)
{
    Console.WriteLine("El numero no es positivo");
}

else
{
    Console.WriteLine("El numero es 0");
}

//Desafio 7

string name = "Juan";
int age = 30;
Console.WriteLine($"Hola, me llamo " + name + " y tengo " + age + " años");

//Desafio 8

for (int i = 0; i == 5; i++)
{
    Console.WriteLine($"el valor de i es :" + i);
}

//Desafio 9

string testo = "Hola Mundo";
Console.WriteLine(testo[0]);
Console.WriteLine(testo[testo.Length -1]);

//Desafio 10

List <int> list = [1,2,3];
list.Add(4);
Console.WriteLine(string.Join(", ", list));

//Desafio 11
List <int> listota = [1,2,3,4];
foreach (var item in listota)
{
    Console.WriteLine(item);
}