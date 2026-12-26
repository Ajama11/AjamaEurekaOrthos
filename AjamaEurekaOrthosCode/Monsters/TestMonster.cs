using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Extensions;
using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Intents;
using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Utils;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Monsters;

public class TestMonster : CustomMonsterModel
{
    public override int MinInitialHp => Helpers.Deadly(300, 250);
    public override int MaxInitialHp => MinInitialHp;

    private int BigAttackDamage => Helpers.Deadly(9, 7);
    private int MultiHitDamage => Helpers.Deadly(1, 1);
    private int MultiHitTimes => Helpers.Deadly(5, 4);

    public override string CustomVisualPath => "res://scenes/creature_visuals/crossbow_ruby_raider.tscn";

    private Creature? Target
    {
        get;
        set
        {
            field = value;
            BigAttackMove?.Intents.OfType<TargetedSingleAttackIntent>().First().Target = value;
        }
    }

    private MoveState? BigAttackMove { get; set; }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        List<MonsterState> states = [];

        MoveState bigAttack = new ("BIG_ATTACK", BigAttack, new TargetedSingleAttackIntent(BigAttackDamage, GetTarget));
        MoveState multiHit = new ("MULTI_HIT", MultiHit, new MultiAttackIntent(MultiHitDamage, MultiHitTimes));
        MoveState buff = new ("BUFF", Buff, new BuffIntent());

        bigAttack.FollowUpState = bigAttack;
        // bigAttack.FollowUpState = multiHit;
        // multiHit.FollowUpState = buff;
        // buff.FollowUpState = bigAttack;
        
        states.Add(bigAttack);
        // states.Add(multiHit);
        // states.Add(buff);

        BigAttackMove = bigAttack;

        return new MonsterMoveStateMachine(states, bigAttack);
    }

    private Creature GetTarget()
    {
        if (_creature == null) return null!;

        Target = Rng.NextItem(CombatState.PlayerCreatures.Where(creature => creature.IsAlive))!;
        
        return Target;
    }

    private async Task BigAttack(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(BigAttackDamage)
            .FromMonsterTargeted(this, Target!)
            .WithAttackerAnim("Attack", 0.25f)
            .WithAttackerFx(VfxCmd.screamVfx)
            .WithHitFx(VfxCmd.bluntPath)
            .Execute(null);

        GetTarget();
    }

    private async Task MultiHit(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(MultiHitDamage)
            .FromMonster(this)
            .WithHitCount(MultiHitTimes)
            .WithAttackerAnim("Attack", 0.25f)
            .OnlyPlayAnimOnce()
            .WithAttackerFx(VfxCmd.screamVfx)
            .WithHitFx(VfxCmd.slashPath)
            .Execute(null);
    }

    private async Task Buff(IReadOnlyList<Creature> targets)
    {
        SfxCmd.Play(CastSfx);
        await CreatureCmd.TriggerAnim(Creature, "Cast", 0.5f);

        // await PowerCmd.Apply<FocusPower>(new ThrowingPlayerChoiceContext(),
            // Creature, 1,
            // Creature, null);

        foreach (var target in targets.Where(c => c.IsPlayer))
        {
            var player = target.Player!;

            List<CardModel> powers = player.AllCards
                .Where(card => card is { Type: CardType.Power, Pile.Type: not PileType.Exhaust })
                .ToList();

            foreach (var power in powers)
            {
                await CardCmd.AutoPlay(new BlockingPlayerChoiceContext(), power, null);
            }
        }
    }
}