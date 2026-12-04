namespace SistemaProdutos.API.Models
{
    public class Produto
    {
        public int ID {  get; set; }
        public string NOME { get; set; }
        public float Preco { get; set; }
        public bool Status { get; set; }
        public int IdUsuarioCadastro { get; set; }
        public int IdUsuarioUpdate { get; set; }
    }
}