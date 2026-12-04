
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaProdutos.API.Data;
using SistemaProdutos.API.Models;

namespace SistemaProdutos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProdutoController(AppDbContext context)
        {
            _context = context;
        }

        // Listar produtos
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var produtos = await _context.Produto.ToListAsync();
            return Ok(produtos);
        }

        // Cadastrar produto
        [HttpPost]
        public async Task<IActionResult> Cadastrar(Produto produto)
        {
            _context.Produto.Add(produto);
            await _context.SaveChangesAsync();

            return Ok(produto);
        }

        // Alterar produto
        [HttpPut("{id}")]
        public async Task<IActionResult> Alterar(int id, Produto produto)
        {
            var produtoExistente = await _context.Produto.FindAsync(id);

            if (produtoExistente == null)
                return NotFound("Produto não encontrado.");

            produtoExistente.NOME = produto.NOME;
            produtoExistente.Preco = produto.Preco;
            produtoExistente.Status = produto.Status;
            produtoExistente.IdUsuarioUpdate = produto.IdUsuarioUpdate;

            await _context.SaveChangesAsync();

            return Ok(produtoExistente);
        }

        // Excluir produto
        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var produto = await _context.Produto.FindAsync(id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            _context.Produto.Remove(produto);
            await _context.SaveChangesAsync();

            return Ok("Produto excluído com sucesso.");
        }
    }
}

