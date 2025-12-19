using PlaceRental.Places.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Places.Application.Services
{
    public interface IPlaceService
    {
        ResultViewModel Delete(int id);
        ResultViewModel<List<PlaceViewModel>> GetAllAvailable(string search, DateTime startDate, DateTime endDate);
        ResultViewModel<PlaceDetailsViewModel?> GetById(int id);
        Task<ResultViewModel<int>> Insert(CreatePlaceInputModel model);
        ResultViewModel InsertAmenity(int id, CreatePlaceAmenityInputModel model);
        ResultViewModel Update(int id, UpdatePlaceInputModel model);
    }
}
