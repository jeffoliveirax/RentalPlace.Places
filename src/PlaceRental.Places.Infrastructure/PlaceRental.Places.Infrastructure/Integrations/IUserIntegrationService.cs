using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Places.Infrastructure.Integrations
{
    public interface IUserIntegrationService
    {
        Task<UserIntegrationModel?> GetById(int id);
    }

    public class UserIntegrationModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
    }
}
