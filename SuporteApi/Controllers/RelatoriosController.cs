using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuporteApi.Data;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ClosedXML.Excel;

namespace SuporteApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RelatoriosController : ControllerBase
    {
        private readonly SuporteContext _context;

        public RelatoriosController(SuporteContext context)
        {
            _context = context;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        [HttpGet("exportar-pdf")]
        public async Task<IActionResult> ExportarPdf([FromQuery] string? dataInicio, [FromQuery] string? dataFim)
        {
            var filtro = new FiltroRelatorioDto
            {
                DataInicio = !string.IsNullOrEmpty(dataInicio) ? DateTime.Parse(dataInicio) : null,
                DataFim = !string.IsNullOrEmpty(dataFim) ? DateTime.Parse(dataFim) : null
            };
            
            var chamados = await ObterChamadosFiltrados(filtro);

            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .Text($"Relatório de Chamados - {DateTime.Now:dd/MM/yyyy HH:mm}")
                        .SemiBold().FontSize(16).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(col =>
                        {
                            col.Item().Text($"Período: {filtro.DataInicio?.ToString("dd/MM/yyyy") ?? "N/A"} até {filtro.DataFim?.ToString("dd/MM/yyyy") ?? "N/A"}");
                            col.Item().Text($"Tipo de Relatório: {filtro.TipoRelatorio}");
                            col.Item().PaddingVertical(0.5f, Unit.Centimetre);

                            // Tabela de chamados
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(40);  // ID
                                    columns.RelativeColumn(3);    // Título
                                    columns.RelativeColumn(2);    // Categoria
                                    columns.RelativeColumn(2);    // Status
                                    columns.RelativeColumn(2);    // Prioridade
                                    columns.ConstantColumn(70);   // Data
                                });

                                // Cabeçalho
                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Text("ID").Bold();
                                    header.Cell().Element(CellStyle).Text("Título").Bold();
                                    header.Cell().Element(CellStyle).Text("Categoria").Bold();
                                    header.Cell().Element(CellStyle).Text("Status").Bold();
                                    header.Cell().Element(CellStyle).Text("Prioridade").Bold();
                                    header.Cell().Element(CellStyle).Text("Data").Bold();

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                                    }
                                });

                                // Dados
                                foreach (var chamado in chamados)
                                {
                                    table.Cell().Element(CellStyle).Text(chamado.ChamadoId.ToString());
                                    table.Cell().Element(CellStyle).Text(chamado.Titulo);
                                    table.Cell().Element(CellStyle).Text(chamado.Categoria);
                                    table.Cell().Element(CellStyle).Text(chamado.Status);
                                    table.Cell().Element(CellStyle).Text(chamado.Prioridade);
                                    table.Cell().Element(CellStyle).Text(chamado.DataAbertura.ToString("dd/MM/yyyy"));

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).PaddingVertical(5);
                                    }
                                }
                            });

                            // Estatísticas
                            col.Item().PaddingTop(1, Unit.Centimetre);
                            col.Item().Text($"Total de Chamados: {chamados.Count}").Bold();
                            
                            var porStatus = chamados.GroupBy(c => c.Status).Select(g => new { Status = g.Key, Count = g.Count() });
                            col.Item().Text("Por Status:").Bold();
                            foreach (var item in porStatus)
                            {
                                col.Item().Text($"  • {item.Status}: {item.Count}");
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Página ");
                            x.CurrentPageNumber();
                            x.Span(" de ");
                            x.TotalPages();
                        });
                });
            }).GeneratePdf();

            return File(pdfBytes, "application/pdf", $"Relatorio-{DateTime.Now:yyyy-MM-dd}.pdf");
        }

        [HttpGet("exportar-excel")]
        public async Task<IActionResult> ExportarExcel([FromQuery] string? dataInicio, [FromQuery] string? dataFim)
        {
            var filtro = new FiltroRelatorioDto
            {
                DataInicio = !string.IsNullOrEmpty(dataInicio) ? DateTime.Parse(dataInicio) : null,
                DataFim = !string.IsNullOrEmpty(dataFim) ? DateTime.Parse(dataFim) : null
            };
            
            var chamados = await ObterChamadosFiltrados(filtro);

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Relatório de Chamados");

            // Cabeçalho
            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "Título";
            worksheet.Cell(1, 3).Value = "Descrição";
            worksheet.Cell(1, 4).Value = "Categoria";
            worksheet.Cell(1, 5).Value = "Status";
            worksheet.Cell(1, 6).Value = "Prioridade";
            worksheet.Cell(1, 7).Value = "Data Abertura";
            worksheet.Cell(1, 8).Value = "Data Resolução";

            // Estilo do cabeçalho
            var headerRange = worksheet.Range(1, 1, 1, 8);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Dados
            int row = 2;
            foreach (var chamado in chamados)
            {
                worksheet.Cell(row, 1).Value = chamado.ChamadoId;
                worksheet.Cell(row, 2).Value = chamado.Titulo;
                worksheet.Cell(row, 3).Value = chamado.Descricao;
                worksheet.Cell(row, 4).Value = chamado.Categoria;
                worksheet.Cell(row, 5).Value = chamado.Status;
                worksheet.Cell(row, 6).Value = chamado.Prioridade;
                worksheet.Cell(row, 7).Value = chamado.DataAbertura.ToString("dd/MM/yyyy HH:mm");
                worksheet.Cell(row, 8).Value = chamado.DataResolucao?.ToString("dd/MM/yyyy HH:mm") ?? "";
                row++;
            }

            // Ajustar largura das colunas
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                       $"Relatorio-{DateTime.Now:yyyy-MM-dd}.xlsx");
        }

        private async Task<List<ChamadoRelatorioDto>> ObterChamadosFiltrados(FiltroRelatorioDto filtro)
        {
            var query = _context.Chamados.AsQueryable();

            if (filtro.DataInicio.HasValue)
                query = query.Where(c => c.CriadoEm >= filtro.DataInicio.Value);

            if (filtro.DataFim.HasValue)
                query = query.Where(c => c.CriadoEm <= filtro.DataFim.Value);

            if (!string.IsNullOrEmpty(filtro.Categoria))
                query = query.Where(c => c.Categoria == filtro.Categoria);

            if (!string.IsNullOrEmpty(filtro.Status))
                query = query.Where(c => c.Status == filtro.Status);

            if (!string.IsNullOrEmpty(filtro.Prioridade))
                query = query.Where(c => c.Prioridade == filtro.Prioridade);

            return await query
                .OrderByDescending(c => c.CriadoEm)
                .Select(c => new ChamadoRelatorioDto
                {
                    ChamadoId = c.Id,
                    Titulo = c.Titulo,
                    Descricao = c.Descricao,
                    Categoria = c.Categoria,
                    Status = c.Status,
                    Prioridade = c.Prioridade,
                    DataAbertura = c.CriadoEm,
                    DataResolucao = c.FechadoEm
                })
                .ToListAsync();
        }
    }

    public class FiltroRelatorioDto
    {
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public string? TipoRelatorio { get; set; }
        public string? Categoria { get; set; }
        public string? Status { get; set; }
        public string? Prioridade { get; set; }
    }

    public class ChamadoRelatorioDto
    {
        public int ChamadoId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Prioridade { get; set; } = string.Empty;
        public DateTime DataAbertura { get; set; }
        public DateTime? DataResolucao { get; set; }
    }
}
