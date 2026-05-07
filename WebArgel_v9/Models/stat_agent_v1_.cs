using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class stat_agent_v1_
{
    public string? Agent { get; set; }

    public DateOnly? jour { get; set; }

    public TimeOnly? Durée_effective_en_Connecté { get; set; }

    public TimeOnly? Durée_effective_en_Ouvert_dans_la_campagne { get; set; }

    public TimeOnly? Durée_effective_en_Prêt { get; set; }

    public TimeOnly? Effective_time_in_Not_ready_state { get; set; }

    public TimeOnly? Durée_effective_en_Pas_prêt_travaille { get; set; }

    public TimeOnly? Durée_effective_en_Pas_prêts_ne_travaille_pas { get; set; }

    public TimeOnly? Durée_totale_en_Session_script { get; set; }

    public decimal? Nb_de_transitions_dinteractions_en_Conversation { get; set; }

    public TimeOnly? Durée_totale_en_Conversation { get; set; }

    public TimeOnly? Durée_moyenne_en_Conversation { get; set; }

    public TimeOnly? Durée_totale_en_Wrap_up { get; set; }

    public TimeOnly? Durée_moyenne_en_Wrap_up { get; set; }

    public TimeOnly? Durée_totale_en_Mise_en_attente_garde { get; set; }

    public TimeOnly? Durée_moyenne_en_Mise_en_attente_garde { get; set; }

    public TimeOnly? Durée_totale_en_Inactif_effectif { get; set; }

    public TimeOnly? Durée_moyenne_en_Inactif_effectif { get; set; }
}
