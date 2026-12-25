using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Encounters;
using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Acts;

public class EurekaOrthos() : CustomActModel(1)
{
    protected override int NumberOfWeakEncounters => 2;

    public override IEnumerable<EncounterModel> GenerateAllEncounters() =>
    [
        ModelDb.Encounter<TestEncounter>(),
        ..ModelDb.Act<Overgrowth>().AllEncounters
    ];

    public override IEnumerable<EventModel> AllEvents =>
    [
        ..ModelDb.Act<Glory>().AllEvents
    ];

    public override Color MapTraveledColor => new ("4b7b7b");
    public override Color MapUntraveledColor => new ("72b3b3");
    public override Color MapBgColor => new ("6bdbdc");

    protected override string CustomMapTopBgPath => "res://AjamaEurekaOrthos/images/ui/map/map_top_eureka_orthos.png";
    protected override string CustomMapMidBgPath => "res://AjamaEurekaOrthos/images/ui/map/map_middle_eureka_orthos.png";
    protected override string CustomMapBotBgPath => "res://AjamaEurekaOrthos/images/ui/map/map_bottom_eureka_orthos.png";
    
    protected override string CustomRestSiteBackgroundPath => "res://AjamaEurekaOrthos/scenes/rest_site.tscn";
}