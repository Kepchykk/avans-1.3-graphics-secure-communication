using Microsoft.AspNetCore.Mvc;
using MySecureBackend.WebApi.Models;
using MySecureBackend.WebApi.Repositories;
using MySecureBackend.WebApi.Services;

namespace MySecureBackend.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Environment2DController : ControllerBase
    {
        private readonly IEnvironment2DRepository _repository;
        private readonly IAuthenticationService _authenticationService;

        public Environment2DController(IEnvironment2DRepository repository, IAuthenticationService authenticationService)
        {
            _repository = repository;
            _authenticationService = authenticationService;
        }

        // GET: api/environment2d
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Environment2D>>> GetAll() //
        {
            var UserId = _authenticationService.GetCurrentAuthenticatedUserId();
            if (string.IsNullOrEmpty(UserId))
                return Unauthorized();
            var Environments = await _repository.GetAllByUserIdAsync(UserId);
            return Ok(Environments);

        }

        // GET: api/environment2d
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = _authenticationService.GetCurrentAuthenticatedUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var item = await _repository.GetByIdAsync(id, userId);
            if (item == null)
                return NotFound();

            return Ok(item);
        }

        // POST: api/environment2d
        [HttpPost]
        public async Task<IActionResult> Create(Environment2D environment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = _authenticationService.GetCurrentAuthenticatedUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            environment.UserId = userId;

            var created = await _repository.CreateAsync(environment);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created); // code 201
        }

        // PUT: api/environment2d
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Environment2D environment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = _authenticationService.GetCurrentAuthenticatedUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            environment.Id = id;
            environment.UserId = userId;

            var updated = await _repository.UpdateAsync(environment, userId);
            if (!updated)
                return NotFound();

            return Ok(environment); // code 200 
        }

        // DELETE: api/environment2d
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _authenticationService.GetCurrentAuthenticatedUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var deleted = await _repository.DeleteAsync(id, userId);
            if (!deleted)
                return NotFound(); 

            return NoContent();
        }
    }
}