using System;
using System.Collections.Generic;
using System.Text;

namespace RestAPIBestPractices.Domain.Entities.Products
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<SubCategory> Children { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
