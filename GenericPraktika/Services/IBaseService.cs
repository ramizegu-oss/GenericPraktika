using GenericPraktika.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericPraktika.Services
{
    internal interface IBaseService<T> where T:BaseEntity
    {
        public void Create(T data);
        public List<T> GetAll();
    }
}
