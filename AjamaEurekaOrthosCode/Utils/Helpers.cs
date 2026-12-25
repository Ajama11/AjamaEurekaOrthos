using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Helpers;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Utils;

public static class Helpers
{
    public static int Deadly(int above, int below)
    {
        return AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, above, below);
    }
}