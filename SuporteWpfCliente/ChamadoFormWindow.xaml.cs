using System.Windows;
using System.Windows.Controls;
using SuporteWpfCliente.Models;
using SuporteWpfCliente.Services;

namespace SuporteWpfCliente
{
    public partial class ChamadoFormWindow : Window
    {
        private readonly ApiService _api;
        private readonly string _userEmail;
        private readonly int? _chamadoId;

        public ChamadoFormWindow(ApiService api, string userEmail, int? chamadoId = null)
        {
            InitializeComponent();
            _api = api;
            _userEmail = userEmail;
            _chamadoId = chamadoId;

            if (_chamadoId.HasValue)
            {
                TxtTitulo.Text = "Editar Chamado";
                CarregarChamado();
            }
        }

        private async void CarregarChamado()
        {
            try
            {
                var chamado = await _api.GetAsync<Chamado>($"api/chamados/{_chamadoId}");
                if (chamado != null)
                {
                    TxtTituloChamado.Text = chamado.Titulo;
                    TxtDescricao.Text = chamado.Descricao;
                    
                    foreach (ComboBoxItem item in CmbCategoria.Items)
                    {
                        if (item.Content.ToString() == chamado.Categoria)
                        {
                            CmbCategoria.SelectedItem = item;
                            break;
                        }
                    }

                    foreach (ComboBoxItem item in CmbPrioridade.Items)
                    {
                        if (item.Content.ToString() == chamado.Prioridade)
                        {
                            CmbPrioridade.SelectedItem = item;
                            break;
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erro ao carregar chamado:\n{ex.Message}", "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnSalvar_Click(object sender, RoutedEventArgs e)
        {
            var titulo = TxtTituloChamado.Text.Trim();
            var descricao = TxtDescricao.Text.Trim();
            var categoria = (CmbCategoria.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "";
            var prioridade = (CmbPrioridade.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "";

            if (string.IsNullOrEmpty(titulo) || string.IsNullOrEmpty(descricao))
            {
                MessageBox.Show("Preencha título e descrição.", "Aviso",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            BtnSalvar.IsEnabled = false;
            BtnSalvar.Content = "Aguarde...";

            try
            {
                var dados = new
                {
                    titulo = titulo,
                    descricao = descricao,
                    categoria = categoria,
                    prioridade = prioridade
                };

                if (_chamadoId.HasValue)
                {
                    // Editar
                    var response = await _api.PutAsync($"api/chamados/{_chamadoId}", dados);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Chamado atualizado com sucesso!", "Sucesso",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        this.DialogResult = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao atualizar chamado.", "Erro",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    // Criar
                    var response = await _api.PostAsync("api/chamados", dados);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Chamado criado com sucesso!", "Sucesso",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        this.DialogResult = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao criar chamado.", "Erro",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erro:\n{ex.Message}", "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                BtnSalvar.IsEnabled = true;
                BtnSalvar.Content = "Salvar";
            }
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
