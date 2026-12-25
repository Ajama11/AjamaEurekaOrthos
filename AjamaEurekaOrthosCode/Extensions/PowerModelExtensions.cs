using System.Diagnostics.CodeAnalysis;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Extensions;

[SuppressMessage("Performance", "CA1822:Mark members as static")]
public static class PowerModelExtensions
{
    extension(PowerModel power)
    {
        public RunRngSet Rng => power.CombatState.RunState.Rng;

        public IReadOnlyList<Creature> AllEnemies => power.CombatState.HittableEnemies;

        public Creature? RandomEnemy => power.Rng.CombatTargets.NextItem(power.AllEnemies);
    }
}