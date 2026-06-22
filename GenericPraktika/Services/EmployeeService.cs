using GenericPraktika.Data;
using GenericPraktika.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericPraktika.Services
{
    internal class EmployeeService : BaseService<Employee>, IBaseService<Employee>, IEmployeeService
    {
        public List<Employee> GetByName(string txt)
        {
            return AppDbContext<Employee>.datas.Where(k => k.Name.Contains(txt)).ToList();
        }
    }
}
