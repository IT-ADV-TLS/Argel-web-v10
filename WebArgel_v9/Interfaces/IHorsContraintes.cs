using WebArgel_v9.Models;

namespace WebArgel_v9.Interfaces
{
    public interface IHorsContraintes
    {
        Task<List<Argel>> getAllHorsContraintes(string etat);
        Task<List<Argel>> getByDate(string type, DateTime date);
        List<Dictionary<string, object>> horsContraintesParDate(string selectedOption, string selectedSource, DateTime date);
        List<Dictionary<string, object>> horsContraintesList(string selectedSource);
        string GetCacheKey(string type, string param, string username);
    }
}
