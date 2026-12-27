using MegaCrit.Sts2.Core.Entities.Creatures;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Intents;

public interface ITargetedIntent
{
    public Creature? Target { get; set; }
}