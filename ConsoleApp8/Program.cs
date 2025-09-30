using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp8;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region PART01
            //Permissions p2 = (Permissions)23;
            //Console.WriteLine(p2);

            //Console.Write("Enter Number Of Day : ");
            //if (Enum.TryParse<WeekDays>(Console.ReadLine(), true, out WeekDays w))
            //{
            //    Console.WriteLine($"The Day Is : {w}");
            //}

            //Person p = new Person()
            //{
            //    Age = 20,
            //    Name = "Abdelaziz"
            //};
            //Console.WriteLine($"Name : {p.Name} Age : {p.Age}" );


            #endregion

            //PART 2
            #region Q1
            //Console.Write("Days Of The Week\n\n");
            //foreach(WeekDays w in Enum.GetValues(typeof(WeekDays)))
            //{
            //    Console.WriteLine(w + " ");
            //}
            #endregion

            #region Q2
            //Person[] p = new Person[3];
            //p[0].Name = "Abdelaziz";
            //p[0].Age = 20;

            //p[1].Name = "Tarek";
            //p[1].Age = 21;

            //p[2].Name = "Ahmad";
            //p[2].Age = 22;
            //int i = 0;
            //foreach (Person person in p)
            //{
            //    i++;
            //    Console.WriteLine($"Person {i} Details");
            //    Console.WriteLine($"Name : {person.Name}\nAge : {person.Age}");
            //    Console.WriteLine();
            //}
            #endregion

            #region Q3
            //Console.Write("Enter Season: ");
            //string s = Console.ReadLine();
            //if(Enum.TryParse<Season>(s, true, out Season ss))
            //{
            //    switch(ss)
            //    {
            //        case Season.Spring: Console.WriteLine("Months: March|April|May"); break;
            //        case Season.Winter: Console.WriteLine("Months: December|January|February"); break;
            //        case Season.Summer: Console.WriteLine("Months: June|July|August"); break;
            //        case Season.Autumn: Console.WriteLine("Months: September|October|November"); break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid Season.");
            //}
            #endregion

            #region Q4
            //Permissions p = Permissions.Delete | Permissions.Read | Permissions.Write;
            //if(p.HasFlag(Permissions.Read))
            //{
            //    Console.WriteLine("User Has Read Permissions.");
            //}
            //else
            //{
            //    Console.WriteLine("User Doesn't Have Read Permissions.");
            //}
            #endregion

            #region Q5
            //Console.Write("Enter Color: ");
            //string s = Console.ReadLine();

            //if(Enum.TryParse<Color>(s, true, out Color c))
            //{
            //    Console.WriteLine($"{c} Is Primary.");
            //}else
            //{
            //    Console.WriteLine($"{s} Is Not Primary.");
            //}
            #endregion

            #region Q6
            //Point p1 = new Point();
            //Point p2 = new Point();

            //Console.WriteLine("First Point Coordinates");
            //Console.Write("X : ");
            //p1.X = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Y : ");
            //p1.Y = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Second Point Coordinates");
            //Console.Write("X : ");
            //p2.X = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Y : ");
            //p2.Y = Convert.ToDouble(Console.ReadLine());

            //double d = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) - Math.Pow(p2.Y - p1.Y, 2));
            //Console.WriteLine($"Distance Between Two Points : {d}");
            #endregion

            #region Q7
            //Person[] p = new Person[3];
            //for (int i = 0; i < p.Length; i++)
            //{
            //    Console.WriteLine($"Enter Person {i+1}'s Details");
            //    Console.Write("Name : ");
            //    p[i].Name = Console.ReadLine();
            //    Console.Write("Age : ");
            //    p[i].Age = Convert.ToInt32(Console.ReadLine());
            //}
            //int oldest = p[0].Age;
            //for (int i = 0; i < p.Length; i++)
            //{
            //    if (p[i].Age > oldest)
            //    {
            //        oldest = p[i].Age;
            //    }
            //}
            //Console.Clear();
            //for (int i = 0; i < p.Length; i++)
            //{
            //    if (oldest == p[i].Age)
            //    {
            //        Console.WriteLine($"Oldest Person Is");
            //        Console.WriteLine($"Name : {p[i].Name}\nAge : {p[i].Age}");
            //    }
            #endregion
        }
    }
}
