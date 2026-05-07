using WebArgel_v9.Constant;
using WebArgel_v9.Interfaces;

namespace WebArgel_v9.Services
{
    public sealed class ExtractionCounterService : IExtractionCounterService
    {
        private static readonly object _lock = new();

        private const int INITIAL_COUNTER = 3017;
        private static readonly DateTime INITIAL_DATE = new(2026, 03, 23);

        public ExtractionCounterService()
        {
            Directory.CreateDirectory(ConstantsVariables.Root);
        }

        public int Next()
        {
            lock (_lock)
            {
                var path = ConstantsVariables.CounterFile;

                if (!File.Exists(path))
                {
                    Write(INITIAL_DATE, INITIAL_COUNTER);
                    return INITIAL_COUNTER;
                }

                var (date, counter) = Read();

                counter = date.Date == DateTime.Today
                    ? counter + 1
                    : 1;

                Write(DateTime.Today, counter);

                return counter;
            }
        }

        private static (DateTime date, int counter) Read()
        {
            var parts = File.ReadAllText(ConstantsVariables.CounterFile).Split('|');
            return (DateTime.Parse(parts[0]), int.Parse(parts[1]));
        }

        private static void Write(DateTime date, int counter)
        {
            File.WriteAllText(ConstantsVariables.CounterFile, $"{date:yyyy-MM-dd}|{counter}");
        }
    }
}
