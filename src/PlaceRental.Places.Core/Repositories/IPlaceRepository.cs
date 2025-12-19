using PlaceRental.Places.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Places.Core.Repositories
{
    public interface IPlaceRepository
    {
        List<Place>? GetAllAvailable(string search, DateTime startDate, DateTime endDate);
        Place? GetById(int id);
        int Add(Place place);
        void Update(Place place);
        void AddAmenity(PlaceAmenity amenity);
        void Delete(Place place);
    }
}
