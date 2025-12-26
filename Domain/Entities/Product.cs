using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Product
    {
        public Guid Id { get; set; }= Guid.NewGuid();
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public void DecreaseStock(int qty)
        {
            if (qty <= 0)
                throw new Exception("Quantity must be greater than zero.");
            if (Stock - qty < 0)
                throw new Exception("Not enough stock.");

            Stock -= qty;
        }
    }
}
