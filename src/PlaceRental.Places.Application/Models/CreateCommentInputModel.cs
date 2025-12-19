using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Places.Application.Models
{
    public class CreateCommentInputModel
    {
        public int IdUser { get; set; }
        public string Comments { get; set; }
    }
}
