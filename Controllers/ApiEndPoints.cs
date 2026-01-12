using MassTransit;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Bus;
using RabbitMQ.Relatorios;

namespace RabbitMQ.Controllers
{
    [ApiController]
    [Route("[controller]")]
    internal static class ApiEndPoints 
    {
        public static void AddApiEndpoints(this WebApplication app)
        {
            //Usando IBus
            //app.MapPost("solicitar-relatorio/{name}", async (string name, IBus bus) =>
            //   {
            //       var solicitacao = new SolicitacaoRelatorio()
            //       {
            //           Id = Guid.NewGuid(),
            //           Nome = name,
            //           Status = "Pendente",
            //           ProcessedTime = null
            //       };

            //       //Salvando no banco Fake
            //       Lista.Relatorios.Add(solicitacao);

            //       var eventRequest = new RelatorioSolicitadoEvent(solicitacao.Id, solicitacao.Nome);

            //       await bus.Publish(eventRequest);

            //       return Results.Ok(solicitacao);

            //       //CorrelationId = Sempre bom adicionar Logs por analise muito dificil nessa arquitetura
            //   }
            //);

            app.MapPost("solicitar-relatorio/{name}", async (string name, IPublishBus bus, CancellationToken ct = default ) =>
            {
                var solicitacao = new SolicitacaoRelatorio()
                {
                    Id = Guid.NewGuid(),
                    Nome = name,
                    Status = "Pendente",
                    ProcessedTime = null
                };

                //Salvando no banco Fake
                Lista.Relatorios.Add(solicitacao); 

                var eventRequest = new RelatorioSolicitadoEvent(solicitacao.Id, solicitacao.Nome);

                await bus.PublishAsync(eventRequest, ct);

                return Results.Ok(solicitacao);

                //CorrelationId = Sempre bom adicionar Logs por analise muito dificil nessa arquitetura
            }
);

            app.MapGet("relatorios", () => Lista.Relatorios);

        }
    }
}
