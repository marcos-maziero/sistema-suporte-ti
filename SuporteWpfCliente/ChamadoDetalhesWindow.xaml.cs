using System.Collections.Generic;
using System.Windows;
using SuporteWpfCliente.Models;
using SuporteWpfCliente.Services;

namespace SuporteWpfCliente
{
    public partial class ChamadoDetalhesWindow : Window
    {
        private readonly ApiService _api;
        private readonly int _chamadoId;
        private readonly string _userEmail;
        private readonly string _userRole;
        private Chamado? _chamado;

        public ChamadoDetalhesWindow(ApiService api, int chamadoId, string userEmail, string userRole)
        {
            InitializeComponent();
            _api = api;
            _chamadoId = chamadoId;
            _userEmail = userEmail;
            _userRole = userRole;

            CarregarDados();
        }

        private async void CarregarDados()
        {
            try
            {
                // Carregar chamado
                _chamado = await _api.GetAsync<Chamado>($"api/chamados/{_chamadoId}");
                if (_chamado != null)
                {
                    // Atualizar informações no cabeçalho
                    TxtChamadoId.Text = $"Chamado #{_chamado.Id}";
                    TxtChamadoTitulo.Text = _chamado.Titulo;
                    TxtStatus.Text = _chamado.Status;
                    TxtCategoria.Text = _chamado.Categoria;
                    TxtPrioridade.Text = _chamado.Prioridade;
                    TxtSolicitante.Text = _chamado.EmailSolicitante;
                    TxtCriado.Text = _chamado.CriadoEm.ToString("dd/MM/yyyy HH:mm");
                    TxtDescricao.Text = _chamado.Descricao;

                    // Controlar visibilidade dos botões baseado em role e status
                    var statusLower = _chamado.Status.ToLower().Replace(" ", "");
                    var roleLower = _userRole.ToLower();
                    
                    if (roleLower == "user")
                    {
                        // Usuário comum não pode alterar status de nenhuma forma
                        BtnIniciar.Visibility = Visibility.Collapsed;
                        BtnFinalizar.Visibility = Visibility.Collapsed;
                    }
                    else if (roleLower == "tecnico")
                    {
                        // Técnico: pode iniciar e resolver
                        BtnIniciar.Visibility = statusLower == "aberto" ? Visibility.Visible : Visibility.Collapsed;
                        BtnFinalizar.Visibility = (statusLower.Contains("andamento") || statusLower == "emandamento") 
                            ? Visibility.Visible : Visibility.Collapsed;
                    }
                    else if (roleLower == "gestor")
                    {
                        // Gestor: pode fazer tudo (iniciar, resolver e fechar)
                        BtnIniciar.Visibility = statusLower == "aberto" ? Visibility.Visible : Visibility.Collapsed;
                        BtnFinalizar.Visibility = (statusLower.Contains("andamento") || statusLower == "emandamento" || statusLower == "resolvido") 
                            ? Visibility.Visible : Visibility.Collapsed;
                    }
                }

                // Carregar comentários
                var comentarios = await _api.GetAsync<List<Comentario>>($"api/comentarios/chamado/{_chamadoId}");
                LstComentarios.ItemsSource = comentarios ?? new List<Comentario>();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados:\n{ex.Message}", "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnIniciar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var response = await _api.PostAsync($"api/chamados/{_chamadoId}/iniciar", new { });
                if (response.IsSuccessStatusCode)
                {
                    SweetAlertWindow.Show(
                        "Atendimento Iniciado!",
                        "O chamado está agora em atendimento. Boa sorte! 💪",
                        SweetAlertWindow.AlertType.Success);
                    CarregarDados();
                }
            }
            catch (System.Exception ex)
            {
                SweetAlertWindow.Show(
                    "Erro ao Iniciar",
                    $"Não foi possível iniciar o atendimento:\n{ex.Message}",
                    SweetAlertWindow.AlertType.Error);
            }
        }

        private async void BtnFinalizar_Click(object sender, RoutedEventArgs e)
        {
            var roleLower = _userRole.ToLower();
            var statusLower = _chamado?.Status.ToLower().Replace(" ", "") ?? "";
            
            // Determinar a ação baseada na role e status
            string acao, endpoint, mensagemConfirmacao, mensagemSucesso;
            
            if (roleLower == "gestor" && statusLower == "resolvido")
            {
                // Gestor fechando um chamado resolvido
                acao = "Fechar";
                endpoint = "fechar";
                mensagemConfirmacao = "Tem certeza que deseja fechar este chamado definitivamente?\nO chamado será arquivado.";
                mensagemSucesso = "Chamado fechado definitivamente! ✅";
            }
            else
            {
                // Técnico ou Admin resolvendo um chamado em andamento
                acao = "Marcar como Resolvido";
                endpoint = "resolver";
                mensagemConfirmacao = "Tem certeza que o problema foi resolvido?\nO chamado será marcado como concluído.";
                mensagemSucesso = "Chamado marcado como resolvido! ✅";
            }
            
            var confirmar = SweetAlertWindow.ShowQuestion(
                $"{acao}?",
                mensagemConfirmacao);

            if (!confirmar) return;

            try
            {
                var response = await _api.PostAsync($"api/chamados/{_chamadoId}/{endpoint}", new { });

                if (response.IsSuccessStatusCode)
                {
                    SweetAlertWindow.Show(
                        "Sucesso!",
                        mensagemSucesso,
                        SweetAlertWindow.AlertType.Success);
                    CarregarDados();
                }
                else
                {
                    var erro = await response.Content.ReadAsStringAsync();
                    SweetAlertWindow.Show(
                        "Erro",
                        $"Não foi possível {acao.ToLower()}: {response.StatusCode}\n{erro}",
                        SweetAlertWindow.AlertType.Error);
                }
            }
            catch (System.Exception ex)
            {
                SweetAlertWindow.Show(
                    "Erro ao Resolver",
                    $"Não foi possível {acao.ToLower()}:\n{ex.Message}",
                    SweetAlertWindow.AlertType.Error);
            }
        }

        private async void BtnEnviarComentario_Click(object sender, RoutedEventArgs e)
        {
            var mensagem = TxtComentario.Text.Trim();
            if (string.IsNullOrEmpty(mensagem))
            {
                MessageBox.Show("Digite uma mensagem.", "Aviso",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var response = await _api.PostAsync("api/comentarios", new
                {
                    chamadoId = _chamadoId,
                    mensagem = mensagem
                });

                if (response.IsSuccessStatusCode)
                {
                    TxtComentario.Clear();
                    CarregarDados();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erro ao enviar comentário:\n{ex.Message}", "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnFecharJanela_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Botões da barra de título
        private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2) return;
            DragMove();
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
