using GenericPraktika.Model;
using GenericPraktika.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericPraktika.Controller
{
    internal class BookContoller
    {
        private readonly BookService _service;
        public BookContoller()
        {
            _service = new();
        }

        public void Create()
        {
            Console.WriteLine("Name :");
            string name = Console.ReadLine();

            Book book = new();
            book.Name = name;

            _service.Create(book);
        }

        public void ShowAll()
        {
            foreach (var item in _service.GetAll())
            {
                Console.WriteLine($"Name: {item.Name} | Id: {item.Id}");
            }
        }

        public void ShowById()
        {
            Console.WriteLine("input id:");
            int id = int.Parse(Console.ReadLine());
            var res = _service.GetById(id);
            Console.WriteLine($"Name: {res.Name} | Id: {res.Id}");
        }
        
        
    }
}
