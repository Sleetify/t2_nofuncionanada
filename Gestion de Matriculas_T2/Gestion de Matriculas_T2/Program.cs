using System;
using Biblioteca_matriculas;
using BiblioAsistencia;

namespace Gestion_de_Matriculas_T2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MatriculayAsistencias Matricula = new MatriculayAsistencias();
            ClassAsistencia asistencia = new ClassAsistencia();
            string opc;
            do
            {
                Console.Write("------------------------------------------\n");
                Console.Write("     SISTEMA DE MATRICULA Y ASISTECIA     \n");
                Console.Write("------------------------------------------\n[A] - Matricula de empresas\n[B] - Matricula de Personas\n[C] - Registrar asistencia\n[S] - Salir del sistema");
                Console.Write("\n------------------------------------------");
                Console.Write("\nIngrese una opción: ");
                opc = Console.ReadLine().ToLower();

                switch (opc)
                {
                    case "A": Matricula.MatriculayAsistencia(); break;

                    case "B": Matricula.MatriculayAsistencia(); break;

                    case "C": asistencia.RegAsistencia(); break;

                    case "S": Console.Write("\nCerrando Sistema...!"); Console.ReadKey(); break;

                    default:
                        Console.Write("\nOpción incorrecta o no existente...");
                        return;
                }
                Console.Clear();
                Console.ReadKey();
            } while (opc != "S");
        }
    }
}
