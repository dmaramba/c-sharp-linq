using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LU1Theme3LINQG3
{
    internal class Student
    {
        public Student()
        {
            var studentModules = new[] //module table
              {
            new {StudentId="ST01" ,Code ="6212", Name="Programming 2B"},
            new {StudentId="ST01" ,Code ="6202", Name="Databases"},
            new {StudentId="ST02" ,Code ="6212", Name="Programming 2B"},
            new {StudentId="ST03" ,Code ="6211", Name="PHP"},
            new {StudentId="ST04" ,Code ="6211", Name="PHP"},
            new {StudentId="ST05" ,Code ="6210", Name="JAVA"},
           };

            var students = new[] //student table
            {
            new {StudentId="ST01" , Name="John"},
            new {StudentId="ST02" , Name="James"},
            new {StudentId="ST03" , Name="Tracy"},
            new {StudentId="ST04" , Name="Grace"},
            new {StudentId="ST05" , Name="Mercy"},
            };

            //display the student and the module name
            var result = from module in studentModules
                         join student in students
                         on module.StudentId equals student.StudentId
                         select new
                         {
                             StudentName = student.Name,
                             ModuleName = module.Name
                         };

            foreach (var student in result)
            {
                {
                    Console.WriteLine($"{student.StudentName} - {student.ModuleName} ");
                }
            }


            //display number of students per each module
            //Query syntax
            var result2 = (from module in studentModules
                           group module by module.Code into g
                           select new
                           {
                               ModuleCode = g.Key,
                               ModuleName = g.FirstOrDefault().Name,
                               Count = g.Count()
                           }).ToList();
            Console.WriteLine("Module by students (query syntax)");
            foreach (var item in result2)
            {
                Console.WriteLine($"{item.ModuleName} - {item.Count}");
            }


            //display number of students per each module
            //Method syntax
            var result3 = studentModules.GroupBy(x => x.Code)
                        .Select(x => new
                        {
                            Code = x.Key,
                            Name = x.FirstOrDefault().Name,
                            Count = x.Count()
                        }).ToList();

            Console.WriteLine("Module by students (method syntax)");
            foreach (var item in result3)
            {

                Console.WriteLine($"{item.Name} - {item.Count} ");

            }


        }
    }
}
