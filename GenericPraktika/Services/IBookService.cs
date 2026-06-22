using GenericPraktika.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericPraktika.Services
{
    internal interface IBookService : IBaseService<Book>
    {
        public Book GetById(int id);
    }
}
