using SuporteWpfCliente.Models;
using SuporteWpfCliente.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;
using WpfColor = System.Windows.Media.Color;
using WpfColors = System.Windows.Media.Colors;
using PdfColors = QuestPDF.Helpers.Colors;

namespace SuporteWpfCliente
{
    public partial class RelatoriosWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly string _userRole;
        private List<Chamado> _chamados = new();

        public RelatoriosWindow(ApiService apiService, string userRole)
        {
            InitializeComponent();
            _apiService = apiService;
            _userRole = userRole;

            // Configurar licença QuestPDF
            QuestPDF.Settings.License = LicenseType.Community;

            // Definir datas padrão (último mês)
            DpFim.SelectedDate = DateTime.Now;
            DpInicio.SelectedDate = DateTime.Now.AddMonths(-1);

            _ = CarregarDados();
        }

        private async System.Threading.Tasks.Task CarregarDados()
        {
            try
            {
                _chamados = await _apiService.ObterChamadosAsync();
                AtualizarEstatisticas();
                GerarRelatorio();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AtualizarEstatisticas()
        {
            var chamadosFiltrados = FiltrarChamadosPorData();

            TxtTotalChamados.Text = chamadosFiltrados.Count.ToString();

            var resolvidos = chamadosFiltrados.Count(c => c.Status == "Resolvido" || c.Status == "Fechado");
            var taxaResolucao = chamadosFiltrados.Count > 0 ? (resolvidos * 100.0 / chamadosFiltrados.Count) : 0;
            TxtTaxaResolucao.Text = $"{taxaResolucao:F1}%";

            // Calcular tempo médio de resolução (simulado)
            var tempoMedio = chamadosFiltrados.Any() ? 
                chamadosFiltrados.Average(c => (c.AtualizadoEm ?? c.CriadoEm).Subtract(c.CriadoEm).TotalHours) : 0;
            TxtTempoMedio.Text = $"{tempoMedio:F1}h";

            // Contar usuários únicos
            var usuarios = chamadosFiltrados.Select(c => c.EmailSolicitante).Distinct().Count();
            TxtTotalUsuarios.Text = usuarios.ToString();
        }

        private List<Chamado> FiltrarChamadosPorData()
        {
            var inicio = DpInicio.SelectedDate ?? DateTime.MinValue;
            var fim = DpFim.SelectedDate?.AddDays(1) ?? DateTime.MaxValue;

            return _chamados.Where(c => c.CriadoEm >= inicio && c.CriadoEm < fim).ToList();
        }

        private void BtnGerar_Click(object sender, RoutedEventArgs e)
        {
            AtualizarEstatisticas();
            GerarRelatorio();
            DesenharGrafico();
        }

        private void GerarRelatorio()
        {
            var chamadosFiltrados = FiltrarChamadosPorData();
            var tipoSelecionado = (CbTipoRelatorio.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString();

            object dados = null;

            switch (tipoSelecionado)
            {
                case "Chamados por Status":
                    dados = chamadosFiltrados
                        .GroupBy(c => c.Status)
                        .Select(g => new { Status = g.Key, Quantidade = g.Count() })
                        .OrderByDescending(x => x.Quantidade)
                        .ToList();
                    break;

                case "Chamados por Categoria":
                    dados = chamadosFiltrados
                        .GroupBy(c => c.Categoria)
                        .Select(g => new { Categoria = g.Key, Quantidade = g.Count() })
                        .OrderByDescending(x => x.Quantidade)
                        .ToList();
                    break;

                case "Chamados por Prioridade":
                    dados = chamadosFiltrados
                        .GroupBy(c => c.Prioridade)
                        .Select(g => new { Prioridade = g.Key, Quantidade = g.Count() })
                        .OrderByDescending(x => x.Quantidade)
                        .ToList();
                    break;

                case "Chamados por Técnico":
                    dados = chamadosFiltrados
                        .Where(c => !string.IsNullOrEmpty(c.TecnicoResponsavel))
                        .GroupBy(c => c.TecnicoResponsavel)
                        .Select(g => new { Tecnico = g.Key, Quantidade = g.Count() })
                        .OrderByDescending(x => x.Quantidade)
                        .ToList();
                    break;

                case "Tempo Médio de Resolução":
                    dados = chamadosFiltrados
                        .Where(c => c.Status == "Resolvido" || c.Status == "Fechado")
                        .Select(c => new
                        {
                            Id = c.Id,
                            Titulo = c.Titulo,
                            TempoResolucao = $"{(c.AtualizadoEm ?? c.CriadoEm).Subtract(c.CriadoEm).TotalHours:F1}h"
                        })
                        .ToList();
                    break;

                default: // Relatório Completo
                    dados = chamadosFiltrados.Select(c => new
                    {
                        c.Id,
                        c.Titulo,
                        c.Categoria,
                        c.Prioridade,
                        c.Status,
                        c.EmailSolicitante,
                        CriadoEm = c.CriadoEm.ToString("dd/MM/yyyy HH:mm")
                    }).ToList();
                    break;
            }

            if (dados != null)
            {
                DgRelatorio.ItemsSource = dados as System.Collections.IEnumerable;
            }
        }

        private void DesenharGrafico()
        {
            CanvasGrafico.Children.Clear();
            var chamadosFiltrados = FiltrarChamadosPorData();

            var statusGroup = chamadosFiltrados
                .GroupBy(c => c.Status)
                .Select(g => new { Status = g.Key, Quantidade = g.Count() })
                .OrderByDescending(x => x.Quantidade)
                .ToList();

            if (!statusGroup.Any()) return;

            var maxQtd = statusGroup.Max(x => x.Quantidade);
            var larguraBarra = CanvasGrafico.ActualWidth > 0 ? CanvasGrafico.ActualWidth / statusGroup.Count : 150;
            var cores = new[] { "#2196F3", "#4CAF50", "#FF9800", "#F44336", "#9C27B0" };

            for (int i = 0; i < statusGroup.Count; i++)
            {
                var item = statusGroup[i];
                var altura = (item.Quantidade / (double)maxQtd) * 180;
                var x = i * larguraBarra + 20;

                // Barra
                var rect = new Rectangle
                {
                    Width = larguraBarra - 40,
                    Height = altura,
                    Fill = new SolidColorBrush((WpfColor)ColorConverter.ConvertFromString(cores[i % cores.Length])),
                    RadiusX = 5,
                    RadiusY = 5
                };
                System.Windows.Controls.Canvas.SetLeft(rect, x);
                System.Windows.Controls.Canvas.SetBottom(rect, 50);
                CanvasGrafico.Children.Add(rect);

                // Valor
                var txtValor = new System.Windows.Controls.TextBlock
                {
                    Text = item.Quantidade.ToString(),
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Black
                };
                System.Windows.Controls.Canvas.SetLeft(txtValor, x + (larguraBarra - 40) / 2 - 10);
                System.Windows.Controls.Canvas.SetBottom(txtValor, altura + 55);
                CanvasGrafico.Children.Add(txtValor);

                // Label
                var txtLabel = new System.Windows.Controls.TextBlock
                {
                    Text = item.Status,
                    FontSize = 12,
                    Foreground = new SolidColorBrush(WpfColors.Gray),
                    Width = larguraBarra - 40,
                    TextAlignment = TextAlignment.Center
                };
                System.Windows.Controls.Canvas.SetLeft(txtLabel, x);
                System.Windows.Controls.Canvas.SetBottom(txtLabel, 25);
                CanvasGrafico.Children.Add(txtLabel);
            }
        }

        private void BtnExportarPDF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var chamadosFiltrados = FiltrarChamadosPorData();
                
                var saveDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "PDF Files (*.pdf)|*.pdf",
                    FileName = $"Relatorio_Chamados_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    GerarPDF(saveDialog.FileName, chamadosFiltrados);
                    MessageBox.Show($"PDF gerado com sucesso!\n\nSalvo em: {saveDialog.FileName}",
                        "Exportar PDF", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    // Abrir o arquivo
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = saveDialog.FileName,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar PDF: {ex.Message}", "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnExportarExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var chamadosFiltrados = FiltrarChamadosPorData();
                
                var saveDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"Relatorio_Chamados_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    GerarExcel(saveDialog.FileName, chamadosFiltrados);
                    MessageBox.Show($"Excel gerado com sucesso!\n\nSalvo em: {saveDialog.FileName}",
                        "Exportar Excel", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    // Abrir o arquivo
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = saveDialog.FileName,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar Excel: {ex.Message}", "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnFechar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void GerarPDF(string caminhoArquivo, List<Chamado> chamados)
        {
            var document = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.Header().Element(ComposeHeader);
                    page.Content().Element(c => ComposeContent(c, chamados));
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Página ");
                        text.CurrentPageNumber();
                        text.Span(" de ");
                        text.TotalPages();
                    });
                });
            });

