
using System;
using System.Windows.Forms;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SistemaProdutos.Desktop
{
    public partial class FrmUsuarios : Form
    {

        
        private readonly HttpClient httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7151/")
        };

        public FrmUsuarios()
        {
            InitializeComponent();
        }

        // LISTAR USUÁRIOS
        private async Task CarregarUsuarios()
        {
            try
            {
                var usuarios = await httpClient.GetFromJsonAsync<List<Usuario>>("api/Usuario");

                dgvUsuarios.DataSource = null;
                dgvUsuarios.DataSource = usuarios;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar usuários: " + ex.Message);
            }
        }

        // ABRIR FORMULÁRIO
        private async void Form1_Load(object sender, EventArgs e)
        {
            chkAtivo.Checked = true;
            await CarregarUsuarios();
        }

        // CADASTRAR USUÁRIO
        private async void btnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textNome.Text) ||
                    string.IsNullOrWhiteSpace(textSenha.Text))
                {
                    MessageBox.Show("Preencha o nome e a senha.");
                    return;
                }

                Usuario novoUsuario = new Usuario
                {
                    Nome = textNome.Text,
                    Senha = textSenha.Text,
                    Status = chkAtivo.Checked
                };

                var resposta = await httpClient.PostAsJsonAsync(
                    "api/Usuario", novoUsuario);

                if (resposta.IsSuccessStatusCode)
                {
                    MessageBox.Show("Usuário cadastrado com sucesso!");

                    textNome.Clear();
                    textSenha.Clear();
                    chkAtivo.Checked = true;

                    await CarregarUsuarios();
                }
                else
                {
                    MessageBox.Show("Erro ao cadastrar usuário.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        // SELECIONAR USUÁRIO NA TABELA
        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgvUsuarios.Rows[e.RowIndex];

                textNome.Text = linha.Cells["Nome"].Value?.ToString();
                textSenha.Text = linha.Cells["Senha"].Value?.ToString();
                chkAtivo.Checked = Convert.ToBoolean(
                    linha.Cells["Status"].Value);
            }
        }

        // ALTERAR USUÁRIO
        private async void btnAlterar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsuarios.CurrentRow == null)
                {
                    MessageBox.Show("Selecione um usuário na tabela.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(textNome.Text) ||
                    string.IsNullOrWhiteSpace(textSenha.Text))
                {
                    MessageBox.Show("Preencha o nome e a senha.");
                    return;
                }

                int id = Convert.ToInt32(
                    dgvUsuarios.CurrentRow.Cells["Id"].Value);

                Usuario usuario = new Usuario
                {
                    Id = id,
                    Nome = textNome.Text,
                    Senha = textSenha.Text,
                    Status = chkAtivo.Checked
                };

                var resposta = await httpClient.PutAsJsonAsync(
                    $"api/Usuario/{id}", usuario);

                if (resposta.IsSuccessStatusCode)
                {
                    MessageBox.Show("Usuário alterado com sucesso!");

                    textNome.Clear();
                    textSenha.Clear();
                    await CarregarUsuarios();
                }
                else
                {
                    MessageBox.Show("Erro ao alterar usuário.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        // EXCLUIR USUÁRIO
        private async void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsuarios.CurrentRow == null)
                {
                    MessageBox.Show("Selecione um usuário na tabela.");
                    return;
                }

                int id = Convert.ToInt32(
                    dgvUsuarios.CurrentRow.Cells["Id"].Value);

                DialogResult confirmacao = MessageBox.Show(
                    "Deseja realmente excluir este usuário?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacao == DialogResult.Yes)
                {
                    var resposta = await httpClient.DeleteAsync(
                        $"api/Usuario/{id}");

                    if (resposta.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Usuário excluído com sucesso!");

                        textNome.Clear();
                        textSenha.Clear();
                        chkAtivo.Checked = true;

                        await CarregarUsuarios();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao excluir usuário.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {
        }
    }

}
