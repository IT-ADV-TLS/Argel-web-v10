using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class StatAgentV1
{
    public string? Agent { get; set; }

    public DateOnly? Jour { get; set; }

    public TimeOnly? DuréeEffectiveEnConnecté { get; set; }

    public TimeOnly? DuréeEffectiveEnOuvertDansLaCampagne { get; set; }

    public TimeOnly? DuréeEffectiveEnPrêt { get; set; }

    public TimeOnly? EffectiveTimeInNotReadyState { get; set; }

    public TimeOnly? DuréeEffectiveEnPasPrêtTravaille { get; set; }

    public TimeOnly? DuréeEffectiveEnPasPrêtsNeTravaillePas { get; set; }

    public TimeOnly? DuréeTotaleEnSessionScript { get; set; }

    public decimal? NbDeTransitionsDinteractionsEnConversation { get; set; }

    public TimeOnly? DuréeTotaleEnConversation { get; set; }

    public TimeOnly? DuréeMoyenneEnConversation { get; set; }

    public TimeOnly? DuréeTotaleEnWrapUp { get; set; }

    public TimeOnly? DuréeMoyenneEnWrapUp { get; set; }

    public TimeOnly? DuréeTotaleEnMiseEnAttenteGarde { get; set; }

    public TimeOnly? DuréeMoyenneEnMiseEnAttenteGarde { get; set; }

    public TimeOnly? DuréeTotaleEnInactifEffectif { get; set; }

    public TimeOnly? DuréeMoyenneEnInactifEffectif { get; set; }
}
