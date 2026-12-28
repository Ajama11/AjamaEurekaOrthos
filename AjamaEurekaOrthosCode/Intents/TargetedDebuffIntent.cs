using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Intents;

public class TargetedDebuffIntent(Func<Creature?> getTarget)
    : DebuffIntent(), ITargetedIntent
{
    public Creature? Target { get; set; } = getTarget();
    
    protected override LocString IntentLabelFormat => new ("intents", $"{MainFile.ModId.ToUpperInvariant()}-FORMAT_DEBUFF");
    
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
        var loc = new LocString("intents", $"{MainFile.ModId.ToUpperInvariant()}-DEBUFF.description");
        
        loc.Add("IsMultiplayer", owner.CombatState is { RunState.Players.Count: > 1 });
        
        loc.Add("Target", Target?.Name ?? "?");
        loc.Add("IsYou", LocalContext.IsMe(Target));
        
        return loc;
    }
}