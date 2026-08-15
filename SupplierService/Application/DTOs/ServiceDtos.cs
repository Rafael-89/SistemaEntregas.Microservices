namespace SupplierService.Application.DTOs
{
    //DTO para Forncecedor
    public class CreateFornecedorDto
    {
        public string Nome { get; set; } = string.Empty;
        public string CNPJ { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;

    }

    //DTO para Produto
    public class CreateProdutoDto
    {
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int QuantidadeEstoque { get; set; }
    }

    //DTO para Entrega
    public class CreateEntregaDto
    {
        public int FornecedorId { get; set; }
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
        public DateTime DataEntrega { get; set; } = DateTime.Now;
    }
}
