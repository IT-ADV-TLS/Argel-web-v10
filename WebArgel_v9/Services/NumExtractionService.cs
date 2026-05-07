/*using System.Text.Json;
using System.Text;
using WebArgel_v9.DTO;
using WebArgel_v9.Interfaces;
using System.Security.Cryptography;
using System.IO;
using System.IO.Pipes;
using System.Collections;

namespace WebArgel_v9.Services
{
    public class NumExtractionService : INumExtractionService
    {
        private readonly string _jsonPath;
        private readonly string _filePath;
        private readonly IDictionary environmentVariables = Environment.GetEnvironmentVariables();
        private readonly byte[] _key = Convert.FromBase64String(Environment.GetEnvironmentVariable("CRYPTO_KEY"));
        private readonly byte[] _iv = Convert.FromBase64String(Environment.GetEnvironmentVariable("CRYPTO_IV"));
        private static readonly SemaphoreSlim _lock = new(1, 1);

        public NumExtractionService(IWebHostEnvironment env)
        {
            _jsonPath = Path.Combine(env.ContentRootPath, "App_Data", "daily.json");

            // FICHIER EXISTANT (NE PAS CHANGER)
            _filePath = @"C:\Users\RamziK\Desktop\ramzi argel\num_extraction.txt";
        }

        public async Task GenerateNumExtractionAsync()
        {
            await _lock.WaitAsync();

            try
            {
                var today = DateOnly.FromDateTime(DateTime.Now.AddDays(-9));
                var data = await LoadAsync();

                var existing = data.FirstOrDefault(x => x.date_Extraction == today);

                DailyRecordDto record;

                if (existing != null)
                {
                    record = existing;
                }
                else
                {
                    int next = data.Any() ? data.Max(x => x.num_Extraction) + 1 : 3023;

                    record = new DailyRecordDto
                    {
                        num_Extraction = next,
                        date_Extraction = today
                    };

                    data.Add(record);
                    await SaveAsync(data);
                }

                await AppendIfNotExists(record);
            }
            finally
            {
                _lock.Release();
            }
        }

        private async Task AppendIfNotExists(DailyRecordDto record)
        {
            if (!File.Exists(_filePath))
                return; // IMPORTANT → on ne crée PAS le fichier

            var dateStr = record.date_Extraction.ToString("yyyyMMdd");

            var lines = await File.ReadAllLinesAsync(_filePath);

            if (lines.Any(l => l.Contains(dateStr)))
                return; // déjà écrit aujourd’hui

            var line = $"{record.num_Extraction};{dateStr}";

            await File.AppendAllTextAsync(_filePath, line + Environment.NewLine, Encoding.UTF8);
        }

        private async Task<List<DailyRecordDto>> LoadAsync()
        {
            if (!File.Exists(_jsonPath))
                return new List<DailyRecordDto>();

            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = _iv;
            using var fileStream = new FileStream(_jsonPath, FileMode.Open, FileAccess.Read);
            using var decryptedFile = new CryptoStream(fileStream, aes.CreateDecryptor(), CryptoStreamMode.Read);

            return await JsonSerializer.DeserializeAsync<List<DailyRecordDto>>(decryptedFile)
                   ?? new List<DailyRecordDto>();
        }

        private async Task SaveAsync(List<DailyRecordDto> data)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = _iv;
            using var fileStream = new FileStream(_jsonPath, FileMode.Create, FileAccess.Write);
            // Encryption
            using var cryptoStream = new CryptoStream(fileStream, aes.CreateEncryptor(), CryptoStreamMode.Write);
            await JsonSerializer.SerializeAsync(cryptoStream, data);
        }
        public async Task<DailyRecordDto> GetNumExtraction()
        {
            var data = await LoadAsync();
            DailyRecordDto next = data.Any() ? data.MaxBy(x => x.num_Extraction) : new DailyRecordDto(); ;
            return next;
        }
    }
}
*/
using System.Text.Json;
using System.Text;
using WebArgel_v9.DTO;
using WebArgel_v9.Interfaces;
using System.Security.Cryptography;

namespace WebArgel_v9.Services
{
    public class NumExtractionService : INumExtractionService
    {
        private readonly string _filePath;
        private readonly byte[] _key = Convert.FromBase64String(Environment.GetEnvironmentVariable("CRYPTO_KEY"));
        private readonly byte[] _iv = Convert.FromBase64String(Environment.GetEnvironmentVariable("CRYPTO_IV"));

        private static readonly SemaphoreSlim _lock = new(1, 1);

        public NumExtractionService()
        {
            _filePath = @"\\10.10.20.5\FTP_Argel\Argel-Table\num_extraction\num_extraction.txt";
        }
        public async Task GenerateNumExtractionAsync()
        {
            await _lock.WaitAsync();

            try
            {
                var today = DateOnly.FromDateTime(DateTime.Now);
                var data = await LoadAsync();

                var existing = data.FirstOrDefault(x => x.date_Extraction == today);

                if (existing == null)
                {
                    int next = data.Any() ? data.Max(x => x.num_Extraction) + 1 : 3035;

                    var record = new DailyRecordDto
                    {
                        num_Extraction = next,
                        date_Extraction = today
                    };

                    data.Add(record);
                    await SaveAsync(data);
                }
            }
            finally
            {
                _lock.Release();
            }
        }

        private async Task<List<DailyRecordDto>> LoadAsync()
        {
            if (!File.Exists(_filePath))
                return new List<DailyRecordDto>();

            var fileInfo = new FileInfo(_filePath);

            // ✔ NORMAL case → first run
            if (fileInfo.Length == 0)
                return new List<DailyRecordDto>();

            try
            {
                using var aes = Aes.Create();
                aes.Key = _key;
                aes.IV = _iv;

                using var fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read);
                using var crypto = new CryptoStream(fs, aes.CreateDecryptor(), CryptoStreamMode.Read);

                return await JsonSerializer.DeserializeAsync<List<DailyRecordDto>>(crypto)
                       ?? new List<DailyRecordDto>();
            }
            catch
            {
                // 💣 corrupted / wrong format / first bad state
                return new List<DailyRecordDto>();
            }
        }

        private async Task SaveAsync(List<DailyRecordDto> data)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = _iv;

            using var fs = new FileStream(_filePath, FileMode.Create, FileAccess.Write);
            using var crypto = new CryptoStream(fs, aes.CreateEncryptor(), CryptoStreamMode.Write);

            await JsonSerializer.SerializeAsync(crypto, data);
        }

        public async Task<DailyRecordDto> GetNumExtraction()
        {
            var data = await LoadAsync();
            return data.Any() ? data.MaxBy(x => x.num_Extraction) : new DailyRecordDto();
        }
    }
}