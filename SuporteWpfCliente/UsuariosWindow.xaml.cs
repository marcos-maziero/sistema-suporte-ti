using SuporteWpfCliente.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace SuporteWpfCliente
{
    public partial class UsuariosWindow : Window
    {
        private readonly ApiService _apiService;
        private List<UsuarioDto> _usuarios = new();

        public UsuariosWindow(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            _ = CarregarUsuarios();
        }

        private async System.Threading.Tasks.Task CarregarUsuarios()
        {
            try
            {
                var response = await _apiService.GetAsync<List<UsuarioDto>>("api/usuarios");
                _usuarios = response ?? new List<UsuarioDto>();
                DgUsuarios.ItemsSource = _usuarios;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar usuários: {ex.Message}", "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnNovo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var formWindow = new UsuarioFormWindow(_apiService, null);
                formWindow.Owner = this;
                if (formWindow.ShowDialog() == true)
                {
                    _ = CarregarUsuarios();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"ERRO AO ABRIR FORMULÁRIO:\n\n{ex.Message}\n\nStack:\n{ex.StackTrace}",
                    "ERRO",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
                if (usuario != null)
                {
                    var formWindow = new UsuarioFormWindow(_apiService, usuario);
                    formWindow.Owner = this;
                    if (formWindow.ShowDialog() == true)
                    {
                        _ = CarregarUsuarios();
                    }
                }
            }
        }

        private async void BtnExcluir_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
                if (usuario != null)
                {
                    var result = MessageBox.Show(
                        $"Deseja realmente excluir o usuário '{usuario.Nome}'?",
                        "Confirmar Exclusão",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning
                    );

                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            var response = await _apiService.DeleteAsync($"api/usuarios/{id}");
                            response.EnsureSuccessStatusCode();
                            
                            MessageBox.Show("Usuário excluído com sucesso!", "Sucesso",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            
                            await CarregarUsuarios();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Erro ao excluir usuário: {ex.Message}", "Erro",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }

        private async void BtnToggleAtivo_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is UsuarioDto usuario)
            {
                try
                {
                    var endpoint = usuario.Ativo ? "desativar" : "ativar";
                    var response = await _apiService.PostAsync<object>($"api/usuarios/{usuario.Id}/{endpoint}", new { });
                    response.EnsureSuccessStatusCode();
                    
                    var acao = usuario.Ativo ? "desativado" : "ativado";
                    MessageBox.Show($"Usuário {acao} com sucesso!", "Sucesso",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    await CarregarUsuarios();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao alterar status: {ex.Message}", "Erro",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void BtnAtualizar_Click(object sender, RoutedEventArgs e)
        {
            await CarregarUsuarios();
        }

        private void BtnFechar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class UsuarioDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool Ativo { get; set; }
        public DateTime CriadoEm { get; set; }
    }

    // Converters
    public class AtivoToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? "#4CAF50" : "#F44336";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class AtivoToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? "Ativo" : "Inativo";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class AtivoToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? "🔒" : "✅";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class AtivoToTooltipConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? "Desativar" : "Ativar";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
