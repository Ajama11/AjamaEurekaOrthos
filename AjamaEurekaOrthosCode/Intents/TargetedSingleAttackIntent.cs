using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.ValueProps;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Intents;

public class TargetedSingleAttackIntent : SingleAttackIntent, ITargetedIntent
{
    public Creature? Target { get; set; }
    
    protected override LocString IntentLabelFormat => new ("intents", $"{MainFile.ModId.ToUpperInvariant()}-FORMAT_DAMAGE_SINGLE");
    
    public TargetedSingleAttackIntent(int damage, Func<Creature?> getTarget) : base(damage)
    {
        Target = getTarget();
    }

    public TargetedSingleAttackIntent(Func<decimal> damageCalc, Func<Creature?> getTarget) : base(damageCalc)
    {
        Target = getTarget();
    }

    public override int GetTotalDamage(IEnumerable<Creature> targets, Creature owner)
    {
        return GetTargetedSingleDamage(Target, owner);
    }

    public int GetTargetedSingleDamage(Creature? target, Creature owner)
    {
        decimal num = DamageCalc!();
        
        if (target?.Player != null)
        {
            num = Hook.ModifyDamage(target.Player.RunState, target.CombatState,
                target, owner, DamageCalc(), 
                ValueProp.Move, null, null,
                ModifyDamageHookType.All, CardPreviewMode.None,
                out IEnumerable<AbstractModel> _);
        }
        
        return Math.Max(0, (int) num);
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
        var loc = new LocString("intents", $"{MainFile.ModId.ToUpperInvariant()}-ATTACK.description");
        
        loc.Add("IsMultiplayer", owner.CombatState is { RunState.Players.Count: > 1 });
        loc.Add("Damage", GetTotalDamage(targets, owner));
        loc.Add("Repeat", Repeats);
        
        loc.Add("Target", Target?.Name ?? "?");
        loc.Add("IsYou", LocalContext.IsMe(Target));
        
        return loc;
    }
}