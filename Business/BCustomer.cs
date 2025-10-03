using Data;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class BCustomer
    {
        public DCustomer data = new DCustomer();

        public List<Customer> Read()
        {
            return data.Read();
        }

        public void Create(Customer Customer)
        {
            data.Create(Customer);
        }

        public void Update(Customer Customer)
        {
            data.Update(Customer);
        }

        public void Delete(Customer Customer)
        {
            data.Delete(Customer);
        }
    }
}
