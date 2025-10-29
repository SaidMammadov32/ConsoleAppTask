using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Assistant: Manager
    {
        public Employee GetFeedBack (Employee employee)
        {
            if (employee.IsSuccessful)
            {
                return GetPromotion(employee);
            }
            else Console.WriteLine("Promotion yoxdur");
            return employee;
        }
    }
}
