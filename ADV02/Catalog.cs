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
        //Action<Product> is used because the delegate takes a Product and returns void 
        public void PrintReport(List<Product>products , Action<Product> ProductReportDelegate)
        {
            foreach (Product p in products)
            {
                ProductReportDelegate.Invoke(p);
            }

        }

        // Func<Product, string> is used because the delegate takes a Product and returns a transformed string.
        public List<string> TransformProducts(List<Product> products,Func<Product, string> TransformDelegate)
        {
            List<string> result = new List<string>();

            foreach (Product p in products)
            {
                result.Add(TransformDelegate.Invoke(p));
            }

            return result;
        }

       public string transformPrice(Product p)
        {
            if (p.Price > 100)
                return $"{p.Name }: Expensive!";
            else
                return $"{p.Name}: Affordable";
        }

        //  Predicate<Product> is used because the delegate takes a Product and returns bool
        public List<Product> FilterProducts(List<Product> products , Predicate<Product> FilterDelegate)
        {
            List<Product> result = new List<Product>();
            foreach (Product p in products)
            {
                if(FilterDelegate.Invoke(p))
                {
                    result.Add(p);
                }
            }

            return result;
        }


    }
}
