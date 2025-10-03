using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using Data;

namespace Business
{
    public class BProduct
    {

        public DProduct data = new DProduct();

        public List<Product> Read()
        {
            return data.Read();
        }

        public void Create(Product product)
        {
            data.Create(product);
        }

        public void Update(Product product)
        {
            data.Update(product);
        }

        public void Delete(Product product)
        {
            data.Delete(product);
        }
    }
}
