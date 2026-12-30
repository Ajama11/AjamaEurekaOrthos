using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Cards;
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
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Monsters;

public class Rafflesia : AjamaEurekaOrthosMonster
{
    public override int MinInitialHp => Helpers.Hp(340, 320);
    public override int MaxInitialHp => MinInitialHp;
    
    public override string CustomVisualPath => "res://scenes/creature_visuals/snapping_jaxfruit.tscn";
    
    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        List<MonsterState> states = [];
        
        MoveState playAllPowers = new ("PLAY_ALL_POWERS", PlayAllPowers, new PowerStatusIntent(1), new DebuffIntent());

        playAllPowers.FollowUpState = playAllPowers;
        
        states.Add(playAllPowers);

        return new MonsterMoveStateMachine(states, playAllPowers);
    }
    
    public override async Task AfterAddedToRoom()
    {
        await PowerCmd.Apply<HypnoticAromaPower>(new ThrowingPlayerChoiceContext(), 
            Creature, 3, 
            Creature, null);
    }
    
    private async Task PlayAllPowers(IReadOnlyList<Creature> targets)
    {
        SfxCmd.Play(CastSfx);
        await CreatureCmd.TriggerAnim(Creature, "Cast", 0.5f);

        await CardPileCmd.AddToCombatAndPreview<Nectar>(targets, PileType.Hand, 1, null);

        await Cmd.Wait(0.2f);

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