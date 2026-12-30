using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Powers;

public class HypnoticAromaPower() : AjamaEurekaOrthosPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<DisintegrationPower>(Amount)
    ];

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Type != CardType.Power) return;

        await PowerCmd.Apply<DisintegrationPower>(choiceContext,
            cardPlay.Player.Creature, Amount,
            Owner, null);
    }
}