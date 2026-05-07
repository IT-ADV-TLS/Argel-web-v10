using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class stat_agent
{
    public string? Agent { get; set; }

    public DateOnly? jour { get; set; }

    public decimal? Durée_effective_en_Connecté { get; set; }

    public decimal? Durée_effective_en_Ouvert_dans_la_campagne { get; set; }

    public decimal? Durée_effective_en_Prêt { get; set; }

    public decimal? Effective_time_in_Not_ready_state { get; set; }

    public decimal? Durée_effective_en_Pas_prêt_travaille { get; set; }

    public decimal? Durée_effective_en_Pas_prêts_ne_travaille_pas { get; set; }

    public decimal? Durée_totale_en_Session_script { get; set; }

    public decimal? Nb_de_transitions_dinteractions_en_Conversation { get; set; }

    public decimal? Durée_totale_en_Conversation { get; set; }

    public decimal? Durée_moyenne_en_Conversation { get; set; }

    public decimal? Durée_totale_en_Wrap_up { get; set; }

    public decimal? Durée_moyenne_en_Wrap_up { get; set; }

    public decimal? Durée_totale_en_Mise_en_attente_garde { get; set; }

    public decimal? Durée_moyenne_en_Mise_en_attente_garde { get; set; }

    public decimal? Durée_totale_en_Inactif_effectif { get; set; }

    public decimal? Durée_moyenne_en_Inactif_effectif { get; set; }

    public decimal? Nb_interactions_entrantes_Présentés { get; set; }

    public decimal? Nb_interactions_entrantes_Traitées { get; set; }

    public decimal? Nb_interactions_entrantes_Abandonnées { get; set; }

    public decimal? Nb_interactions_sortantes_Générées { get; set; }

    public decimal? Nb_interactions_sortantes_Traitées { get; set; }

    public decimal? Nb_interactions_avec_une_Durée_de_conversation_de_moins_de_30s { get; set; }

    public decimal? Nb_interactions_avec_une_Durée_de_conversation_entre_30s_et_1mn { get; set; }

    public decimal? Nb_transitions_de_contacts_en_Succès_Achevé { get; set; }
}
