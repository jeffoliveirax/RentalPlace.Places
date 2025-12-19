using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlaceRental.Places.Application.Models;
using PlaceRental.Places.Application.Services;

namespace PlaceRental.Places.API.Controllers
{
    [Route("api/places")]
    [ApiController]
    public class PlacesController : ControllerBase
    {
        private readonly IPlaceService _placeService;
        public PlacesController(
            IPlaceService placeService)
        {
            _placeService = placeService;
        }

        // GET api/places?search=casa&startDate=2024-01-20
        [HttpGet]
        public IActionResult Get(string search, DateTime startDate,
            DateTime endDate)
        {
            var result = _placeService.GetAllAvailable(search, startDate, endDate);

            return Ok(result);
        }

        // GET api/places/1234
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _placeService.GetById(id);

            if (!result.IsSuccess)
            {
                return NotFound();
            }

            return Ok(result);
        }

        // POST api/places
        [HttpPost]
        public async Task<IActionResult> Post(CreatePlaceInputModel model)
        {
            var result = await _placeService.Insert(model);

            if (!result.IsSuccess)
                return BadRequest(result.Message);

            return CreatedAtAction(nameof(GetById), new { id = result.Data }, model);
        }

        // PUT api/places/1234
        [HttpPut("{id}")]
        public IActionResult Put(int id, UpdatePlaceInputModel model)
        {
            var result = _placeService.Update(id, model);

            if (!result.IsSuccess)
            {
                return NotFound();
            }

            return NoContent();
        }

        // POST api/places/1234/amenities
        [HttpPost("{id}/amenities")]
        public IActionResult PostAmenity(int id, CreatePlaceAmenityInputModel model)
        {
            var result = _placeService.InsertAmenity(id, model);

            if (!result.IsSuccess)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE api/places/1234
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _placeService.Delete(id);

            if (!result.IsSuccess)
            {
                return NotFound();
            }

            return NoContent();
        }

        // POST api/places/1234/comments
        [HttpPost("{id}/comments")]
        public IActionResult PostComment(int id, CreateCommentInputModel model)
        {
            return NoContent();
        }
    }
}
