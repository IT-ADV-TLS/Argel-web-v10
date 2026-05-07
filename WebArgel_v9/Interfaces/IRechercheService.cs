namespace WebArgel_v9.Interfaces
{
    public interface IRechercheService
    {
        List<Dictionary<string, object>> GetByDate(DateTime date);
        List<Dictionary<string, object>> GetByTelephone(string telephone);
        List<Dictionary<string, object>> GetBySecteur(string secteur);
        List<Dictionary<string, object>> GetByTournee(string tournee);
        List<Dictionary<string, object>> GetByEasyCode(string easycode);
        List<Dictionary<string, object>> GetByTA(string TA);
        string GetCacheKey(string type, string param, string username);
    }
}
