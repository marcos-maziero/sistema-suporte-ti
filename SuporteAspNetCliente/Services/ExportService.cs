using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SuporteAspNetCliente.Models;

namespace SuporteAspNetCliente.Services
{
    public class ExportService
    {
        public byte[] GerarExcel(List<Chamado> chamados, string tipoRelatorio = "completo")
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Relatório de Chamados");

            // Cabeçalho com estilo
            worksheet.Cell(1, 1).Value = "RELATÓRIO DE CHAMADOS - SISTEMA DE SUPORTE TI";
            worksheet.Range(1, 1, 1, 7).Merge();
            worksheet.Range(1, 1, 1, 7).Style
                .Fill.SetBackgroundColor(XLColor.FromHtml("#667eea"))
                .Font.SetBold().Font.SetFontColor(XLColor.White)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            // Data do relatório
            worksheet.Cell(2, 1).Value = $"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}";
            worksheet.Range(2, 1, 2, 7).Merge();
            worksheet.Range(2, 1, 2, 7).Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            // Estatísticas
            var rowStart = 4;
            worksheet.Cell(rowStart, 1).Value = "ESTATÍSTICAS GERAIS";
            worksheet.Range(rowStart, 1, rowStart, 2).Merge();
            worksheet.Range(rowStart, 1, rowStart, 2).Style
                .Fill.SetBackgroundColor(XLColor.FromHtml("#764ba2"))
                .Font.SetBold().Font.SetFontColor(XLColor.White);

            worksheet.Cell(rowStart + 1, 1).Value = "Total de Chamados:";
            worksheet.Cell(rowStart + 1, 2).Value = chamados.Count;
            
            var resolvidos = chamados.Count(c => c.Status == "Resolvido" || c.Status == "Fechado");
            worksheet.Cell(rowStart + 2, 1).Value = "Taxa de Resolução:";
            worksheet.Cell(rowStart + 2, 2).Value = chamados.Count > 0 
                ? $"{(resolvidos * 100.0 / chamados.Count):F1}%"
                : "0%";

            worksheet.Cell(rowStart + 3, 1).Value = "Tempo Médio:";
            worksheet.Cell(rowStart + 3, 2).Value = chamados.Any() 
                ? $"{chamados.Average(c => (DateTime.Now - c.CriadoEm).TotalHours):F1}h"
                : "0h";

            // Tabela de dados
            var tableStart = rowStart + 5;
            var currentRow = tableStart;

            // Cabeçalhos das colunas
            var headers = new[] { "ID", "Título", "Categoria", "Prioridade", "Status", "Solicitante", "Data Criação" };
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(currentRow, i + 1).Value = headers[i];
                worksheet.Cell(currentRow, i + 1).Style
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#667eea"))
                    .Font.SetBold().Font.SetFontColor(XLColor.White)
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            }

            // Dados
            currentRow++;
            foreach (var chamado in chamados.OrderByDescending(c => c.CriadoEm))
            {
                worksheet.Cell(currentRow, 1).Value = chamado.Id;
                worksheet.Cell(currentRow, 2).Value = chamado.Titulo ?? "Sem título";
                worksheet.Cell(currentRow, 3).Value = chamado.Categoria ?? "Sem categoria";
                worksheet.Cell(currentRow, 4).Value = chamado.Prioridade ?? "Média";
                worksheet.Cell(currentRow, 5).Value = chamado.Status ?? "Aberto";
                worksheet.Cell(currentRow, 6).Value = chamado.EmailSolicitante ?? "Sem email";
                worksheet.Cell(currentRow, 7).Value = chamado.CriadoEm.ToString("dd/MM/yyyy HH:mm");

                // Cores alternadas nas linhas
                if ((currentRow - tableStart) % 2 == 0)
                {
                    worksheet.Range(currentRow, 1, currentRow, 7).Style
                        .Fill.SetBackgroundColor(XLColor.FromHtml("#f3f4f6"));
                }

                currentRow++;
            }

            // Ajustar largura das colunas
            worksheet.Columns().AdjustToContents();

