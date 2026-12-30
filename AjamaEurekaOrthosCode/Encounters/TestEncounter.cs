using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Acts;
using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Monsters;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Rooms;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Encounters;

public class TestEncounter() : CustomEncounterModel(RoomType.Monster)
{
    public override bool IsValidForAct(ActModel act) => act is EurekaOrthos;
    
    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        // ModelDb.Monster<Chomper>(),
        // ModelDb.Monster<TwigSlimeM>()
        ModelDb.Monster<TestMonster>(),
        ModelDb.Monster<Orthodrone>()
    ];
    
    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters() =>
    [
        // (ModelDb.Monster<Chomper>().ToMutable(), null),
        // (ModelDb.Monster<TwigSlimeM>().ToMutable(), null)
        (ModelDb.Monster<Orthodrone>().ToMutable(), null),
        (ModelDb.Monster<TestMonster>().ToMutable(), null),
        (ModelDb.Monster<TestMonster>().ToMutable(), null)
    ];
}