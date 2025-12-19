using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Places.Infrastructure.Messaging
{
    public interface IBusService
    {
        void Publish<T>(T message);
    }
}