            // Salvar em memória
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] GerarPDF(List<Chamado> chamados, string tipoRelatorio = "completo")
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    // Cabeçalho
                    page.Header().Column(column =>
                    {
                        column.Item().Background(Colors.Purple.Lighten2).Padding(10).Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("RELATÓRIO DE CHAMADOS")
                                    .FontSize(18).Bold().FontColor(Colors.White);
                                col.Item().Text("Sistema de Suporte TI")
                                    .FontSize(12).FontColor(Colors.White);
                            });
                        });

                        column.Item().PaddingVertical(5).Text($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(10).Italic().AlignRight();
                    });

                    // Conteúdo
                    page.Content().Column(column =>
                    {
                        // Estatísticas
                        column.Item().PaddingVertical(10).Background(Colors.Grey.Lighten4).Padding(10).Row(row =>
                        {
                            var resolvidos = chamados.Count(c => c.Status == "Resolvido" || c.Status == "Fechado");
                            var taxaResolucao = chamados.Count > 0 ? (resolvidos * 100.0 / chamados.Count) : 0;
                            var tempoMedio = chamados.Any() ? chamados.Average(c => (DateTime.Now - c.CriadoEm).TotalHours) : 0;

                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("ESTATÍSTICAS GERAIS").Bold().FontSize(14);
                                col.Item().PaddingTop(5).Text($"Total de Chamados: {chamados.Count}");
                                col.Item().Text($"Taxa de Resolução: {taxaResolucao:F1}%");
                                col.Item().Text($"Tempo Médio: {tempoMedio:F1}h");
                            });
                        });

                        // Tabela de Chamados
                        column.Item().PaddingTop(15).Text("DETALHAMENTO DOS CHAMADOS").Bold().FontSize(14);

                        column.Item().PaddingTop(10).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(40);  // ID
                                columns.RelativeColumn(3);   // Título
                                columns.RelativeColumn(2);   // Categoria
                                columns.RelativeColumn(1);   // Prioridade
                                columns.RelativeColumn(1);   // Status
                                columns.RelativeColumn(2);   // Data
                            });

                            // Cabeçalho
                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Purple.Lighten2).Padding(5)
                                    .Text("ID").FontColor(Colors.White).Bold();
                                header.Cell().Background(Colors.Purple.Lighten2).Padding(5)
                                    .Text("Título").FontColor(Colors.White).Bold();
                                header.Cell().Background(Colors.Purple.Lighten2).Padding(5)
                                    .Text("Categoria").FontColor(Colors.White).Bold();
                                header.Cell().Background(Colors.Purple.Lighten2).Padding(5)
                                    .Text("Prioridade").FontColor(Colors.White).Bold();
                                header.Cell().Background(Colors.Purple.Lighten2).Padding(5)
                                    .Text("Status").FontColor(Colors.White).Bold();
                                header.Cell().Background(Colors.Purple.Lighten2).Padding(5)
                                    .Text("Criado Em").FontColor(Colors.White).Bold();
                            });

                            // Dados
                            var index = 0;
                            foreach (var chamado in chamados.OrderByDescending(c => c.CriadoEm).Take(50)) // Limitado a 50 para não sobrecarregar
                            {
                                var bgColor = index++ % 2 == 0 ? Colors.White : Colors.Grey.Lighten5;

                                table.Cell().Background(bgColor).Padding(5).Text(chamado.Id.ToString());
                                table.Cell().Background(bgColor).Padding(5).Text(chamado.Titulo ?? "Sem título");
                                table.Cell().Background(bgColor).Padding(5).Text(chamado.Categoria ?? "-");
                                table.Cell().Background(bgColor).Padding(5).Text(chamado.Prioridade ?? "-");
                                table.Cell().Background(bgColor).Padding(5).Text(chamado.Status ?? "-");
                                table.Cell().Background(bgColor).Padding(5).Text(chamado.CriadoEm.ToString("dd/MM/yyyy"));
                            }
                        });

                        if (chamados.Count > 50)
                        {
                            column.Item().PaddingTop(10).Text($"* Mostrando os 50 chamados mais recentes de um total de {chamados.Count}")
                                .FontSize(9).Italic();
                        }
                    });

                    // Rodapé
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Página ");
                        text.CurrentPageNumber();
                        text.Span(" de ");
                        text.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }
    }
}
