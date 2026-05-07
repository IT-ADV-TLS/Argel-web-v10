using DocumentFormat.OpenXml.Spreadsheet;
using WebArgel_v9.Constant;
using WebArgel_v9.Constants;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebArgel_v9.Services
{
    public class RechercheService : IRechercheService
    {
        private readonly DatabaseService _db;
        private readonly ICacheService _cache;
        public RechercheService(DatabaseService db, ICacheService cache)
        {
            _db = db;
            _cache = cache;
        }

        public List<Dictionary<string, object>> GetByDate(DateTime date)
        {
            var parameters = new Dictionary<string, object>
            {
                { "@selectedDate", date.ToString("dd-MM-yyyy") }
            };
            return _db.ExecuteQuery(SqlQueries.ParDateButoir, parameters);
        }

        public List<Dictionary<string, object>> GetByTelephone(string tel)
        {
            var parameters = new Dictionary<string, object>
            {
                { "@telephone", tel.Trim() }
            };
            return _db.ExecuteQuery(SqlQueries.ParTelephone, parameters);
        }

        public List<Dictionary<string, object>> GetBySecteur(string secteur)
        {
            var parameters = new Dictionary<string, object>
            {
                { "@secteur", secteur.Trim() }
            };
            return _db.ExecuteQuery(SqlQueries.ParSecteur, parameters);
        }

        public List<Dictionary<string, object>> GetByTournee(string tournee)
        {
            var parameters = new Dictionary<string, object>
            {
                { "@tournee", tournee.Trim() }
            };
            return _db.ExecuteQuery(SqlQueries.ParTournee, parameters);
        }

        public List<Dictionary<string, object>> GetByEasyCode(string easycode)
        {
            var parameters = new Dictionary<string, object>
            {
                { "@easycode", easycode.Trim() }
            };
            return _db.ExecuteQuery(SqlQueries.ParEasyCode, parameters);
        }

        public List<Dictionary<string, object>> GetByTA(string TA)
        {
            var parameters = new Dictionary<string, object>
            {
                { "@Agent", TA.Trim() }
            };
            return _db.ExecuteQuery(SqlQueries.ParTA, parameters);
        }
        public string GetCacheKey(string type, string param, string username)
        {
            string cachePrefix = type + ConstantsVariables.DELIMITER + username;
            string cacheKey = cachePrefix + ConstantsVariables.DELIMITER + param;
            var allKeys = _cache.GetAllKeys();
            var oldKey = allKeys.FirstOrDefault(k => k.StartsWith(cachePrefix));
            if (oldKey != null && oldKey != cacheKey)
                _cache.Remove(oldKey);
            return cacheKey;
        }
    }
}
