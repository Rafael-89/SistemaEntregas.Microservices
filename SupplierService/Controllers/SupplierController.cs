using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplierService.Application.DTOs;
using SupplierService.Domain.Entities;
using SupplierService.Infrastructure.Persistence;


namespace SupplierService.Controllers
{
    [ApiController]
    [Route("Supplier")]
    public class SupplierController : ControllerBase
    {
        private readonly SupplierDbContext _context;

        public SupplierController(SupplierDbContext context)
        {
            _context = context;
        }

        // ---- FORNECEDORES ----
        [HttpGet("fornecedores")]
        public async Task<IActionResult> GetFornecedores()
        {
            return Ok(await _context.Fornecedores.ToListAsync());
        }

        [HttpPost("fornecedores")]
        public async Task<IActionResult> CreateFornecedores([FromBody] CreateFornecedorDto dto)
            
        {
            var fornecedor = new Fornecedor
            {
                Nome = dto.Nome,
                CNPJ = dto.CNPJ,
                Email = dto.Email,
                Telefone = dto.Telefone,

            };

            _context.Fornecedores.Add(fornecedor);
            await _context.SaveChangesAsync();
            return Ok(fornecedor);
        }

        // ----PRODUTOS----
        [HttpGet("produtos")]
            public async Task<IActionResult> GetProdutos()
        
            {
              return Ok(await _context.Produtos.ToListAsync());
            }

        [HttpPost("produtos")]
            public async Task<IActionResult> CreateProdutos([FromBody] CreateProdutoDto dto)
            {
                var produto = new Produto
                {
                    Nome = dto.Nome,
                    Preco = dto.Preco,
                    QuantidadeEstoque = dto.QuantidadeEstoque
                };

                _context.Produtos.Add(produto);
                await _context.SaveChangesAsync();
                return Ok(produto);
            }
        

        // ----ENTREGAS----
        [HttpGet("entregas")]
        public async Task<IActionResult> GetEntregas()
        {
            return Ok(await _context.Entregas.ToListAsync());
        }

        [HttpPost("entregas")]
        public async Task<IActionResult> CreateEntrega([FromBody] CreateEntregaDto dto)
        {
            var entrega = new Entrega
            {
                FornecedorId = dto.FornecedorId,
                ProdutoId = dto.ProdutoId,
                Quantidade = dto.Quantidade,
                DataEntrega = dto.DataEntrega
            };

            _context.Entregas.Add(entrega);
            await _context.SaveChangesAsync();
            return Ok(entrega);
        }


    }
}
