using System;
using System.Collections.Generic;
using System.Text;

namespace RestAPIBestPractices.Domain.Entities.Products
{
    public class Brand : BaseEntity
    {
        public Brand() : base()
        {
        }

        public Brand(int id) : base(id)
        {
        }

        public string Name { get; set; }
        public string LogoUrl { get; set; }

        public int? ParentSubCategoryId { get; set; }
        public SubCategory ParentSubCategory { get; set; }

        public bool IsActive { get; set; }
    }
}
