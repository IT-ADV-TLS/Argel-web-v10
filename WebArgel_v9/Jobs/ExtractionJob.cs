using Quartz;
using WebArgel_v9.Interfaces;

namespace WebArgel_v9.Jobs
{
    public class ExtractionJob : IJob
    {
        private readonly IExtractionCounterService _counter;

        public ExtractionJob(IExtractionCounterService counter)
        {
            _counter = counter;
        }

        public Task Execute(IJobExecutionContext context)
        {
            var counter = _counter.Next();
            var fileName = $"DET{counter:D4}.txt";

            // TODO: génération fichier

            return Task.CompletedTask;
        }
    }
}

