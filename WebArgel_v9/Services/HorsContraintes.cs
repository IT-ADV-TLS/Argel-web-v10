using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WebArgel_v9.Constant;
using WebArgel_v9.Constants;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebArgel_v9.Services
{
    public class HorsContraintes : IHorsContraintes
    {
        private readonly AppDbContext _context;
        private readonly DatabaseService _databaseService;
        private readonly ICacheService _cache;
        public HorsContraintes(AppDbContext context, DatabaseService databaseService, ICacheService cache)
        {
            _context = context;
            _databaseService = databaseService;
            _cache = cache;
        }
        public async Task<List<Argel>> getAllHorsContraintes(string etat)
        {
            return await _context.Argels.Where(c => c.Etat == etat).ToListAsync();
        }

        public async Task<List<Argel>> getByDate(string type, DateTime date)
        {
            switch (type.ToLower())
            {
                case "datebutoir":
                    return await _context.Argels.Where(c => c.Date_appel == date).ToListAsync();
                case "datecontact":
                    return await _context.Argels.Where(c => c.Date_Cde == date).ToListAsync();
                case "datelivraison":
                    return await _context.Argels.Where(c => c.Date_appel == date).ToListAsync();
                default: return null;
            }
            throw new ArgumentException("Invalid type");
        }
        /// <summary>
        /// This way is better to use in the case type is passed as parameter !
        /// </summary>
        /// <param name="type"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        [Obsolete]
        public async Task<List<Argel>> getbydate(string type, DateTime? date)
        {
            var p = Expression.Parameter(typeof(Argel), "x");
            var pr = Expression.Property(p, type);
            var constant = Expression.Constant(date);
            var body = Expression.Equal(pr, constant);
            var lambda = Expression.Lambda<Func<Argel, bool>>(body, p);
            var res = await _context.Argels.Where(lambda).ToListAsync();
            Console.WriteLine(res);
            return res;
        }
     
        public List<Dictionary<string, object>> horsContraintesParDate(string selectedOption, string selectedSource, DateTime date)
        {
            string query = string.Empty;
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();
            var parameters = new Dictionary<string, object>();
            switch (selectedOption?.ToLower())
            {
                case "butoir":
                    query = SqlQueries.HorsContraintesButoir;
                    parameters = new Dictionary<string, object> { { "@date", date.Date }, { "@selectedSource", selectedSource } };
                    break;
                case "contact":
                    query = SqlQueries.HorsContraintesContact;
                    parameters = new Dictionary<string, object> { { "@date", date.Date }, { "@selectedSource", selectedSource } };
                    break;
                case "livraison":
                    query = SqlQueries.HorsContraintesLivraison;
                    parameters = new Dictionary<string, object> { { "@date", date.Date }, { "@selectedSource", selectedSource } };
                    break;
            }
            //query = horsContraintesButoir(selectedOption, selectedSource);
            if (!string.IsNullOrEmpty(query))
                result = _databaseService.ExecuteQuery(query, parameters);
            return result;
        }

        public List<Dictionary<string, object>> horsContraintesList(string selectedSource)
        {
            string query = string.Empty;
            //selectedOption = selectedOption != null ? selectedOption : string.Empty;
            selectedSource = selectedSource != null ? selectedSource : string.Empty;
            //query = "select easycode,nom, prenom, ville,telephone, etat, convert (char, date_appel,103) AS Date_Butoir ,DATAS..argel.tournee,DATAS..argel.secteur,agent as TA,  convert(char,Date_Cde,103)as date_appel ,   convert(char,Date_Cde,108)as heure_appel from DATAS..argel  where  CP = @selectedSource  and  etat='hors_contraintes'  order by nom";
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();
            Dictionary<string, object> parameters = null;
            //switch (selectedOption?.ToLower())
            //{
            //    case "butoir":
            //        query = "select easycode,nom, prenom, ville,telephone, etat, convert (char, date_appel,103) AS Date_Butoir ,argel.tournee, argel.secteur,agent as TA, convert(char,Date_Cde,103)as date_appel , convert(char,Date_Cde,108)as heure_appel from argel where cp = @source and convert (char, date_appel,103)=@date and etat='hors_contraintes' order by nom";
            //        parameters = new Dictionary<string, object> { { "@date", date.Date }, { "@source", selectedSource.Trim() } };
            //        break;
            //    case "livraison":
            //        query = "select easycode,nom, prenom, ville,telephone, etat, convert (char, date_appel,103) AS Date_Butoir ,argel.tournee,argel.secteur,agent as TA,  convert(char,Date_Cde,103)as date_appel ,   convert(char,Date_Cde,108)as heure_appel from argel where cp = @source and convert (char, datelivraison,103)=@date  and etat='hors_contraintes'  order by nom";
            //        parameters = new Dictionary<string, object> { { "@date", date.ToString("dd/MM/yyyy") }, { "@source", selectedSource.Trim() } };
            //        break;
            //    default:
            //        query = "select easycode,nom, prenom, ville,telephone, etat, convert (char, date_appel,103) AS Date_Butoir ,argel.tournee,argel.secteur,agent as TA,  convert(char,Date_Cde,103)as date_appel ,   convert(char,Date_Cde,108)as heure_appel from argel  where  CP = @source  and  etat='hors_contraintes'  order by nom";
            //        parameters = new Dictionary<string, object> { { "@source", selectedSource.Trim() } };
            //        break;
            //}
            query = "select easycode,nom, prenom, ville,telephone, etat, convert (char, date_appel,103) AS Date_Butoir ,argel.tournee, argel.secteur,agent as TA, convert(char,Date_Cde,103)as date_appel , convert(char,Date_Cde,108)as heure_appel from argel where cp = @source and etat='hors_contraintes' order by nom";
            parameters = new Dictionary<string, object> { { "@source", selectedSource.Trim() } };
            if (!string.IsNullOrEmpty(query))
                result = _databaseService.ExecuteQuery(query, parameters);
            return result;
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
