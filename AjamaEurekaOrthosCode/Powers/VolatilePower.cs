using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Monsters;
using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Powers;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Powers;

public class VolatilePower() : AjamaEurekaOrthosPower
{
    public override PowerType Type =>
        PowerType.Debuff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult _, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || !props.IsPoweredAttack()) return;
        
        Flash();

        await CreatureCmd.Stun(Owner, ((Orthodrone?) Owner.Monster)?.RandomBranch.StateId);
    }

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (creature != Owner || wasRemovalPrevented) return;
        
        List<Creature> targets = CombatState.PlayerCreatures
            .Where(c => c.IsAlive)
            .ToList();
        
        if (Owner.GetCreatureNode() != null)
        {
            NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NFireSmokePuffVfx.Create(Owner));
        }

        await CreatureCmd.Damage(choiceContext, targets,
            Amount, ValueProp.Unpowered | ValueProp.SkipHurtAnim, 
            null, null, null);
    }
}