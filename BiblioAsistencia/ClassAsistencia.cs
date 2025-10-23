using System;


namespace BiblioAsistencia
{
    public class ClassAsistencia
    {
        public void RegAsistencia()
        {
            string[] cursos = { "MS.Excel", "Ms.Access , Ms Word", "Ms.PowePoint", "AutoCAD", "Dinseño Grafico" };
            string cursoSeleccionado = "";
            int opcCurso;
            int asistio = 0, falto = 0, tarde = 0;
            int contador = 0;
            bool cursoValido = false;
            while (!cursoValido) 
            {
            



                {
                    Console.WriteLine("Curso que se tomara asistencia:");
                    for (int i = 0; i < cursos.Length; i++)
                    {
                        Console.WriteLine($"[{i + 1}]) {cursos[i]}");
                    }

                    Console.WriteLine("\nIngrese el numero del curso que se tomara lista");
                    string entrada = Console.ReadLine();

                    if (int.TryParse(entrada, out opcCurso) && opcCurso >= 1 && opcCurso <= cursos.Length)
                    {
                        cursoSeleccionado = cursos[opcCurso = 1];
                        cursoValido = true;
                    }
                    else
                    {
                        Console.WriteLine("\nCurso no valido, intente nuevamente");
                    }
                }


                Console.Clear();
                Console.WriteLine($"Curso que se tomara asistencia: {cursoSeleccionado}");
                Console.WriteLine(" [1] - Asistio");
                Console.WriteLine(" [2] - Falto");
                Console.WriteLine(" [3] - Tarde");

                while (contador < 15)
                {
                    Console.WriteLine("Ingrese una de las opciones mostradas (1-3), o 0 para terminar: ");
                    string entrada = Console.ReadLine();

                    if (int.TryParse(entrada, out int opcion))
                    {
                        if (opcion == 0) break;

                        switch (opcion)
                        {
                            case 1:
                                asistio++;
                                break;
                            case 2:
                                falto++;
                                break;
                            case 3:
                                tarde++;
                                break;
                            default:
                                Console.WriteLine("Opcion no valida.Intente de nuevo");
                                continue;
                        }

                        contador++;
                    }
                    else
                    {
                        Console.WriteLine("Entrada invalida.Intente nuevamenete");
                    }
                }

            }

            Console.Clear();
            Console.WriteLine("===Resultado de la asistencia===");
            Console.WriteLine($"Curso: {cursoSeleccionado}");
            Console.WriteLine($"Estudiantes de asistieron: {asistio}");
            Console.WriteLine($"Estudiantes que faltaron: {falto}");
            Console.WriteLine($"Estudiantes que llegaron tarde: {tarde}");
        }
    }
}
