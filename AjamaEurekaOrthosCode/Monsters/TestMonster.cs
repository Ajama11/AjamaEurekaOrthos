using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Monsters;

public class TestMonster : CustomMonsterModel
{
    public override int MinInitialHp => 300;
    public override int MaxInitialHp => MinInitialHp;

    public override string CustomVisualPath => "res://scenes/creature_visuals/crossbow_ruby_raider.tscn";

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        List<MonsterState> states = [];

        MoveState bigAttack = new ("BIG_ATTACK", BigAttack, new SingleAttackIntent(9));
        MoveState multiHit = new ("MULTI_HIT", MultiHit, new MultiAttackIntent(1, 5));
        MoveState buff = new ("BUFF", Buff, new BuffIntent());

        bigAttack.FollowUpState = multiHit;
        multiHit.FollowUpState = buff;
        buff.FollowUpState = bigAttack;
        
        states.Add(bigAttack);
        states.Add(multiHit);
        states.Add(buff);

        return new MonsterMoveStateMachine(states, bigAttack);
    }

    private async Task BigAttack(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(9)
            .FromMonster(this)
            .WithAttackerAnim("Attack", 0.25f)
            .WithAttackerFx(VfxCmd.screamVfx)
            .WithHitFx(VfxCmd.bluntPath)
            .Execute(null);
    }

    private async Task MultiHit(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(1)
            .FromMonster(this)
            .WithHitCount(5)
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

        await PowerCmd.Apply<FocusPower>(new ThrowingPlayerChoiceContext(),
            Creature, 1,
            Creature, null);
    }
}