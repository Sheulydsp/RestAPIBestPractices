using System;
using System.Collections.Generic;
using System.Text;

namespace RestAPIBestPractices.Domain.Entities.Products
{
    public class Category : BaseEntity
    {
        public Category() : base()
        {
                
        }

        public Category(int id) : base(id)
        {

        }

        public string Name { get; set; }

        public ICollection<SubCategory> Children { get; set; }

        public bool IsActive { get; set; }
    }
}
