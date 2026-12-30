using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Acts;
using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Monsters;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Encounters;

public class RafflesiaElite() : CustomEncounterModel(RoomType.Monster)
{
    public override bool IsValidForAct(ActModel act) => act is EurekaOrthos;
    
    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<Rafflesia>()
    ];
    
    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters() =>
    [
        (ModelDb.Monster<Rafflesia>().ToMutable(), null)
    ];
}