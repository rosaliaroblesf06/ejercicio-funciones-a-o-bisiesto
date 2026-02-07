Console.Write("Ingrese un año: ");
string texto = Console.ReadLine();
int año = int.Parse(texto);

if (año % 4 == 0)
{
    Console.WriteLine("Es bisiesto");
}
else
{
    Console.WriteLine("No es bisiesto");
}
