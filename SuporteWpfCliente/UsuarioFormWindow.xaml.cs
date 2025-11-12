using SuporteWpfCliente.Services;
using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace SuporteWpfCliente
{
    public partial class UsuarioFormWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly UsuarioDto? _usuarioExistente;
        private readonly bool _isEdicao;

        public UsuarioFormWindow(ApiService apiService, UsuarioDto? usuario)
        {
            try
            {
                InitializeComponent();
                _apiService = apiService;
                _usuarioExistente = usuario;
                _isEdicao = usuario != null;

                if (_isEdicao && usuario != null)
                {
                    TxtTitulo.Text = "✏️ Editar Usuário";
                    TxtSenhaHint.Visibility = Visibility.Visible;
                    
                    TxtNome.Text = usuario.Nome;
                    TxtEmail.Text = usuario.Email;
                    ChkAtivo.IsChecked = usuario.Ativo;

                    // Selecionar role no combo
                    foreach (ComboBoxItem item in CbRole.Items)
                    {
                        if (item.Content.ToString() == usuario.Role)
                        {
                            item.IsSelected = true;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"ERRO NO CONSTRUTOR:\n\n{ex.Message}\n\n{ex.StackTrace}",
                    "ERRO CRÍTICO",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                throw; // Re-lançar para não continuar
            }
        }

        private async void BtnSalvar_Click(object sender, RoutedEventArgs e)
        {
            // Validação
            if (string.IsNullOrWhiteSpace(TxtNome.Text))
            {
                MessageBox.Show("Por favor, informe o nome.", "Validação",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtNome.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtEmail.Text))
            {
                MessageBox.Show("Por favor, informe o email.", "Validação",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtEmail.Focus();
                return;
            }

            if (!_isEdicao && string.IsNullOrWhiteSpace(TxtSenha.Password))
            {
                MessageBox.Show("Por favor, informe a senha.", "Validação",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtSenha.Focus();
                return;
            }

            try
            {
                var role = ((ComboBoxItem)CbRole.SelectedItem).Content.ToString();

                if (_isEdicao)
                {
                    // Atualizar
                    var updateDto = new
                    {
                        Nome = TxtNome.Text,
                        Email = TxtEmail.Text,
                        Senha = string.IsNullOrWhiteSpace(TxtSenha.Password) ? null : TxtSenha.Password,
                        Role = role,
                        Ativo = ChkAtivo.IsChecked == true
                    };

                    var response = await _apiService.PutAsync($"api/usuarios/{_usuarioExistente!.Id}", updateDto);
                    response.EnsureSuccessStatusCode();

                    MessageBox.Show("Usuário atualizado com sucesso!", "Sucesso",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Criar
                    var createDto = new
                    {
                        Nome = TxtNome.Text,
                        Email = TxtEmail.Text,
                        Senha = TxtSenha.Password,
                        Role = role
                    };

                    var response = await _apiService.PostAsync("api/usuarios", createDto);
                    response.EnsureSuccessStatusCode();

                    MessageBox.Show("Usuário criado com sucesso!", "Sucesso",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (HttpRequestException ex)
            {
                var message = ex.Message.Contains("400") ? "Email já cadastrado ou dados inválidos" : 
                             ex.Message.Contains("401") || ex.Message.Contains("403") ? "Sem permissão para esta operação" :
                             $"Erro ao salvar usuário: {ex.Message}";
                
                MessageBox.Show(message, "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERRO CRÍTICO:\n\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}", "Erro Crítico",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
