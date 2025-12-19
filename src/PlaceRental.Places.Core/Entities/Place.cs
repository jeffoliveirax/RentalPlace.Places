using PlaceRental.Places.Core.Enums;
using PlaceRental.Places.Core.Events;
using PlaceRental.Places.Core.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Places.Core.Entities
{
    public class Place : BaseEntity
    {
        protected Place() { }
        public Place(string title, string description, decimal dailyPrice, Address address, int allowedNumberPerson, bool allowPets, User user)
            : base()
        {
            Title = title;
            Description = description;
            DailyPrice = dailyPrice;
            Address = address;
            AllowedNumberPerson = allowedNumberPerson;
            AllowPets = allowPets;
            User = user;
            CreatedBy = user.Id;

            Status = PlaceStatus.Active;

            Reservations = [];
            Amenities = [];
        }

        public string Title { get; private set; }
        public string Description { get; private set; }
        public decimal DailyPrice { get; private set; }
        public Address Address { get; private set; }
        public int AllowedNumberPerson { get; private set; }
        public bool AllowPets { get; private set; }
        public int CreatedBy { get; private set; }
        public PlaceStatus Status { get; private set; }
        public User User { get; set; }
        public List<PlaceReservation> Reservations { get; private set; }
        public List<PlaceAmenity> Amenities { get; private set; }

        public void Update(string title, string description, decimal dailyPrice)
        {
            Title = title;
            Description = description;
            DailyPrice = dailyPrice;

            Events.Add(new PlaceUpdated(Id, Title));
        }
    }
}
