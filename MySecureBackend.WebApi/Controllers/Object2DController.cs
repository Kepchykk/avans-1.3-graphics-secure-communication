using Microsoft.AspNetCore.Mvc;
using MySecureBackend.WebApi.Services;

namespace MySecureBackend.WebApi.Controllers
{
    [ApiController]
    [Route("api/object2d")]
    public class Object2DController : ControllerBase
    {
        private readonly IObject2DRepository _repository;
        private readonly IAuthenticationService _authenticationService;

        public Object2DController(IObject2DRepository repository, IAuthenticationService authenticationService)
        {
            _repository = repository;
            _authenticationService = authenticationService;
        }


        [HttpGet("{environmentId}")]
        public async Task<IActionResult> GetObjects(int environmentId)
        {
            string? userId = _authenticationService.GetCurrentAuthenticatedUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var objects = await _repository.GetByEnvironmentId(environmentId, userId);
            return Ok(objects);
        }

        [HttpPost]
        public async Task<IActionResult> CreateObject(Object2D obj)
        {
            string? userId = _authenticationService.GetCurrentAuthenticatedUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var created = await _repository.Create(obj);
            return Ok(created);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteObject(int id)
        {
            string? userId = _authenticationService.GetCurrentAuthenticatedUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var success = await _repository.Delete(id, userId);
            if (!success)
                return NotFound();
            return NoContent();

        }
    }
}