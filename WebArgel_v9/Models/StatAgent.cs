using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class StatAgent
{
    public string? Agent { get; set; }

    public DateOnly? Jour { get; set; }

    public decimal? DuréeEffectiveEnConnecté { get; set; }

    public decimal? DuréeEffectiveEnOuvertDansLaCampagne { get; set; }

    public decimal? DuréeEffectiveEnPrêt { get; set; }

    public decimal? EffectiveTimeInNotReadyState { get; set; }

    public decimal? DuréeEffectiveEnPasPrêtTravaille { get; set; }

    public decimal? DuréeEffectiveEnPasPrêtsNeTravaillePas { get; set; }

    public decimal? DuréeTotaleEnSessionScript { get; set; }

    public decimal? NbDeTransitionsDinteractionsEnConversation { get; set; }

    public decimal? DuréeTotaleEnConversation { get; set; }

    public decimal? DuréeMoyenneEnConversation { get; set; }

    public decimal? DuréeTotaleEnWrapUp { get; set; }

    public decimal? DuréeMoyenneEnWrapUp { get; set; }

    public decimal? DuréeTotaleEnMiseEnAttenteGarde { get; set; }

    public decimal? DuréeMoyenneEnMiseEnAttenteGarde { get; set; }

    public decimal? DuréeTotaleEnInactifEffectif { get; set; }

    public decimal? DuréeMoyenneEnInactifEffectif { get; set; }

    public decimal? NbInteractionsEntrantesPrésentés { get; set; }

    public decimal? NbInteractionsEntrantesTraitées { get; set; }

    public decimal? NbInteractionsEntrantesAbandonnées { get; set; }

    public decimal? NbInteractionsSortantesGénérées { get; set; }

    public decimal? NbInteractionsSortantesTraitées { get; set; }

    public decimal? NbInteractionsAvecUneDuréeDeConversationDeMoinsDe30s { get; set; }

    public decimal? NbInteractionsAvecUneDuréeDeConversationEntre30sEt1mn { get; set; }

    public decimal? NbTransitionsDeContactsEnSuccèsAchevé { get; set; }
}
