using System;
using System.Collections.Generic;
using System.Text;

namespace RestAPIBestPractices.Domain.Entities.Products
{
    public class Brand
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LogoUrl { get; set; }

        public int? ParentSubCategoryId { get; set; } // for nested categories
        public SubCategory ParentSubCategory { get; set; }

        public bool IsActive { get; set; }
    }
}
