using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Extensions;
using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Intents;
using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Powers;
using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Monsters;

public class Orthodrone : AjamaEurekaOrthosMonster
{
    public override int MinInitialHp => Helpers.Hp(33, 30);
    public override int MaxInitialHp => Helpers.Hp(37, 34);

    private int BigAttackDamage => Helpers.Dread(11, 9, 7);
    private int MultiHitDamage => 1;
    private int MultiHitTimes => Helpers.Deadly(5, 4);
    private int BurnAmount => Helpers.Dread(4, 3);

    public override string CustomVisualPath => "res://scenes/creature_visuals/gas_bomb.tscn";

    public RandomBranchState RandomBranch
    {
        get;
        private set
        {
            AssertMutable();
            field = value;
        }
    } = null!;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        List<MonsterState> states = [];

        MoveState bigAttack = new ("BIG_ATTACK", BigAttack, new TargetedSingleAttackIntent(BigAttackDamage, AcquireTarget));
        MoveState multiHit = new ("MULTI_HIT", MultiHit, new TargetedMultiAttackIntent(MultiHitDamage, MultiHitTimes, AcquireTarget));
        // MoveState buff = new ("BUFF", Buff, new BuffIntent());
        MoveState burn = new("BURN", Burn, new TargetedStatusIntent(3, AcquireTarget));
        MoveState debuff = new("DEBUFF", Debuff, new TargetedDebuffIntent(AcquireTarget));
        
        RandomBranch = new RandomBranchState("RANDOM");
        RandomBranch.AddBranch(bigAttack, MoveRepeatType.CannotRepeat);
        RandomBranch.AddBranch(multiHit, MoveRepeatType.CannotRepeat);
        RandomBranch.AddBranch(burn, MoveRepeatType.CannotRepeat);
        RandomBranch.AddBranch(debuff, MoveRepeatType.CannotRepeat);
        
        bigAttack.FollowUpState = RandomBranch;
        multiHit.FollowUpState = RandomBranch;
        burn.FollowUpState = RandomBranch;
        debuff.FollowUpState = RandomBranch;
        
        states.Add(bigAttack);
        states.Add(multiHit);
        states.Add(burn);
        states.Add(debuff);
        states.Add(RandomBranch);

        TargetedMoves.Add(bigAttack);
        TargetedMoves.Add(multiHit);
        TargetedMoves.Add(burn);
        TargetedMoves.Add(debuff);

        return new MonsterMoveStateMachine(states, RandomBranch);
    }

    protected override Creature? _AcquireTargetInner()
    {
        return Target is { IsAlive: true }
            ? Target
            : Rng.NextItem(CombatState.PlayerCreatures.Where(creature => creature.IsAlive));
    }
    
    public override async Task AfterAddedToRoom()
    {
        await PowerCmd.Apply<MinionPower>(new ThrowingPlayerChoiceContext(), 
            Creature, 1, 
            Creature, null);
        
        await PowerCmd.Apply<VolatilePower>(new ThrowingPlayerChoiceContext(), 
            Creature, 10, 
            Creature, null);
    }

    private async Task BigAttack(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(BigAttackDamage)
            .FromMonsterTargeted(this, Target!)
            .WithAttackerAnim("Attack", 0.25f)
            .WithAttackerFx(VfxCmd.screamVfx)
            .WithHitFx(VfxCmd.bluntPath)
            .Execute(null);

        AcquireTarget();
    }

    private async Task MultiHit(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(MultiHitDamage)
            .FromMonsterTargeted(this, Target!)
            .WithHitCount(MultiHitTimes)
            .WithAttackerAnim("Attack", 0.25f)
            .OnlyPlayAnimOnce()
            .WithAttackerFx(VfxCmd.screamVfx)
            .WithHitFx(VfxCmd.slashPath)
            .Execute(null);
        
        AcquireTarget();
    }

    private async Task Buff(IReadOnlyList<Creature> targets)
    {
        SfxCmd.Play(CastSfx);
        await CreatureCmd.TriggerAnim(Creature, "Cast", 0.5f);

        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(),
            Creature, 1,
            Creature, null);
    }
    
    private async Task Burn(IReadOnlyList<Creature> targets)
    {
        SfxCmd.Play(CastSfx);
        await CreatureCmd.TriggerAnim(Creature, "Cast", 0.5f);

        await CardPileCmd.AddToCombatAndPreview<Burn>(Target!, PileType.Discard, BurnAmount, null);

        AcquireTarget();
    }
    
    private async Task Debuff(IReadOnlyList<Creature> targets)
    {
        SfxCmd.Play(CastSfx);
        await CreatureCmd.TriggerAnim(Creature, "Cast", 0.5f);

        await PowerCmd.Apply<FrailPower>(new ThrowingPlayerChoiceContext(),
            Target!, 1,
            Creature, null);

        AcquireTarget();
    }
}