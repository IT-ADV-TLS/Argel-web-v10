using System.Globalization;
using WebArgel_v9.Constants;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel_v9.Services
{
    public class StatisticsService :IStatisticsService
    {
        private readonly AppDbContext _context;
        private readonly DatabaseService _db;

        public StatisticsService(AppDbContext context, DatabaseService db)
        {
            _context = context;
            _db = db;
        }

        public int refusParDate(DateTime? date, string compagne, string selectedOption)
        {
            string queryToExecute = string.Empty;
            switch (selectedOption)
            {
                case "Butoir":
                    queryToExecute = SqlQueries.refusParDateStatsButoir;
                    break;
                case "Contact":
                    queryToExecute = SqlQueries.refusParDateStatsContact;
                    break;
                case "Livraison":
                    queryToExecute = SqlQueries.refusParDateStatsLivraison;
                    break;
            }
            var parameters = new Dictionary<string, object>()
                {
                    {"@date" , date.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) },
                    {"@compagne" , compagne },
                };
            var res = _db.ExecuteQuery(queryToExecute, parameters);
            return Convert.ToInt32(res[0]["TotalCount"]); ;
        }

        public int sumParDate(DateTime? date, string compagne, string selectedOption)
        {
            string queryToExecute = string.Empty;
            switch (selectedOption)
            {
                case "Butoir":
                    queryToExecute = SqlQueries.sumParDateStatsButoir;
                    break;
                case "Contact":
                    queryToExecute = SqlQueries.sumParDateStatsContact;
                    break;
                case "Livraison":
                    queryToExecute = SqlQueries.sumParDateStatsLivraison;
                    break;
            }
            var parameters = new Dictionary<string, object>()
                {
                    {"@date" , date.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) },
                    {"@compagne" , compagne },
                };
            if (!string.IsNullOrEmpty(queryToExecute))
            {
                var res = _db.ExecuteQuery(queryToExecute, parameters);
                return Convert.ToInt32(res[0]["TotalCount"]);
            }
            return -1;
        }

        public List<Dictionary<string, object>> globalEtat(DateTime? date, string compagne, string selectedOption)
        {
            string queryToExecute = string.Empty;
            switch (selectedOption)
            {
                case "Butoir":
                    queryToExecute = SqlQueries.globalEtatButoir;
                    break;
                case "Contact":
                    queryToExecute = SqlQueries.globalEtatContact;
                    break;
                case "Livraison":
                    queryToExecute = SqlQueries.globalEtatLivraison;
                    break;
            }
            var parameters = new Dictionary<string, object>()
                {
                    {"@date" , date.Value.Date },
                    {"@compagne" , compagne },
                };
            var res = _db.ExecuteQuery(queryToExecute, parameters);

            return res;
        }
        public List<Dictionary<string, object>> parAgent(DateTime? date, string compagne, string selectedOption)
        {
            string queryToExecute = string.Empty;
            switch (selectedOption)
            {
                case "Butoir":
                    queryToExecute = SqlQueries.parAgentButoir;
                    break;
                case "Contact":
                    queryToExecute = SqlQueries.parAgentContact;
                    break;
                case "Livraison":
                    queryToExecute = SqlQueries.parAgentLivraison;
                    break;
            }
            var parameters = new Dictionary<string, object>()
                {
                    {"@date" , date.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) },
                    {"@compagne" , compagne },
                };
            var res = _db.ExecuteQuery(queryToExecute, parameters);

            return res;
        }
        public List<Dictionary<string, object>> parMois(string selectedOption, string date, string compagne)
        {
            string queryToExecute = string.Empty;
            var parts = date.Split('-');
            int year = int.Parse(parts[0]);
            int month = int.Parse(parts[1]);
            switch (selectedOption)
            {
                case "Butoir":
                    queryToExecute = SqlQueries.parMoisButoir;
                    break;
                case "Contact":
                    queryToExecute = SqlQueries.parMoisContact;
                    break;
                case "Livraison":
                    queryToExecute = SqlQueries.parMoisLivraison;
                    break;
            }
            var parameters = new Dictionary<string, object>()
                {
                    {"@month", month },
                    {"@year" , year },
                    {"@compagne" , compagne },
                };
            var res = _db.ExecuteQuery(queryToExecute, parameters);

            return res;
        }
        public List<Dictionary<string, object>> parMoisTotalCommande(string selectedOption, string date, string compagne)
        {
            string queryToExecute = string.Empty;
            var parts = date.Split('-');
            int year = int.Parse(parts[0]);
            int month = int.Parse(parts[1]);
            switch (selectedOption)
            {
                case "Butoir":
                    queryToExecute = SqlQueries.totalCommandeButoir;
                    break;
                case "Contact":
                    queryToExecute = SqlQueries.totalCommandeContact;
                    break;
                case "Livraison":
                    queryToExecute = SqlQueries.totalCommandeLivraison;
                    break;
            }
            var parameters = new Dictionary<string, object>()
                {
                    {"@month", month },
                    {"@year" , year },
                    {"@compagne" , compagne },
                };
            var res = _db.ExecuteQuery(queryToExecute, parameters);

            return res;
        }

        public void GetDashboard(out int commandesParMois, out int commandesParJours, out int horsContraintesJours, out double pannierMoyenne)
        {
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;
            var today = DateTime.Now.Day;

            commandesParMois = _context.Argels.Count(cm => cm.Date_appel != null && cm.Date_appel.Year == currentYear && cm.Date_appel.Month == currentMonth && cm.Etat.ToLower().Equals("commande"));
            commandesParJours = _context.Argels.Count(cm => cm.Date_appel != null && cm.Date_appel.Year == currentYear && cm.Date_appel.Month == currentMonth && cm.Date_appel.Day == today && cm.Etat.ToLower().Equals("commande"));
            horsContraintesJours = _context.Argels.Count(cm => cm.Date_appel != null && cm.Date_appel.Year == currentYear && cm.Date_appel.Month == currentMonth && cm.Date_appel.Day == today && cm.Etat.ToLower().Equals("Hors_Contraintes"));
            var sumCommandesParMois = _context.Argels.Where(cm => cm.Date_appel != null && cm.Date_appel.Year == currentYear && cm.Date_appel.Month == currentMonth && cm.Etat.ToLower().Equals("commande")).Sum(c => c.MT_Cde ?? 0);
            var somme = commandesParMois != 0 ? (double)(sumCommandesParMois / commandesParMois) : 0;
            pannierMoyenne = Math.Round(somme, 3);
        }
        public double GetPanierMoyen(DateTime date, string cp, string etat)
        {
            var query = _context.Argels.Where(x =>
               x.Date_Cde.HasValue &&
               x.Date_Cde.Value.Date == date.Date &&
               x.CP == cp &&
               x.Etat == etat);

            var total = query.Sum(x => x.MT_Cde ?? 0);
            var count = query.Count();

            return count != 0 ? (double)(total / count) : 0;
        }
    }
}
