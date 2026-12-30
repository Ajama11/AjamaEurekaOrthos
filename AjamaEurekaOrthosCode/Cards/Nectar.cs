using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Cards;
using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Extensions;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Cards;

public class Nectar() : AjamaEurekaOrthosCard(0,
    CardType.Power, CardRarity.Token,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StrengthPower>(1)
    ];

    public bool ExtraPauseBeforePlaying { get; set; }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<StrengthPower>(choiceContext, this);
        
        IGrouping<int, CardModel>? grouping = Owner.DiscardPile
            .GroupBy(GetEnergyCost)
            .OrderBy(g => g.Key)
            .LastOrDefault();
        
        if (grouping == null) return;
        var card = this.Rng.CombatCardSelection.NextItem(grouping);
        if (card == null) return;

        await CardCmd.Transform(card, CreateClone());
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Strength.UpgradeValueBy(1);
    }

    private int GetEnergyCost(CardModel card)
    {
        return card.EnergyCost.CostsX
            ? Owner.PlayerCombatState!.Energy
            : card.Keywords.Contains(CardKeyword.Unplayable)
                ? -1
                : card.EnergyCost.GetResolved();
    }
}