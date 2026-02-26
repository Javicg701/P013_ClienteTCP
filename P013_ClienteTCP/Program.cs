using System;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        string ip = "172.16.10.28";
        int puerto = 5000;

        TcpClient cliente = new TcpClient(ip, puerto);
        NetworkStream stream = cliente.GetStream();

        Console.WriteLine("Conectado al servidor");

        while (true)
        {
            Console.Write("Comando: ");
            string mensaje = Console.ReadLine();

            byte[] datos = Encoding.UTF8.GetBytes(mensaje);
            stream.Write(datos, 0, datos.Length);

            byte[] buffer = new byte[1024];
            int bytesLeidos = stream.Read(buffer, 0, buffer.Length);

            string respuesta = Encoding.UTF8.GetString(buffer, 0, bytesLeidos);
            Console.WriteLine("Servidor: " + respuesta);

            if (mensaje.ToUpper() == "SALIR")
                break;
        }

        cliente.Close();
        Console.WriteLine("Conexión cerrada");
    }
}