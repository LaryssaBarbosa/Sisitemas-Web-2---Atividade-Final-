
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Linq;
using System;

namespace SistemaProdutos.Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7151/")
        };

        [BindProperty]
        public string Nome { get; set; }

        [BindProperty]
        public string Senha { get; set; }

        public string Mensagem { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                var usuarios = await httpClient.GetFromJsonAsync<List<Usuario>>(
                    "api/Usuario");

                var usuario = usuarios?.FirstOrDefault(u =>
                    u.Nome == Nome &&
                    u.Senha == Senha &&
                    u.Status == true);

                if (usuario != null)
                {
                    HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
                    HttpContext.Session.SetString("UsuarioNome", usuario.Nome);

                    return RedirectToPage("/Produtos");
                }

                Mensagem = "Usuário ou senha inválidos.";
                return Page();
            }
            catch (Exception ex)
            {
                Mensagem = "Erro ao conectar com a API: " + ex.Message;
                return Page();
            }
        }

        public class Usuario
        {
            public int Id { get; set; }
            public string Nome { get; set; }
            public string Senha { get; set; }
            public bool Status { get; set; }
        }
    }
}
