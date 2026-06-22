using GenericPraktika.Data;
using GenericPraktika.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericPraktika.Services
{
    internal class BaseService<T> : IBaseService<T> where T:BaseEntity
    {
        int id = 1;
        public void Create(T data)
        {
            data.Id = id++;
            AppDbContext<T>.datas.Add(data);
            Console.WriteLine("Succes!");
        }

        public List<T> GetAll()
        {
            return AppDbContext<T>.datas;
        }
    }
}
