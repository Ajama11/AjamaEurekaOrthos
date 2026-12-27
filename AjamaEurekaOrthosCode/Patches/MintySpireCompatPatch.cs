using System.Reflection;
using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Intents;
using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Monsters;
using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Patches;

// Yoinked from Ruina2: Patch for Minty Spire's Damage summation to handle targeted intents properly
public static class MintySpireCompatPatch
{
    private const string TargetAssemblyName = "MintySpire2";
    private const string TargetTypeName = "MintySpire2.MintySpire2Code.combat.SummedIncomingDamageRender";
    private const string TargetMethodName = "CalculateIncomingDamage";
    
    private const string MintyMonstersLocTable = "gameplay_ui";
    private const string MintyMonstersLocKey = "MINTYSPIRE2.incomingDamage.monsters";

    private static readonly object Lock = new();
    private static Harmony? _harmony;
    private static bool _patched;

    public static void Init(Harmony harmony)
    {
        lock (Lock)
        {
            if (_harmony != null) return;
            _harmony = harmony;
            
            AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoad;

            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (TryPatch(asm)) break;
            }
        }
    }

    private static void OnAssemblyLoad(object? sender, AssemblyLoadEventArgs args)
    {
        lock (Lock)
        {
            TryPatch(args.LoadedAssembly);
        }
    }
    
    private static bool TryPatch(Assembly asm)
    {
        if (_patched) return true;
        if (_harmony == null) return false;
        if (asm.GetName().Name != TargetAssemblyName) return false;

        try
        {
            var type = asm.GetType(TargetTypeName, throwOnError: false);
            var target = type == null
                ? null
                : AccessTools.Method(type, TargetMethodName, [typeof(Creature), typeof(Dictionary<string, int>)]);

            if (target == null)
            {
                MainFile.Logger.Info($"Minty found but {TargetTypeName}.{TargetMethodName} not found; skipping compat patch.");
            }
            else
            {
                _harmony.Patch(target, postfix: new HarmonyMethod(typeof(MintySpireCompatPatch), nameof(Postfix)));
            }
        }
        catch (Exception e)
        {
            MainFile.Logger.Info($"Failed to patch Minty's incoming damage: {e}");
        }
        
        _patched = true;
        AppDomain.CurrentDomain.AssemblyLoad -= OnAssemblyLoad;
        return true;
    }
    
    private static void Postfix(Creature __0, Dictionary<string, int> __1, ref int __result)
    {
        __result = ModifyIncomingDamage(__0, __1, __result);
    }

    private static int ModifyIncomingDamage(Creature creature, Dictionary<string, int> breakdown, int original)
    {
        var damageToRemove = 0;
        var damageAdded = 0;
        if (creature.CombatState != null)
        {
            foreach (var enemy in creature.CombatState.Enemies.Where(enemy => enemy.IsAlive))
            {
                if (enemy.Monster is not AjamaEurekaOrthosMonster monster) continue;
                
                foreach (var intent in monster.NextMove.Intents.OfType<TargetedSingleAttackIntent>())
                {
                    if (intent.Target == LocalContext.GetMe(creature.CombatState)?.Creature) continue;

                    damageToRemove += intent.GetTotalDamage([creature], enemy);
                }
                
                foreach (var intent in monster.NextMove.Intents.OfType<TargetedMultiAttackIntent>())
                {
                    if (intent.Target == LocalContext.GetMe(creature.CombatState)?.Creature) continue;

                    damageToRemove += intent.GetTotalDamage([creature], enemy);
                }
            }

            if (damageToRemove > 0) RemoveMonsterDamage(breakdown, damageToRemove);

            // Below is kept for that one Elite that makes you take damage every turn per Power, if it uses a custom debuff instead of Disintegration
            // damageAdded += AddPowerDamage(creature.GetPower<Vibration>(), breakdown);
        }
        
        // ReSharper disable once UselessBinaryOperation
        return original - damageToRemove + damageAdded;
    }
    
    private static void RemoveMonsterDamage(Dictionary<string, int> breakdown, int damageToRemove)
    {
        var monstersKey = new LocString(MintyMonstersLocTable, MintyMonstersLocKey).GetFormattedText();

        if (!breakdown.TryGetValue(monstersKey, out var monsterDamage)) return;

        var remaining = monsterDamage - damageToRemove;
        if (remaining > 0)
        {
            breakdown[monstersKey] = remaining;
        }
        else
        {
            breakdown.Remove(monstersKey);
        }
    }
    
    private static int AddPowerDamage(PowerModel? power, Dictionary<string, int> breakdown)
    {
        if (power is not { Amount: > 0 }) return 0;

        var name = power.Title.GetFormattedText();
        breakdown[name] = breakdown.GetValueOrDefault(name) + power.Amount;
        return power.Amount;
    }
}