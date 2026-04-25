using System;
using System.Collections.Generic;
using System.Text;

namespace RestAPIBestPractices.Domain.Entities.Products
{
    public class SubCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int? ParentCategoryId { get; set; } // for nested categories
        public Category ParentCategory { get; set; }

        public ICollection<Brand> Brands { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
