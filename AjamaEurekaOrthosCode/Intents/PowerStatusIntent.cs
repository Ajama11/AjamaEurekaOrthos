using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Intents;

public class PowerStatusIntent(int count) : StatusIntent(count)
{
    protected override LocString GetIntentDescription(IEnumerable<Creature> targets, Creature owner)
    {
        var loc = new LocString("intents", $"{MainFile.ModId.ToUpperInvariant()}-POWER_STATUS.description");
        
        loc.Add("CardCount", CardCount);
        
        return loc;
    }
}