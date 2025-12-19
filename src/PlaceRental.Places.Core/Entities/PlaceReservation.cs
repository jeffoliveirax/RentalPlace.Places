using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Places.Core.Entities
{
    public class PlaceReservation : BaseEntity
    {
        protected PlaceReservation() { }
        public PlaceReservation(int idUser, int idPlace, DateTime startDate, DateTime endDate, string comments)
            : base()
        {
            IdUser = idUser;
            IdPlace = idPlace;
            StartDate = startDate;
            EndDate = endDate;
        }

        public int IdUser { get; private set; }
        public User User { get; set; }
        public int IdPlace { get; private set; }
        public Place Place { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
    }
}
