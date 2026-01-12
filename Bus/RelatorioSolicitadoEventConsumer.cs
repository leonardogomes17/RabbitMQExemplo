using MassTransit;
using RabbitMQ.Relatorios;

namespace RabbitMQ.Bus
{
    internal sealed class RelatorioSolicitadoEventConsumer : IConsumer<RelatorioSolicitadoEvent>
    {
        private readonly ILogger<RelatorioSolicitadoEvent> _logger;

        public RelatorioSolicitadoEventConsumer(ILogger<RelatorioSolicitadoEvent> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<RelatorioSolicitadoEvent> context) 
        {
            var message  = context.Message;
            _logger.LogInformation("Processando Relatorio Id:{Id}, Nome:{Nome}", message.Id, message.Name);

            //Delay
            await Task.Delay(10000);

            //Atualizando Status
            var relatorio = Lista.Relatorios.FirstOrDefault(x => x.Id == message.Id);

            if (relatorio != null) 
            {
                relatorio.Status = "Completado!";
                relatorio.ProcessedTime = DateTime.Now;
            }

            _logger.LogInformation("Processando Relatorio Id:{Id}, Nome:{Nome}", message.Id, message.Name);

        }
    }
}
