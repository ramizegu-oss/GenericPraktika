using GenericPraktika.Model;
using GenericPraktika.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericPraktika.Controller
{
    
    internal class EmployeeControll
    {
        private readonly EmployeeService _empser;
        public EmployeeControll()
        {
            _empser = new();
        }

        public void ShowByName()
        {
            Console.WriteLine("Input Name:");
            string input = Console.ReadLine();
            foreach (var item in _empser.GetByName(input))
            {
                Console.WriteLine($"Name: {item.Name} | Id: {item.Id} | Age {item.Age}");
            }
        }
        public void Create()
        {
            Console.WriteLine("Name :");
            string name = Console.ReadLine();

            Console.WriteLine("Input Age:");
            int age = int.Parse(Console.ReadLine());

            Employee emp = new();
            emp.Name = name;
            emp.Age = age;

            _empser.Create(emp);
        }
        public void ShowAll()
        {

            foreach (var item in _empser.GetAll())
            {
                Console.WriteLine($"Name: {item.Name} | Id: {item.Id} | Age {item.Age}");
            }
        }
    }
}
