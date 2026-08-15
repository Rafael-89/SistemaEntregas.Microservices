namespace AuthService.Domain.Interfaces
{
    using AuthService.Domain.Entities;
    public interface IUsuarioRepository
    {
        Task <Usuario?> ObterPorEmailAsync (string email);
        Task CadastrarAsync(Usuario usuario);
    }
}
