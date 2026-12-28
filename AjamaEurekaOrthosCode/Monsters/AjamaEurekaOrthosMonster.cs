using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Intents;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Monsters;

public abstract class AjamaEurekaOrthosMonster : CustomMonsterModel
{
    public Creature? Target
    {
        get;
        set
        {
            field = value;
            foreach (var move in TargetedMoves)
                move.Intents.OfType<ITargetedIntent>().First().Target = value;
        }
    }

    public Creature? AcquireTarget()
    {
        if (_creature == null) return null!;

        Target = _AcquireTargetInner();
        
        return Target;
    }

    protected virtual Creature? _AcquireTargetInner()
    {
        return null;
    }

    public List<MoveState> TargetedMoves { get; set; } = [];

    protected override void AfterCloned()
    {
        TargetedMoves = [];
        base.AfterCloned();
    }
}