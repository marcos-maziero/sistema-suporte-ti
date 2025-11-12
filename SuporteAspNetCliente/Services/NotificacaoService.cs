using SuporteAspNetCliente.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SuporteAspNetCliente.Services
{
    public class NotificacaoService
    {
        private static NotificacaoService? _instance;
        private readonly List<Notificacao> _notificacoes = new();
        private int _proximoId = 1;

        public static NotificacaoService Instance => _instance ??= new NotificacaoService();

        public event EventHandler? NotificacoesAtualizadas;

        private NotificacaoService()
        {
            // Adicionar notificações de exemplo
            AdicionarNotificacaoExemplo();
        }

        private void AdicionarNotificacaoExemplo()
        {
            Adicionar("Bem-vindo ao Sistema", "Explore as funcionalidades disponíveis", "Info");
            Adicionar("Sistema Atualizado", "Nova versão com melhorias de desempenho", "Sucesso");
        }

        public List<Notificacao> ObterTodas()
        {
            return _notificacoes.OrderByDescending(n => n.CriadoEm).ToList();
        }

        public List<Notificacao> ObterNaoLidas()
        {
            return _notificacoes.Where(n => !n.Lida).OrderByDescending(n => n.CriadoEm).ToList();
        }

        public int ContarNaoLidas()
        {
            return _notificacoes.Count(n => !n.Lida);
        }

        public void Adicionar(string titulo, string mensagem, string tipo, int? chamadoId = null)
        {
            var notificacao = new Notificacao
            {
                Id = _proximoId++,
                Titulo = titulo,
                Mensagem = mensagem,
                Tipo = tipo,
                CriadoEm = DateTime.Now,
                Lida = false,
                ChamadoId = chamadoId
            };

            _notificacoes.Add(notificacao);
            NotificacoesAtualizadas?.Invoke(this, EventArgs.Empty);
        }

        public void MarcarComoLida(int id)
        {
            var notificacao = _notificacoes.FirstOrDefault(n => n.Id == id);
            if (notificacao != null && !notificacao.Lida)
            {
                notificacao.Lida = true;
                NotificacoesAtualizadas?.Invoke(this, EventArgs.Empty);
            }
        }

        public void MarcarTodasComoLidas()
        {
            var naoLidas = _notificacoes.Where(n => !n.Lida).ToList();
            foreach (var notificacao in naoLidas)
            {
                notificacao.Lida = true;
            }
            if (naoLidas.Any())
            {
                NotificacoesAtualizadas?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Limpar()
        {
            _notificacoes.Clear();
            NotificacoesAtualizadas?.Invoke(this, EventArgs.Empty);
        }

        public void SimularNotificacaoNovoChamado(int chamadoId, string titulo)
        {
            Adicionar(
                "Novo Chamado Criado",
                $"Chamado #{chamadoId}: {titulo}",
                "Sucesso",
                chamadoId
            );
        }

        public void SimularNotificacaoStatusAlterado(int chamadoId, string novoStatus)
        {
            string mensagem = novoStatus switch
            {
                "EmAndamento" => $"Chamado #{chamadoId} foi iniciado",
                "Resolvido" => $"Chamado #{chamadoId} foi resolvido",
                "Fechado" => $"Chamado #{chamadoId} foi fechado",
                _ => $"Status do chamado #{chamadoId} foi alterado"
            };

            Adicionar("Status Atualizado", mensagem, "Info", chamadoId);
        }

        public void SimularNotificacaoComentario(int chamadoId, string autor)
        {
            Adicionar(
                "Novo Comentário",
                $"{autor} comentou no chamado #{chamadoId}",
                "Info",
                chamadoId
            );
        }
    }
}
