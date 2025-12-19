using PlaceRental.Places.Core.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Places.Core.Entities
{
    public abstract class BaseEntity
    {
        public BaseEntity()
        {
            CreatedAt = DateTime.Now;
            IsDeleted = false;

            Events = [];
        }

        public int Id { get; protected set; }
        public DateTime CreatedAt { get; private set; }
        public bool IsDeleted { get; private set; }
        public List<IEvent> Events { get; private set; }

        public void SetAsDeleted()
        {
            IsDeleted = true;
        }
    }
}
