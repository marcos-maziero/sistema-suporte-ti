using System.Windows;
using System.Windows.Input;
using Newtonsoft.Json;
using SuporteWpfCliente.Models;
using SuporteWpfCliente.Services;

namespace SuporteWpfCliente
{
    public partial class LoginWindow : Window
    {
        private readonly ApiService _api;

        public LoginWindow()
        {
            InitializeComponent();
            _api = new ApiService();
            
            // Enter para logar
            TxtSenha.KeyDown += (s, e) => { if (e.Key == Key.Enter) BtnLogin_Click(s, e); };
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            ErrorPanel.Visibility = Visibility.Collapsed;
            
            var email = TxtEmail.Text.Trim();
            var senha = TxtSenha.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                ShowError("⚠️ Por favor, preencha e-mail e senha.");
                return;
            }

            BtnLogin.IsEnabled = false;
            BtnLogin.Content = "⏳ Entrando...";

            try
            {
                var response = await _api.PostAsync("api/auth/login", new
                {
                    email = email,
                    password = senha
                });

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<LoginResponse>(json);

                    if (result != null && !string.IsNullOrEmpty(result.Token))
                    {
                        _api.SetToken(result.Token);

                        // Abre a janela principal com perfil do usuário
                        var mainWindow = new MainWindow(_api, result.Email, result.Role);
                        mainWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        ShowError("❌ Resposta inválida do servidor.");
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    
                    // Mensagens amigáveis por código HTTP
                    string mensagemErro = ((int)response.StatusCode) switch
                    {
                        401 => "❌ Email ou senha incorretos.",
                        400 => "❌ Dados inválidos. Verifique email e senha.",
                        500 => "❌ Erro no servidor. Tente novamente.",
                        _ => $"❌ Erro ao conectar ao servidor (Código: {(int)response.StatusCode})"
                    };
                    
                    ShowError(mensagemErro);
                }
            }
            catch (System.Exception ex)
            {
                // Salvar erro completo em arquivo
                var logPath = System.IO.Path.Combine(
                    System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop),
                    "erro_login.txt"
                );
                
                var errorLog = $"ERRO DE LOGIN - {DateTime.Now}\n\n" +
                              $"Tipo: {ex.GetType().Name}\n" +
                              $"Mensagem: {ex.Message}\n\n" +
                              $"Stack Trace:\n{ex.StackTrace}\n\n" +
                              $"Inner Exception: {ex.InnerException?.Message ?? "Nenhuma"}\n";
                
                System.IO.File.WriteAllText(logPath, errorLog);
                
                ShowError($"❌ Erro ao conectar!\n\nDetalhes salvos em:\nerro_login.txt na Área de Trabalho\n\nTipo: {ex.GetType().Name}");
            }
            finally
            {
                BtnLogin.IsEnabled = true;
                BtnLogin.Content = "🔓 Entrar";
            }
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorPanel.Visibility = Visibility.Visible;
        }

        private void GestorCard_Click(object sender, MouseButtonEventArgs e)
        {
            TxtEmail.Text = "gestor@pim.local";
            TxtSenha.Password = "Gestor@123";
        }

        private void TecnicoCard_Click(object sender, MouseButtonEventArgs e)
        {
            TxtEmail.Text = "tecnico@pim.local";
            TxtSenha.Password = "Tecnico@123";
        }

        private void UsuarioCard_Click(object sender, MouseButtonEventArgs e)
        {
            TxtEmail.Text = "usuario@pim.local";
            TxtSenha.Password = "Usuario@123";
        }

        // Botões da barra de título customizada
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                // Double-click não faz nada (sem maximizar)
                return;
            }
            DragMove();
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
