using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_matriculas
{
    public class MatriculayAsistencias
    {
        public void MatriculayAsistencia()
        {
            string opcion;
            int costo = 0, total = 0;
            int participantes;
           
           Console.WriteLine("Sistemas de Matriculas: ");
           string curso = ("Ms. Excel, Ms. Word, Ms. Power Point, Autocard, Diseño Grafico");
           Console.WriteLine("[A] - Ms.Excel - 220");
           Console.WriteLine("[B] - Ms.Acces - 300");
           Console.WriteLine("[C] - Ms.Word - 130");
           Console.WriteLine("[D] - Ms.Power Point - 120");
           Console.WriteLine("[E] - AutoCAD - 250");
           Console.WriteLine("[F] - DIseño Grafico - 200");
           Console.WriteLine("Ingrese un curso : ");
           opcion = Console.ReadLine();
          
            switch (opcion)
            {
             case "A":
                    curso = "Ms.Excel";
                    costo = 220;
                    break;
             case "B":
                    curso = "Ms.Acces";
                    costo = 300;
                    break;     
             case "C":
                    curso = "Ms.Word";
                    costo = 130;
                    break;
             case "D":
                    curso = "Ms.Power Point";
                    costo = 120;
                    break;
             case "E":
                    curso = "AutoCAD";
                    costo = 250;
                    break;
             case "F":
                    curso = "Diseño Grafico";
                    costo = 200;
                    break;
             default:
                    Console.WriteLine("Opcion Invalida");
                    break;
            }
            Console.WriteLine("\nIngrese cantidad de particpantes: ");
            participantes = int.Parse(Console.ReadLine());
            total = costo * participantes;
            Console.WriteLine($"Curso seleccionado:{curso} ");
            Console.WriteLine($"Costo de participante: {costo} ");
            Console.WriteLine("Cantidad de participantes :");
            Console.WriteLine("TOTAL A PAGAR: ");
        }
    }
}
