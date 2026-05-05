using System.ComponentModel.Design;

internal class Program
{
    private static void Main(string[] args)
    {
        double saldo = 1000;
            int intentos = 0;
            int pincorrecto = 1234;
        int pin;
        //validacion de pin 
        while (intentos<3)
        {
            Console.WriteLine("Ingrese su PIN");
            if (int.TryParse(Console.ReadLine(), out pin)) 
            {
                if (pin==pincorrecto)
                {
                    Console.WriteLine("Acceso concedido!!!");
                    int opcion = 0;
                    while (opcion!=4)
                    {
                        Console.WriteLine("===================");
                        Console.WriteLine("       MENU PRICIPAL     ");
                        Console.WriteLine("1-Consultar saldo");
                        Console.WriteLine("2-Depositar Dinero");
                        Console.WriteLine("3-Retirar Dinero");
                        Console.WriteLine("4-salir");
                        Console.WriteLine("===================");
                        Console.WriteLine("Diguite una opcion:[]");
                        int.TryParse(Console.ReadLine(), out opcion);   
                        switch(opcion)
                        {
                            case 1:
                                break;
                            case 2:
                                break;
                            case 3:
                                break;
                            case 4:
                                Console.WriteLine("Gracias por usar el cajero");
                                break;
                            default:
                                Console.WriteLine("Opcion invalida");

           


                    }
                }
                else
                {
                    intentos++;
                    Console.WriteLine("PIN incorrecto,intentos" + intentos + "de3\n");
                }
            }
            else
            {
                Console.WriteLine("Diguite un PIN valido");
            }

        }
        //bloqueo de mi tarjeta
        Console.WriteLine("Tarjeta Bloqueada, \nDemasiado intentos fallidos!!");
        Console.ReadKey();
    }
}