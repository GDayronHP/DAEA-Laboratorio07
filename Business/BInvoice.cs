using Data;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class BInvoice
    {
        private readonly DInvoice data = new DInvoice();

        public List<Invoice> Read()
        {
            return data.Read();
        }

        public void Create(Invoice invoice)
        {
            data.Create(invoice);
        }

        public void Update(Invoice invoice)
        {
            data.Update(invoice);
        }

        public void Delete(Invoice invoice)
        {
            data.Delete(invoice);
        }
    }
}
