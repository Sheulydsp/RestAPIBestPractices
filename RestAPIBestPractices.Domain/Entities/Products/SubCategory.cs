using System;
using System.Collections.Generic;
using System.Text;

namespace RestAPIBestPractices.Domain.Entities.Products
{
    // 1. Inherit from BaseEntity
    public class SubCategory : BaseEntity
    {
        // 2. Add Constructors to match Category pattern
        public SubCategory() : base()
        {
        }

        public SubCategory(int id) : base(id)
        {
        }

        public string Name { get; set; }

        public int? ParentCategoryId { get; set; }
        public Category ParentCategory { get; set; }

        public ICollection<Brand> Brands { get; set; }

        public bool IsActive { get; set; }

        // Note: 'Id' and 'CreatedAt' are removed because they come from BaseEntity
    }
}