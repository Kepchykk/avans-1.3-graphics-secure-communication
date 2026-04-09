using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MySecureBackend.WebApi.Controllers;
using MySecureBackend.WebApi.Models;
using MySecureBackend.WebApi.Repositories;
using MySecureBackend.WebApi.Services;

namespace MySecureBackend.Tests.Controllers
{
    [TestClass]
    public class ControllerTests 
    {
        private readonly Mock<IEnvironment2DRepository> _envRepo = new();
        private readonly Mock<IObject2DRepository> _objRepo = new();
        private readonly Mock<IAuthenticationService> _authService = new();

        [TestMethod] // test die de GetAll-methode van Environment2DController test wanneer de gebruiker niet is ingelogd
        public async Task GetAll_ReturnsUnauthorized_WhenNotLoggedIn()
        {
            _authService.Setup(s => s.GetCurrentAuthenticatedUserId()).Returns((string?)null); 
            var controller = new Environment2DController(_envRepo.Object, _authService.Object); 

            var result = await controller.GetAll();

            Assert.IsInstanceOfType(result.Result, typeof(UnauthorizedResult)); 
        }

        [TestMethod] // Test die de GetAll-methode van Environment2DController test wanneer de gebruiker is ingelogd en er environments worden geretourneerd
        public async Task GetAll_ReturnsEnvironments_WhenLoggedIn()
        {
            var environments = new List<Environment2D> { new() { Id = 1, Name = "World A" } };
            _authService.Setup(s => s.GetCurrentAuthenticatedUserId()).Returns("user-1");
            _envRepo.Setup(r => r.GetAllByUserIdAsync("user-1")).ReturnsAsync(environments);
            var controller = new Environment2DController(_envRepo.Object, _authService.Object);

            var result = await controller.GetAll();

            var ok = result.Result as OkObjectResult;
            Assert.IsNotNull(ok);
            Assert.AreEqual(environments, ok.Value);
        }

        [TestMethod] // Test die de Delete-methode van Environment2DController test wanneer de gebruiker is ingelogd maar de environment niet bestaat
        public async Task Delete_ReturnsNotFound_WhenEnvironmentDoesNotExist()
        {
            _authService.Setup(s => s.GetCurrentAuthenticatedUserId()).Returns("user-1");
            _envRepo.Setup(r => r.DeleteAsync(99, "user-1")).ReturnsAsync(false);
            var controller = new Environment2DController(_envRepo.Object, _authService.Object);

            var result = await controller.Delete(99);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod] // Test die de CreateObject-methode van Object2DController test wanneer de gebruiker niet is ingelogd
        public async Task CreateObject_ReturnsUnauthorized_WhenNotLoggedIn()
        {
            _authService.Setup(s => s.GetCurrentAuthenticatedUserId()).Returns((string?)null);
            var controller = new Object2DController(_objRepo.Object, _authService.Object);

            var result = await controller.CreateObject(new Object2D());

            Assert.IsInstanceOfType(result, typeof(UnauthorizedResult));
        }
    }
}
