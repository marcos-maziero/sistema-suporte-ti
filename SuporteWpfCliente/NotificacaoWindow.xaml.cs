using SuporteWpfCliente.Services;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace SuporteWpfCliente
{
    public partial class NotificacaoWindow : Window
    {
        private readonly NotificacaoService _notificacaoService;

        public NotificacaoWindow()
        {
            InitializeComponent();
            _notificacaoService = NotificacaoService.Instance;
            _notificacaoService.NotificacoesAtualizadas += OnNotificacoesAtualizadas;
            CarregarNotificacoes();
        }

        private void OnNotificacoesAtualizadas(object? sender, EventArgs e)
        {
            Dispatcher.Invoke(() => CarregarNotificacoes());
        }

        private void CarregarNotificacoes()
        {
            var notificacoes = _notificacaoService.ObterTodas();
            ListNotificacoes.ItemsSource = notificacoes;

            var naoLidas = _notificacaoService.ContarNaoLidas();
            
            if (naoLidas > 0)
            {
                BadgeNaoLidas.Visibility = Visibility.Visible;
                TxtNaoLidas.Text = naoLidas.ToString();
            }
            else
            {
                BadgeNaoLidas.Visibility = Visibility.Collapsed;
            }

            if (notificacoes.Count == 0)
            {
                ListNotificacoes.Visibility = Visibility.Collapsed;
                PanelVazio.Visibility = Visibility.Visible;
                TxtTotal.Text = "";
            }
            else
            {
                ListNotificacoes.Visibility = Visibility.Visible;
                PanelVazio.Visibility = Visibility.Collapsed;
                TxtTotal.Text = $"{notificacoes.Count} notificação(ões) • {naoLidas} não lida(s)";
            }
        }

        private void Notificacao_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is System.Windows.Controls.Border border && border.Tag is Models.Notificacao notificacao)
            {
                _notificacaoService.MarcarComoLida(notificacao.Id);
                
                // Se tiver ChamadoId, poderia abrir os detalhes do chamado aqui
                if (notificacao.ChamadoId.HasValue)
                {
                    // TODO: Abrir ChamadoDetalhesWindow
                    MessageBox.Show($"Abrir chamado #{notificacao.ChamadoId}", "Notificação",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void BtnMarcarTodasLidas_Click(object sender, RoutedEventArgs e)
        {
            _notificacaoService.MarcarTodasComoLidas();
        }

        private void BtnLimpar_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Deseja realmente limpar todas as notificações?",
                "Confirmar",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                _notificacaoService.Limpar();
            }
        }

        private void BtnFechar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            _notificacaoService.NotificacoesAtualizadas -= OnNotificacoesAtualizadas;
            base.OnClosed(e);
        }
    }

    // Converters
    public class NotificacaoBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool lida)
            {
                return lida ? "#FFFFFF" : "#E3F2FD";
            }
            return "#FFFFFF";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b)
            {
                return b ? Visibility.Collapsed : Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
