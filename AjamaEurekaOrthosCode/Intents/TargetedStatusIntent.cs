using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Intents;

public class TargetedStatusIntent : StatusIntent, ITargetedIntent
{
    public Creature? Target { get; set; }
    
    protected override LocString IntentLabelFormat => new ("intents", $"{MainFile.ModId.ToUpperInvariant()}-FORMAT_STATUS");

    public TargetedStatusIntent(int count, Func<Creature?> getTarget) : base(count)
    {
        Target = getTarget();
    }
    
    // TODO: Check if countCalc even works
    public TargetedStatusIntent(Func<int> countCalc, Func<Creature?> getTarget) : base(countCalc())
    {
        Target = getTarget();
    }
    
    public override LocString GetIntentLabel(IEnumerable<Creature> targets, Creature owner)
    {
        var loc = base.GetIntentLabel(targets, owner);
        
        loc.Add("IsMultiplayer", owner.CombatState is { RunState.Players.Count: > 1 });
        loc.Add("Target", Target?.Name ?? "?");
        loc.Add("IsYou", LocalContext.IsMe(Target));
        
        return loc;
    }

    protected override LocString GetIntentDescription(IEnumerable<Creature> targets, Creature owner)
    {
        var loc = new LocString("intents", $"{MainFile.ModId.ToUpperInvariant()}-STATUS.description");
        
        loc.Add("IsMultiplayer", owner.CombatState is { RunState.Players.Count: > 1 });
        loc.Add("CardCount", CardCount);
        
        loc.Add("Target", Target?.Name ?? "?");
        loc.Add("IsYou", LocalContext.IsMe(Target));
        
        return loc;
    }
}