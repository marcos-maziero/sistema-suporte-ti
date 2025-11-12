using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using SuporteWpfCliente.Models;
using SuporteWpfCliente.Services;

namespace SuporteWpfCliente
{
    public partial class MainWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly string _userEmail;
        private readonly string _userRole;
        private List<Chamado> _todosChamados = new();
        private readonly NotificacaoService _notificacaoService;
        
        public MainWindow(ApiService apiService, string userEmail, string userRole)
        {
            InitializeComponent();
            _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));
            _userEmail = userEmail ?? "usuario@sistema.local";
            _userRole = userRole ?? "Usuario";
            _notificacaoService = NotificacaoService.Instance;
            
            try
            {
                ConfigurarInterface();
                ConfigurarNotificacoes();
                _ = CarregarDados();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao inicializar MainWindow:\n\n{ex.Message}\n\nStack:\n{ex.StackTrace}", 
                    "Erro de Inicialização", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ConfigurarNotificacoes()
        {
            _notificacaoService.NotificacoesAtualizadas += OnNotificacoesAtualizadas;
            AtualizarBadgeNotificacoes();
        }

        private void OnNotificacoesAtualizadas(object? sender, EventArgs e)
        {
            Dispatcher.Invoke(() => AtualizarBadgeNotificacoes());
        }

        private void AtualizarBadgeNotificacoes()
        {
            var naoLidas = _notificacaoService.ContarNaoLidas();
            
            if (BtnNotificacoes?.Template != null)
            {
                var badge = (Border)BtnNotificacoes.Template.FindName("BadgeNotificacoes", BtnNotificacoes);
                var txtBadge = (TextBlock)BtnNotificacoes.Template.FindName("TxtBadgeNotificacoes", BtnNotificacoes);
                
                if (badge != null && txtBadge != null)
                {
                    if (naoLidas > 0)
                    {
                        badge.Visibility = Visibility.Visible;
                        txtBadge.Text = naoLidas > 9 ? "9+" : naoLidas.ToString();
                    }
                    else
                    {
                        badge.Visibility = Visibility.Collapsed;
                    }
                }
            }
        }

        private void ConfigurarInterface()
        {
            try
            {
                // Configurar usuário
                if (TxtUsuario != null && !string.IsNullOrEmpty(_userEmail))
                {
                    TxtUsuario.Text = _userEmail.Split('@')[0].ToUpper();
                }
                
                // Configurar perfil e interface baseado no role
                var role = (_userRole ?? "usuario").ToLower();
                
                if (role.Contains("gestor"))
                {
                    ConfigurarPerfilGestor();
                }
                else if (role.Contains("tecnico"))
                {
                    ConfigurarPerfilTecnico();
                }
                else
                {
                    ConfigurarPerfilUsuario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao configurar interface:\n\n{ex.Message}", 
                    "Erro", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ConfigurarPerfilGestor()
        {
            // Ícones e textos
            if (TxtPerfilIcone != null) TxtPerfilIcone.Text = "👨‍💼";
            if (TxtPerfil != null) TxtPerfil.Text = "Gestor do Sistema";
            if (TxtUsuarioIcone != null) TxtUsuarioIcone.Text = "👨‍💼";
            if (TxtTitleUser != null) TxtTitleUser.Text = $"• Gestor: {_userEmail}";
            
            // Dashboard
            if (TxtDashboardTitulo != null) TxtDashboardTitulo.Text = "Painel de Controle do Gestor";
            if (TxtDashboardSubtitulo != null) TxtDashboardSubtitulo.Text = "Visão geral de todos os chamados do sistema";
            
            // 👨‍💼 GESTOR: Acesso total - Usuários e Relatórios VISÍVEIS
            if (BtnUsuarios != null) BtnUsuarios.Visibility = Visibility.Visible;
            if (BtnRelatorios != null) BtnRelatorios.Visibility = Visibility.Visible;
            
            Title = "Suporte TI - Dashboard Gestor";
        }

        private void ConfigurarPerfilTecnico()
        {
            // Ícones e textos
            if (TxtPerfilIcone != null) TxtPerfilIcone.Text = "🔧";
            if (TxtPerfil != null) TxtPerfil.Text = "Técnico de Suporte";
            if (TxtUsuarioIcone != null) TxtUsuarioIcone.Text = "🔧";
            if (TxtTitleUser != null) TxtTitleUser.Text = $"• Técnico: {_userEmail}";
            
            // Dashboard
            if (TxtDashboardTitulo != null) TxtDashboardTitulo.Text = "Central de Atendimento";
            if (TxtDashboardSubtitulo != null) TxtDashboardSubtitulo.Text = "Gerenciar e resolver chamados de suporte";
            
            // 🔧 TÉCNICO: Sem acesso a Usuários e Relatórios
            if (BtnUsuarios != null) BtnUsuarios.Visibility = Visibility.Collapsed;
            if (BtnRelatorios != null) BtnRelatorios.Visibility = Visibility.Collapsed;
            
            Title = "Suporte TI - Central do Técnico";
        }

        private void ConfigurarPerfilUsuario()
        {
            // Ícones e textos
            if (TxtPerfilIcone != null) TxtPerfilIcone.Text = "👤";
            if (TxtPerfil != null) TxtPerfil.Text = "Usuário";
            if (TxtUsuarioIcone != null) TxtUsuarioIcone.Text = "👤";
            if (TxtTitleUser != null) TxtTitleUser.Text = $"• {_userEmail}";
            
            // Dashboard
            if (TxtDashboardTitulo != null) TxtDashboardTitulo.Text = "Meus Chamados";
            if (TxtDashboardSubtitulo != null) TxtDashboardSubtitulo.Text = "Acompanhe suas solicitações de suporte";
            
            // 👤 USUÁRIO: Sem acesso a Usuários e Relatórios
            if (BtnUsuarios != null) BtnUsuarios.Visibility = Visibility.Collapsed;
            if (BtnRelatorios != null) BtnRelatorios.Visibility = Visibility.Collapsed;
            
            Title = "Suporte TI - Meus Chamados";
        }

        private async System.Threading.Tasks.Task CarregarDados()
        {
            try
            {
                await CarregarChamados();
                AtualizarEstatisticas();
                AtualizarChamadosRecentes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task CarregarChamados()
        {
            try
            {
                var chamados = await _apiService.ObterChamadosAsync();
                
                // Filtrar chamados baseado no perfil
                if (_userRole.ToLower() == "usuario")
                {
                    // Usuário comum vê apenas seus chamados
                    _todosChamados = chamados.Where(c => c.EmailSolicitante == _userEmail).ToList();
                }
                else
                {
                    // Gestor e Técnico veem todos
                    _todosChamados = chamados;
                }
                
                DgChamados.ItemsSource = _todosChamados;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar chamados: {ex.Message}", "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AtualizarEstatisticas()
        {
            var total = _todosChamados.Count;
            var abertos = _todosChamados.Count(c => c.Status == "Aberto");
            var emAndamento = _todosChamados.Count(c => c.Status == "Em Andamento");
            var resolvidos = _todosChamados.Count(c => c.Status == "Resolvido");

            TxtTotalChamados.Text = total.ToString();
            TxtAbertos.Text = abertos.ToString();
            TxtEmAndamento.Text = emAndamento.ToString();
            TxtResolvidos.Text = resolvidos.ToString();
        }

        private void AtualizarChamadosRecentes()
        {
            var recentes = _todosChamados
                .OrderByDescending(c => c.CriadoEm)
                .Take(5)
                .ToList();
            
            ListChamadosRecentes.ItemsSource = recentes;
        }

        // NAVEGAÇÃO
        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            DashboardView.Visibility = Visibility.Visible;
            ChamadosView.Visibility = Visibility.Collapsed;
            
            // Atualizar estilo dos botões
            BtnDashboard.Background = new SolidColorBrush(Color.FromRgb(33, 150, 243));
            BtnDashboard.Foreground = Brushes.White;
            BtnChamados.ClearValue(Button.BackgroundProperty);
            BtnChamados.ClearValue(Button.ForegroundProperty);
        }

        private void BtnChamados_Click(object sender, RoutedEventArgs e)
        {
            DashboardView.Visibility = Visibility.Collapsed;
            ChamadosView.Visibility = Visibility.Visible;
            
            // Atualizar estilo dos botões
            BtnChamados.Background = new SolidColorBrush(Color.FromRgb(33, 150, 243));
            BtnChamados.Foreground = Brushes.White;
            BtnDashboard.ClearValue(Button.BackgroundProperty);
            BtnDashboard.ClearValue(Button.ForegroundProperty);
        }

        private void BtnNovo_Click(object sender, RoutedEventArgs e)
        {
            var formWindow = new ChamadoFormWindow(_apiService, _userEmail, null);
            formWindow.Owner = this;
            
            if (formWindow.ShowDialog() == true)
            {
                _ = CarregarDados();
            }
        }

        private void BtnRelatorios_Click(object sender, RoutedEventArgs e)
        {
            var relatoriosWindow = new RelatoriosWindow(_apiService, _userRole);
            relatoriosWindow.Owner = this;
            relatoriosWindow.ShowDialog();
        }

        private void BtnNotificacoes_Click(object sender, RoutedEventArgs e)
        {
            var notificacaoWindow = new NotificacaoWindow();
            notificacaoWindow.Owner = this;
            notificacaoWindow.ShowDialog();
        }

        private void BtnUsuarios_Click(object sender, RoutedEventArgs e)
        {
            var usuariosWindow = new UsuariosWindow(_apiService);
            usuariosWindow.Owner = this;
            usuariosWindow.ShowDialog();
        }

        private void BtnChat_Click(object sender, RoutedEventArgs e)
        {
            var chatWindow = new ChatWindow(_apiService);
            chatWindow.Owner = this;
            chatWindow.ShowDialog();
        }

        private async void BtnAtualizar_Click(object sender, RoutedEventArgs e)
        {
            await CarregarDados();
            MessageBox.Show("Dados atualizados com sucesso!", "Atualizado",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSair_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Deseja realmente sair?", "Confirmar",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }

        // AÇÕES DOS CHAMADOS
        private void BtnVer_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var detalhesWindow = new ChamadoDetalhesWindow(_apiService, id, _userEmail, _userRole);
                detalhesWindow.Owner = this;
                detalhesWindow.ShowDialog();
                _ = CarregarDados();
            }
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var chamado = _todosChamados.FirstOrDefault(c => c.Id == id);
                if (chamado != null)
                {
                    var formWindow = new ChamadoFormWindow(_apiService, _userEmail, chamado.Id);
                    formWindow.Owner = this;
                    
                    if (formWindow.ShowDialog() == true)
                    {
                        _ = CarregarDados();
                    }
                }
            }
        }

        private async void BtnExcluir_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var result = MessageBox.Show("Deseja realmente excluir este chamado?", "Confirmar Exclusão",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _apiService.ExcluirChamadoAsync(id);
                        MessageBox.Show("Chamado excluído com sucesso!", "Sucesso",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        await CarregarDados();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao excluir chamado: {ex.Message}", "Erro",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void DgChamados_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DgChamados.SelectedItem is Chamado chamado)
            {
                var detalhesWindow = new ChamadoDetalhesWindow(_apiService, chamado.Id, _userEmail, _userRole);
                detalhesWindow.Owner = this;
                detalhesWindow.ShowDialog();
                _ = CarregarDados();
            }
        }

        private void ChamadoItem_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is Chamado chamado)
            {
                var detalhesWindow = new ChamadoDetalhesWindow(_apiService, chamado.Id, _userEmail, _userRole);
                detalhesWindow.Owner = this;
                detalhesWindow.ShowDialog();
                _ = CarregarDados();
            }
        }

        // BUSCA
        private void TxtBusca_GotFocus(object sender, RoutedEventArgs e)
        {
            if (TxtBusca == null) return;
            
            if (TxtBusca.Text == "🔍 Buscar...")
            {
                TxtBusca.Text = "";
                TxtBusca.Foreground = Brushes.Black;
            }
        }

        private void TxtBusca_LostFocus(object sender, RoutedEventArgs e)
        {
            if (TxtBusca == null) return;
            
            if (string.IsNullOrWhiteSpace(TxtBusca.Text))
            {
                TxtBusca.Text = "🔍 Buscar...";
                TxtBusca.Foreground = new SolidColorBrush(Color.FromRgb(117, 117, 117));
            }
        }

        private void TxtBusca_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Proteção contra null durante inicialização
            if (TxtBusca == null || DgChamados == null || _todosChamados == null)
                return;

            if (TxtBusca.Text == "🔍 Buscar..." || string.IsNullOrWhiteSpace(TxtBusca.Text))
            {
                DgChamados.ItemsSource = _todosChamados;
                return;
            }

            var termo = TxtBusca.Text.ToLower();
            var filtrados = _todosChamados.Where(c =>
                c.Titulo.ToLower().Contains(termo) ||
                c.Categoria.ToLower().Contains(termo) ||
                c.Status.ToLower().Contains(termo) ||
                c.EmailSolicitante.ToLower().Contains(termo) ||
                c.Id.ToString().Contains(termo)
            ).ToList();

            DgChamados.ItemsSource = filtrados;
        }

        // HELPERS PARA ENCONTRAR CONTROLES VISUAIS
        private static T GetVisualChild<T>(DependencyObject parent) where T : Visual
        {
            T child = default(T);
            int numVisuals = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < numVisuals; i++)
            {
                Visual v = (Visual)VisualTreeHelper.GetChild(parent, i);
                child = v as T;
                if (child == null)
                {
                    child = GetVisualChild<T>(v);
                }
                if (child != null)
                {
                    break;
                }
            }
            return child;
        }

        protected override void OnClosed(EventArgs e)
        {
            _notificacaoService.NotificacoesAtualizadas -= OnNotificacoesAtualizadas;
            base.OnClosed(e);
        }

        private static T FindVisualChild<T>(DependencyObject parent, string childName) where T : DependencyObject
        {
            if (parent == null) return null;

            T foundChild = null;
            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);

            for (int i = 0; i < childrenCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                
                if (child is T typedChild && (string.IsNullOrEmpty(childName) || 
                    (child is FrameworkElement fe && fe.Name == childName)))
                {
                    foundChild = typedChild;
                    break;
                }

                foundChild = FindVisualChild<T>(child, childName);
                if (foundChild != null) break;
            }

            return foundChild;
        }

        // Botões da barra de título customizada
        private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                // Double-click para maximizar/restaurar
                BtnMaximize_Click(sender, e);
                return;
            }
            DragMove();
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void BtnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
                BtnMaximize.Content = "☐";
            }
            else
            {
                WindowState = WindowState.Maximized;
                BtnMaximize.Content = "❐";
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
