using Microsoft.AspNetCore.Mvc;
using Dapper;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MySecureBackend.WebApi.Models;
using MySecureBackend.WebApi.Repositories;
using MySecureBackend.WebApi.Services;
using System.Security.Cryptography;
using System.Text;

namespace MySecureBackend.WebApi.Controllers;
[ApiController]
[Route("api/[controller]")]

public class AuthController : ControllerBase
{
    private readonly string _connectionString;

    public AuthController(string sqlConnectionString)
        {
            this._connectionString = sqlConnectionString;
        }

    [HttpPost("login")]
    public async Task<IActionResult> LoginRequest([FromBody] Login data)
    {
        await using var connection = new SqlConnection(_connectionString);

        var users = await connection.QueryAsync(
        "SELECT * FROM dbo.[User] WHERE Username = @Username",
        new { Username = data.Username });
        var user = users.FirstOrDefault();
        if (user == null)
        {
            return BadRequest();
        }
        if (data.Password != user.Password)
        {
            return BadRequest();
        }
        return Ok(new
        { message = "User logged in successfully" });
    }
    
}