            document.GeneratePdf(caminhoArquivo);
        }

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text("📊 Relatório de Chamados de TI").FontSize(20).Bold()
                        .FontColor(PdfColors.Purple.Darken2);
                    column.Item().Text($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(10)
                        .FontColor(PdfColors.Grey.Darken1);
                    column.Item().PaddingBottom(20);
                });
            });
        }

        private void ComposeContent(IContainer container, List<Chamado> chamados)
        {
            container.Column(column =>
            {
                // Estatísticas
                column.Item().Row(row =>
                {
                    row.RelativeItem().Background(PdfColors.Blue.Lighten3).Padding(10).Text($"Total: {chamados.Count}").Bold();
                    row.RelativeItem().Background(PdfColors.Orange.Lighten3).Padding(10).Text($"Abertos: {chamados.Count(c => c.Status == "Aberto")}").Bold();
                    row.RelativeItem().Background(PdfColors.Green.Lighten3).Padding(10).Text($"Fechados: {chamados.Count(c => c.Status == "Fechado")}").Bold();
                });

                column.Item().PaddingVertical(20);

                // Tabela
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(40);
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(1.5f);
                        columns.RelativeColumn(1.5f);
                    });

                    // Header
                    table.Header(header =>
                    {
                        header.Cell().Background(PdfColors.Purple.Darken2).Padding(5).Text("ID").FontColor(PdfColors.White).Bold();
                        header.Cell().Background(PdfColors.Purple.Darken2).Padding(5).Text("Título").FontColor(PdfColors.White).Bold();
                        header.Cell().Background(PdfColors.Purple.Darken2).Padding(5).Text("Categoria").FontColor(PdfColors.White).Bold();
                        header.Cell().Background(PdfColors.Purple.Darken2).Padding(5).Text("Prioridade").FontColor(PdfColors.White).Bold();
                        header.Cell().Background(PdfColors.Purple.Darken2).Padding(5).Text("Status").FontColor(PdfColors.White).Bold();
                    });

                    // Rows (limitar a 50 para não estourar o PDF)
                    foreach (var chamado in chamados.Take(50))
                    {
                        table.Cell().BorderBottom(1).BorderColor(PdfColors.Grey.Lighten2).Padding(5).Text(chamado.Id.ToString());
                        table.Cell().BorderBottom(1).BorderColor(PdfColors.Grey.Lighten2).Padding(5).Text(chamado.Titulo);
                        table.Cell().BorderBottom(1).BorderColor(PdfColors.Grey.Lighten2).Padding(5).Text(chamado.Categoria);
                        table.Cell().BorderBottom(1).BorderColor(PdfColors.Grey.Lighten2).Padding(5).Text(chamado.Prioridade);
                        table.Cell().BorderBottom(1).BorderColor(PdfColors.Grey.Lighten2).Padding(5).Text(chamado.Status);
                    }
                });

                if (chamados.Count > 50)
                {
                    column.Item().PaddingTop(10).Text($"⚠️ Mostrando apenas os primeiros 50 de {chamados.Count} chamados")
                        .FontSize(10).Italic().FontColor(PdfColors.Orange.Darken1);
                }
            });
        }

        private void GerarExcel(string caminhoArquivo, List<Chamado> chamados)
        {
            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Chamados");

            // Header estilizado
            worksheet.Cell(1, 1).Value = "📊 RELATÓRIO DE CHAMADOS DE TI";
            worksheet.Range(1, 1, 1, 7).Merge().Style
                .Font.SetBold().Font.SetFontSize(16)
                .Fill.SetBackgroundColor(ClosedXML.Excel.XLColor.FromHtml("#667eea"))
                .Font.SetFontColor(ClosedXML.Excel.XLColor.White)
                .Alignment.SetHorizontal(ClosedXML.Excel.XLAlignmentHorizontalValues.Center);

            worksheet.Cell(2, 1).Value = $"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}";
            worksheet.Range(2, 1, 2, 7).Merge().Style
                .Font.SetItalic()
                .Alignment.SetHorizontal(ClosedXML.Excel.XLAlignmentHorizontalValues.Center);

            // Estatísticas
            worksheet.Cell(4, 1).Value = "Total de Chamados:";
            worksheet.Cell(4, 2).Value = chamados.Count;
            worksheet.Cell(4, 3).Value = "Abertos:";
            worksheet.Cell(4, 4).Value = chamados.Count(c => c.Status == "Aberto");
            worksheet.Cell(4, 5).Value = "Fechados:";
            worksheet.Cell(4, 6).Value = chamados.Count(c => c.Status == "Fechado");

            var statsRange = worksheet.Range(4, 1, 4, 6);
            statsRange.Style.Fill.SetBackgroundColor(ClosedXML.Excel.XLColor.FromHtml("#f3f4f6"))
                .Font.SetBold();

            // Cabeçalhos da tabela
            int row = 6;
            worksheet.Cell(row, 1).Value = "ID";
            worksheet.Cell(row, 2).Value = "Título";
            worksheet.Cell(row, 3).Value = "Descrição";
            worksheet.Cell(row, 4).Value = "Categoria";
            worksheet.Cell(row, 5).Value = "Prioridade";
            worksheet.Cell(row, 6).Value = "Status";
            worksheet.Cell(row, 7).Value = "Data Criação";

            var headerRange = worksheet.Range(row, 1, row, 7);
            headerRange.Style
                .Fill.SetBackgroundColor(ClosedXML.Excel.XLColor.FromHtml("#764ba2"))
                .Font.SetFontColor(ClosedXML.Excel.XLColor.White)
                .Font.SetBold()
                .Alignment.SetHorizontal(ClosedXML.Excel.XLAlignmentHorizontalValues.Center);

            // Dados
            row++;
            foreach (var chamado in chamados)
            {
                worksheet.Cell(row, 1).Value = chamado.Id;
                worksheet.Cell(row, 2).Value = chamado.Titulo;
                worksheet.Cell(row, 3).Value = chamado.Descricao;
                worksheet.Cell(row, 4).Value = chamado.Categoria;
                worksheet.Cell(row, 5).Value = chamado.Prioridade;
                worksheet.Cell(row, 6).Value = chamado.Status;
                worksheet.Cell(row, 7).Value = chamado.CriadoEm.ToString("dd/MM/yyyy HH:mm");

                // Cores alternadas
                if (row % 2 == 0)
                {
                    worksheet.Range(row, 1, row, 7).Style.Fill.SetBackgroundColor(ClosedXML.Excel.XLColor.FromHtml("#f9fafb"));
                }

                row++;
            }

            // Ajustar largura das colunas
            worksheet.Columns().AdjustToContents();

            workbook.SaveAs(caminhoArquivo);
        }
    }
}
