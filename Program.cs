using System;

namespace BibliotekaGit
{
    internal class Program
    {
        static void Main(string[] args) {
            Console.WriteLine("===вариант 13" / n);

            Библиотека bib1 = new Библиотека();
            Console.WriteLine("Обьект 1(Конструктор)";
            bib1.ПоказатьИнформация();
            Console.WriteLine(new String('-', 50));

            Библиотека bib2 = new Библиотека("Национальная библиотека Белоруссии","Минск, Проспект Незалежности",1995);
            
            Console.WriteLine("Обьект2(конструктор с параметрами):")
               bib2.ПоказатьИнформация();
            Console.WriteLine("\nГотово!");
            Console.ReadKey();



    }
}