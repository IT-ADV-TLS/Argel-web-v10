using WebArgel_v9.Models;

namespace WebArgel_v9.ViewModels
{
    public class CommandeCreateVm
    {
        public Argel Argel { get; set; } = new();
        public Argel_Commande Commande { get; set; } = new();
    }
}
