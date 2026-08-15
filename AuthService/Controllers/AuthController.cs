using Microsoft.AspNetCore.Mvc;
using AuthService.Application.Services;
using AuthService.Application.DTOs;
using Microsoft.VisualBasic;
using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Identity.Data;
using AuthService.Application.Services;


namespace AuthService.Controllers

{

    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthUseCase _authUseCase;

        public AuthController(AuthUseCase authUseCase)
        {
            _authUseCase = authUseCase;
        }

        //var result = await _authUsecase.RegisterAsync(dto);
        //return Ok(Result);
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)

        {
            var result = await _authUseCase.RegisterAsync(dto);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)

        {
            var result = await _authUseCase.LoginAsync(dto);
            return Ok(result);
        }
    }

}