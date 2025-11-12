using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SuporteWpfCliente.Services;
using Newtonsoft.Json;

namespace SuporteWpfCliente
{
    public partial class ChatWindow : Window
    {
        private readonly ApiService _api;

        public ChatWindow(ApiService api)
        {
            InitializeComponent();
            _api = api;
            
            // Limpar mensagem inicial ao focar no input
            TxtPergunta.GotFocus += (s, e) => 
            {
                if (PainelConversacao.Children.Count == 1) 
                    PainelConversacao.Children.Clear();
            };
        }

        private async void BtnPerguntar_Click(object sender, RoutedEventArgs e)
        {
            var pergunta = TxtPergunta.Text?.Trim();
            if (string.IsNullOrEmpty(pergunta)) return;

            // Adicionar pergunta do usuário
            AdicionarMensagem(pergunta, true);
            TxtPergunta.Text = string.Empty;

            // Desabilitar controles
            BtnPerguntar.IsEnabled = false;
            BtnPerguntar.Content = "⏳ Processando...";
            TxtPergunta.IsEnabled = false;

            try
            {
                var resp = await _api.PostAsync("api/chat", new { Mensagem = pergunta });

                if (!resp.IsSuccessStatusCode)
                {
                    AdicionarMensagem($"❌ Erro: {resp.StatusCode}", false);
                    return;
                }

                var json = await resp.Content.ReadAsStringAsync();
                dynamic obj = JsonConvert.DeserializeObject(json);

                string resposta = null;
                try { resposta = obj.Resposta ?? obj.resposta; } catch { resposta = json; }

                AdicionarMensagem(resposta ?? "Sem resposta", false);

                // 🎫 Verificar se um chamado foi criado
                try
                {
                    bool chamadoCriado = obj.ChamadoCriado ?? obj.chamadoCriado ?? false;
                    int? chamadoId = obj.ChamadoId ?? obj.chamadoId;

                    if (chamadoCriado && chamadoId != null)
                    {
                        MostrarNotificacaoChamado((int)chamadoId);
                    }
                }
                catch { /* Ignorar se não houver propriedades de chamado */ }
            }
            catch (Exception ex)
            {
                AdicionarMensagem($"❌ Erro: {ex.Message}", false);
            }
            finally
            {
                // Reabilitar controles
                BtnPerguntar.IsEnabled = true;
                BtnPerguntar.Content = "📤 Enviar";
                TxtPergunta.IsEnabled = true;
                TxtPergunta.Focus();
            }
        }

        private void MostrarNotificacaoChamado(int chamadoId)
        {
            var resultado = SweetAlertWindow.ShowQuestion(
                "🎫 Chamado Criado!",
                $"Chamado #{chamadoId} registrado com sucesso!\n\n" +
                $"Seu problema foi detectado e nossa equipe de suporte será notificada.\n\n" +
                $"Deseja visualizar a lista de chamados agora?");

            if (resultado)
            {
                // Fechar janela de chat e voltar para main window
                this.Close();
            }
        }

        private void BtnLimpar_Click(object sender, RoutedEventArgs e)
        {
            var resultado = MessageBox.Show(
                "Deseja realmente limpar todo o histórico de conversas?",
                "Confirmar Limpeza",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                PainelConversacao.Children.Clear();
                TxtPergunta.Text = string.Empty;
                
                // Adicionar mensagem inicial novamente
                var border = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f8f9fa")),
                    Padding = new Thickness(20),
                    CornerRadius = new CornerRadius(10),
                    Margin = new Thickness(0, 0, 0, 10)
                };
                
                MessageBox.Show("Histórico limpo com sucesso!", "Sucesso", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnFechar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void InicializarChat()
        {
            var border = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f8f9fa")),
                Padding = new Thickness(30),
                CornerRadius = new CornerRadius(15),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var stack = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
                
            var emoji = new TextBlock
            {
                Text = "💬",
                FontSize = 48,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var texto1 = new TextBlock
            {
                Text = "Histórico limpo! Como posso ajudá-lo?",
                FontSize = 14,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 10, 0, 0),
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6c757d"))
            };

            stack.Children.Add(emoji);
            stack.Children.Add(texto1);
            border.Child = stack;
            PainelConversacao.Children.Add(border);
        }

        private void AdicionarMensagem(string texto, bool isUsuario)
        {
            // Criar borda da mensagem
            var border = new Border
            {
                MaxWidth = isUsuario ? 600 : 700,
                Padding = new Thickness(15, 12, 15, 12),
                Margin = new Thickness(0, 0, 0, 15),
                CornerRadius = isUsuario 
                    ? new CornerRadius(18, 18, 4, 18) 
                    : new CornerRadius(18, 18, 18, 4),
                HorizontalAlignment = isUsuario ? HorizontalAlignment.Right : HorizontalAlignment.Left
            };

            if (isUsuario)
            {
                border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#007bff"));
                border.Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Colors.Black,
                    Opacity = 0.1,
                    BlurRadius = 4,
                    Direction = 270
                };
            }
            else
            {
                border.Background = Brushes.White;
                border.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#28a745"));
                border.BorderThickness = new Thickness(0, 0, 0, 4);
                border.Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Colors.Black,
                    Opacity = 0.1,
                    BlurRadius = 8,
                    Direction = 270
                };
            }

            // Criar conteúdo
            var stackPanel = new StackPanel();

            var header = new TextBlock
            {
                Text = isUsuario ? "👤 Você" : "🤖 Assistente TI",
                FontWeight = FontWeights.Bold,
                FontSize = 12,
                Foreground = isUsuario 
                    ? Brushes.White 
                    : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#333333")),
                Margin = new Thickness(0, 0, 0, 5)
            };

            var conteudo = new TextBlock
            {
                Text = texto,
                TextWrapping = TextWrapping.Wrap,
                FontSize = 14,
                LineHeight = 22,
                Foreground = isUsuario 
                    ? Brushes.White 
                    : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#333333"))
            };

            var timestamp = new TextBlock
            {
                Text = DateTime.Now.ToString("HH:mm"),
                FontSize = 11,
                Opacity = 0.7,
                Margin = new Thickness(0, 5, 0, 0),
                Foreground = isUsuario ? Brushes.White : Brushes.Gray
            };

            stackPanel.Children.Add(header);
            stackPanel.Children.Add(conteudo);
            stackPanel.Children.Add(timestamp);

            border.Child = stackPanel;
            PainelConversacao.Children.Add(border);

            // Scroll automático
            ScrollConversacao.ScrollToEnd();
        }
    }
}
