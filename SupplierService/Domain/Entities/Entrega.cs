namespace SupplierService.Domain.Entities
{
    public class Entrega
    {
        public int Id { get; set; }
        public int FornecedorId { get; set; }
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
        public DateTime DataEntrega { get; set; }

    }
}
