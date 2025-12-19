using PlaceRental.Places.Application.Models;
using PlaceRental.Places.Core.Entities;
using PlaceRental.Places.Core.Repositories;
using PlaceRental.Places.Core.ValueObjects;
using PlaceRental.Places.Infrastructure.Integrations;
using PlaceRental.Places.Infrastructure.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Places.Application.Services
{
    public class PlaceService : IPlaceService
    {
        private readonly IPlaceRepository _placeRepository;
        private readonly IBusService _bus;
        private readonly IUserIntegrationService _userIntegrationService;

        public PlaceService(IPlaceRepository placeRepository, IBusService bus, IUserIntegrationService userIntegrationService)
        {
            _placeRepository = placeRepository;
            _bus = bus;
            _userIntegrationService = userIntegrationService;
        }

        public ResultViewModel Delete(int id)
        {
            var place = _placeRepository.GetById(id);

            if (place is null)
            {
                return ResultViewModel.Error("Not found");
            }

            place.SetAsDeleted();

            _placeRepository.Delete(place);

            return ResultViewModel.Success();
        }

        public ResultViewModel<List<PlaceViewModel>> GetAllAvailable(string search, DateTime startDate, DateTime endDate)
        {
            var availablePlaces =
                _placeRepository.GetAllAvailable(search, startDate, endDate) ?? [];

            var model = availablePlaces
                .Select(PlaceViewModel.FromEntity)
                .ToList();

            return ResultViewModel<List<PlaceViewModel>>.Success(model);
        }

        public ResultViewModel<PlaceDetailsViewModel?> GetById(int id)
        {
            var place = _placeRepository.GetById(id);

            return place is null ?
                ResultViewModel<PlaceDetailsViewModel?>.Error("Not found") :
                ResultViewModel<PlaceDetailsViewModel?>.Success(PlaceDetailsViewModel.FromEntity(place));
        }

        public async Task<ResultViewModel<int>> Insert(CreatePlaceInputModel model)
        {
            var userFromService = await _userIntegrationService.GetById(model.CreatedBy);

            if (userFromService is null)
                return ResultViewModel<int>.Error("User Not found");

            var user = new User(model.CreatedBy, userFromService.FullName, userFromService.Email);

            var address = new Address(
                model.Address.Street,
                model.Address.ZipCode,
                model.Address.City,
                model.Address.State,
                model.Address.Country
                );

            var place = new Place(
                model.Title,
                model.Description,
                model.DailyPrice,
                address,
                model.AllowedNumberPerson,
                model.AllowPets,
                user
                );

            
            _placeRepository.Add(place);

            return ResultViewModel<int>.Success(place.Id);
        }

        public ResultViewModel InsertAmenity(int id, CreatePlaceAmenityInputModel model)
        {
            var place = _placeRepository.GetById(id);

            if (place is null)
            {
                return ResultViewModel.Error("Not found");
            }

            var amenity = new PlaceAmenity(model.Description, id);

            _placeRepository.AddAmenity(amenity);

            return ResultViewModel.Success();
        }

        public ResultViewModel Update(int id, UpdatePlaceInputModel model)
        {
            var place = _placeRepository.GetById(id);

            if (place is null)
            {
                return ResultViewModel.Error("Not found");
            }

            place.Update(model.Title, model.Description, model.DailyPrice);

            _placeRepository.Update(place);

            foreach (var @event in place.Events)
                _bus.Publish(@event);

            return ResultViewModel.Success();
        }
    }
}
