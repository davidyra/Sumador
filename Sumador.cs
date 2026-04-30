Console.WriteLine("Ingrese numeros aleatorios: ");
string descripcion = Console.ReadLine();

double suma = 0;
double numero;

while (true)
{
    Console.WriteLine("Ingrese un número -99 para terminar, de otro modo siga agregando numeros: ");
    numero = double.Parse(Console.ReadLine());
    
    if (numero == -99)
        break;
    
    suma += numero;
}
Console.WriteLine($"Descripción: {descripcion}");
Console.WriteLine($"Total: {suma}");
Console.WriteLine("Presione cualquier tecla para salir");
Console.ReadKey();