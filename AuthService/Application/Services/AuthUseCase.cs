using AuthService.Application.DTOs;
using AuthService.Domain.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Infrastructure.Repositories;
namespace AuthService.Application.Services
{
    public class AuthUseCase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        public AuthUseCase(IUsuarioRepository usuarioRepository, IJwtTokenGenerator jwtTokenGenerator)
        {
            _usuarioRepository = usuarioRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }
        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var usuarioExistente = await _usuarioRepository.ObterPorEmailAsync(dto.Email);
            if (usuarioExistente != null)
            {
                throw new Exception("Usuário já cadastrado.");
            }

            var novoUsuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Senha = dto.Senha,
                Role = dto.Role
            };
            await _usuarioRepository.CadastrarAsync(novoUsuario);
            return "Usuario cadastrado com sucesso!";
        }
        public async Task<string> LoginAsync(LoginDto dto)
        {
            var usuario = await _usuarioRepository.ObterPorEmailAsync(dto.Email);
            if (usuario == null || usuario.Senha != dto.Senha)
            {
                throw new Exception("Email ou senha inválidos.");
            }
            return _jwtTokenGenerator.GenerateToken(usuario);
        }

    }
}
