using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Places.Application.Models
{
    public class UpdatePlaceInputModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal DailyPrice { get; set; }
    }
}
