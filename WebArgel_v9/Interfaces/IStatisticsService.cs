namespace WebArgel_v9.Interfaces
{
    public interface IStatisticsService
    {
        void GetDashboard(out int commandesParMois, out int commandesParJours, out int horsContraintes, out double pannierMoyenne);
        public int sumParDate(DateTime? date, string compagne, string selectedOption);
        public int refusParDate(DateTime? date, string compagne, string selectedOption);
        public List<Dictionary<string, object>> globalEtat(DateTime? date, string compagne, string selectedOption);
        public List<Dictionary<string, object>> parAgent(DateTime? date, string compagne, string selectedOption);
        public List<Dictionary<string, object>> parMois(string selectedOption, string date, string compagne);
        public List<Dictionary<string, object>> parMoisTotalCommande(string selectedOption, string date, string compagne);
        double GetPanierMoyen(DateTime date, string cp, string etat);
    }
}
