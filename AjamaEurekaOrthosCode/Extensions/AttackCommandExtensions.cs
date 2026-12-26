using System.Diagnostics.CodeAnalysis;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Extensions;

[SuppressMessage("Performance", "CA1822:Mark members as static")]
public static class AttackCommandExtensions
{
    extension(AttackCommand attackCommand)
    {
        public AttackCommand FromMonsterTargeted(MonsterModel monster, Creature target)
        {
            if (attackCommand.Attacker != null)
                throw new InvalidOperationException("Attacker has already been set.");
            
            attackCommand.Attacker = monster.Creature;
            attackCommand._attackerAnimName = "Attack";
            attackCommand._sourceType = AttackCommand.SourceType.Monster;
            
            return attackCommand.Targeting(target);
        }
    }
}