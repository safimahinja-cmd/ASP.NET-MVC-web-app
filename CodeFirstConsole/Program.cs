using System;
using System.Data.Entity;

namespace CodeFirstConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new SchoolContext())
            {
                var student = new Student { Name = "John Doe" };
                db.Students.Add(student);
                db.SaveChanges();

                Console.WriteLine("Saved student with Id = " + student.Id);
            }

            Console.WriteLine("Done. Press any key to exit.");
            Console.ReadKey();
        }
    }
}
