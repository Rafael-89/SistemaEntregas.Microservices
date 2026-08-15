namespace AuthService.Domain.Interfaces
{
    using AuthService.Domain.Entities;
    public interface IJwtTokenGenerator
    {
        string GenerateToken(Usuario usuario);
    }
}
