using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericPraktika.Data
{
    internal class AppDbContext<T>
    {
       public static List<T> datas = [];
    }
}
