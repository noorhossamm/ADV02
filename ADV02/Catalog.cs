using System;
using System.Collections.Generic;
using System.Text;

namespace ADV02
{
    internal class Catalog
    {
        // Func delegate was used to take Product type and return bool
        public List<Product> SearchProducts(List<Product> products, Func<Product, bool> SearchDelegate)
        {
            List<Product> result = new List<Product>();
            foreach (Product p in products)
            {
                if (SearchDelegate.Invoke(p))
                {
                    result.Add(p);
                }

            }
            return result;

        }

    }
}
