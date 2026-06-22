using GenericPraktika.Data;
using GenericPraktika.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericPraktika.Services
{
    internal class BookService : BaseService<Book>, IBaseService<Book>, IBookService
    {
        public Book GetById(int id)
        {
            return AppDbContext<Book>.datas.Find(m => m.Id == id);
        }
    }
}
