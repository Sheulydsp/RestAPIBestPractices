using System;
using System.Collections.Generic;
using System.Text;

namespace RestAPIBestPractices.Domain.Entities
{
    public class BaseEntity
    {
        public int Id { get; private set; }
        private int CreatedBy { get; set; }
        private DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; private set; }
        public int? ModifiedBy { get; private set; }

        public BaseEntity(int id)
        {
            Id = id;
        }

        public BaseEntity()
        {
                
        }
    }
}
