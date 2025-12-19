using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Places.Core.ValueObjects
{
    public record Address(string Street, string ZipCode, string City, string State, string Country)
    {
        public string GetFullAddress()
            => $"{Street}, {ZipCode}, {City}, {State}, {Country}";
    }
}
