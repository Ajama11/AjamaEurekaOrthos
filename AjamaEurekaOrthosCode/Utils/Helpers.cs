using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Helpers;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Utils;

public static class Helpers
{
    public static int Hp(int a8, int below)
    {
        return AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, a8, below);
    }
    
    public static int Deadly(int a9, int below)
    {
        return AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, a9, below);
    }
    
    /// <param name="yes">Dread value</param>
    /// <param name="no">Ascension 9 value if a0 is not null, and general not-Dread value otherwise</param>
    /// <param name="a0">Ascension 8 and below value</param>
    public static int Dread(int yes, int no, int? a0 = null)
    {
        if (AscensionHelper.IsDread()) return yes;
        return a0 != null ? Deadly(no, a0.Value) : no;
    }
}