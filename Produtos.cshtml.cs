
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace SistemaProdutos.Web.Pages
{
    public class ProdutosModel : PageModel
    {
        private readonly HttpClient httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7151/")
        };

        [BindProperty]
        public string Nome { get; set; }

        [BindProperty]
        public float Preco { get; set; }

        public List<Produto> Produtos { get; set; } = new List<Produto>();

        public string Mensagem { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
                return RedirectToPage("/Index");

            await CarregarProdutos();
            return Page();
        }

        private async Task CarregarProdutos()
        {
            Produtos = await httpClient.GetFromJsonAsync<List<Produto>>(
                "api/Produto") ?? new List<Produto>();
        }

        // CADASTRAR
        public async Task<IActionResult> OnPostAsync()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
                return RedirectToPage("/Index");

            try
            {
                Produto novoProduto = new Produto
                {
                    Nome = Nome,
                    Preco = Preco,
                    Status = true,
                    IdUsuarioCadastro = usuarioId.Value,
                    IdUsuarioUpdate = usuarioId.Value
                };

                var resposta = await httpClient.PostAsJsonAsync(
                    "api/Produto", novoProduto);

                if (resposta.IsSuccessStatusCode)
                    return RedirectToPage("/Produtos");

                Mensagem = "Erro ao cadastrar produto.";
            }
            catch (Exception ex)
            {
                Mensagem = "Erro: " + ex.Message;
            }

            await CarregarProdutos();
            return Page();
        }

        // ALTERAR
        public async Task<IActionResult> OnPostAlterarAsync(
            int id, string nome, float preco)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
                return RedirectToPage("/Index");

            try
            {
                await CarregarProdutos();

                var produto = Produtos.FirstOrDefault(p => p.Id == id);

                if (produto == null)
                {
                    Mensagem = "Produto não encontrado.";
                    return RedirectToPage("/Produtos");
                }

                produto.Nome = nome;
                produto.Preco = preco;
                produto.IdUsuarioUpdate = usuarioId.Value;

                var resposta = await httpClient.PutAsJsonAsync(
                    $"api/Produto/{id}", produto);

                if (resposta.IsSuccessStatusCode)
                    return RedirectToPage("/Produtos");

                Mensagem = "Erro ao alterar produto.";
            }
            catch (Exception ex)
            {
                Mensagem = "Erro: " + ex.Message;
            }

            await CarregarProdutos();
            return Page();
        }

        // EXCLUIR
        public async Task<IActionResult> OnPostExcluirAsync(int id)
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
                return RedirectToPage("/Index");

            try
            {
                var resposta = await httpClient.DeleteAsync(
                    $"api/Produto/{id}");

                if (resposta.IsSuccessStatusCode)
                    return RedirectToPage("/Produtos");

                Mensagem = "Erro ao excluir produto.";
            }
            catch (Exception ex)
            {
                Mensagem = "Erro: " + ex.Message;
            }

            await CarregarProdutos();
            return Page();
        }

        // SAIR
        public IActionResult OnPostSair()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Index");
        }

        public class Produto
        {
            public int Id { get; set; }
            public string Nome { get; set; }
            public float Preco { get; set; }
            public bool Status { get; set; }
            public int IdUsuarioCadastro { get; set; }
            public int IdUsuarioUpdate { get; set; }
        }
    }
}
