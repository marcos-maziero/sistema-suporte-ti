using System;
using System.Windows;
using System.Windows.Media;

namespace SuporteWpfCliente
{
    public partial class SweetAlertWindow : Window
    {
        public enum AlertType
        {
            Success,
            Error,
            Warning,
            Info,
            Question
        }

        public bool Confirmado { get; private set; }

        public SweetAlertWindow(string titulo, string mensagem, AlertType tipo = AlertType.Success, bool mostrarCancelar = false)
        {
            InitializeComponent();
            
            TxtTitulo.Text = titulo;
            TxtMensagem.Text = mensagem;
            BtnCancelar.Visibility = mostrarCancelar ? Visibility.Visible : Visibility.Collapsed;
            
            ConfigurarTipo(tipo);
            
            // Animação de entrada suave
            this.Opacity = 0;
            this.Loaded += (s, e) =>
            {
                var anim = new System.Windows.Media.Animation.DoubleAnimation
                {
                    From = 0,
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new System.Windows.Media.Animation.CubicEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut }
                };
                this.BeginAnimation(OpacityProperty, anim);
            };
        }

        private void ConfigurarTipo(AlertType tipo)
        {
            LinearGradientBrush gradiente;
            string icone;
            
            switch (tipo)
            {
                case AlertType.Success:
                    gradiente = new LinearGradientBrush
                    {
                        StartPoint = new Point(0, 0),
                        EndPoint = new Point(1, 1)
                    };
                    gradiente.GradientStops.Add(new GradientStop(Color.FromRgb(76, 175, 80), 0));
                    gradiente.GradientStops.Add(new GradientStop(Color.FromRgb(102, 187, 106), 1));
                    icone = "✓";
                    break;
                    
                case AlertType.Error:
                    gradiente = new LinearGradientBrush
                    {
                        StartPoint = new Point(0, 0),
                        EndPoint = new Point(1, 1)
                    };
                    gradiente.GradientStops.Add(new GradientStop(Color.FromRgb(244, 67, 54), 0));
                    gradiente.GradientStops.Add(new GradientStop(Color.FromRgb(229, 57, 53), 1));
                    icone = "✕";
                    break;
                    
                case AlertType.Warning:
                    gradiente = new LinearGradientBrush
                    {
                        StartPoint = new Point(0, 0),
                        EndPoint = new Point(1, 1)
                    };
                    gradiente.GradientStops.Add(new GradientStop(Color.FromRgb(255, 152, 0), 0));
                    gradiente.GradientStops.Add(new GradientStop(Color.FromRgb(251, 140, 0), 1));
                    icone = "⚠";
                    break;
                    
                case AlertType.Info:
                    gradiente = new LinearGradientBrush
                    {
                        StartPoint = new Point(0, 0),
                        EndPoint = new Point(1, 1)
                    };
                    gradiente.GradientStops.Add(new GradientStop(Color.FromRgb(33, 150, 243), 0));
                    gradiente.GradientStops.Add(new GradientStop(Color.FromRgb(30, 136, 229), 1));
                    icone = "ℹ";
                    break;
                    
                case AlertType.Question:
                    gradiente = new LinearGradientBrush
                    {
                        StartPoint = new Point(0, 0),
                        EndPoint = new Point(1, 1)
                    };
                    gradiente.GradientStops.Add(new GradientStop(Color.FromRgb(156, 39, 176), 0));
                    gradiente.GradientStops.Add(new GradientStop(Color.FromRgb(171, 71, 188), 1));
                    icone = "?";
                    break;
                    
                default:
                    gradiente = new LinearGradientBrush
                    {
                        StartPoint = new Point(0, 0),
                        EndPoint = new Point(1, 1)
                    };
                    gradiente.GradientStops.Add(new GradientStop(Color.FromRgb(76, 175, 80), 0));
                    gradiente.GradientStops.Add(new GradientStop(Color.FromRgb(102, 187, 106), 1));
                    icone = "✓";
                    break;
            }
            
            IconeBorder.Background = gradiente;
            TxtIcone.Text = icone;
        }

        public static bool Show(string titulo, string mensagem, AlertType tipo = AlertType.Success)
        {
            var alert = new SweetAlertWindow(titulo, mensagem, tipo, false);
            alert.ShowDialog();
            return alert.Confirmado;
        }

        public static bool ShowQuestion(string titulo, string mensagem)
        {
            var alert = new SweetAlertWindow(titulo, mensagem, AlertType.Question, true);
            alert.ShowDialog();
            return alert.Confirmado;
        }

        private void BtnConfirmar_Click(object sender, RoutedEventArgs e)
        {
            Confirmado = true;
            this.Close();
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            Confirmado = false;
            this.Close();
        }
    }
}
