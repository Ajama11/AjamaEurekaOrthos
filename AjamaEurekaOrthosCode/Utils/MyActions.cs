using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Utils;

public class MyActions
{
    #region Core
    
    public static async Task<IEnumerable<CardModel>> CreateCards<T>(
        int amount,
        CardModel sourceCard,
        PileType pile = PileType.Hand,
        CardPilePosition position = CardPilePosition.Bottom,
        bool preview = true, float previewTime = 1.2f,
        Func<List<CardModel>, List<CardModel>>? modifyCardsBeforePreview = null)
        where T : CardModel
    {
        return await CreateCards(ModelDb.Card<T>(), amount,
            sourceCard.Owner, sourceCard.CombatState!,
            pile, position, preview, previewTime, modifyCardsBeforePreview);
    }

    public static async Task<IEnumerable<CardModel>> CreateCards(
        CardModel canonicalCard, int amount,
        CardModel sourceCard,
        PileType pile = PileType.Hand,
        CardPilePosition position = CardPilePosition.Bottom,
        bool preview = true, float previewTime = 1.2f,
        Func<List<CardModel>, List<CardModel>>? modifyCardsBeforePreview = null)
    {
        return await CreateCards(canonicalCard, amount,
            sourceCard.Owner, sourceCard.CombatState!,
            pile, position, preview, previewTime, modifyCardsBeforePreview);
    }

    public static async Task<IEnumerable<CardModel>> CreateCards<T>(
        int amount,
        Player owner, ICombatState combatState,
        PileType pile = PileType.Hand,
        CardPilePosition position = CardPilePosition.Bottom,
        bool preview = true, float previewTime = 1.2f,
        Func<List<CardModel>, List<CardModel>>? modifyCardsBeforePreview = null)
        where T : CardModel
    {
        return await CreateCards(ModelDb.Card<T>(), amount, owner, combatState,
            pile, position, preview, previewTime, modifyCardsBeforePreview);
    }
    
    public static async Task<IEnumerable<CardModel>> CreateCards(
        CardModel canonicalCard, int amount,
        Player owner, ICombatState combatState,
        PileType pile = PileType.Hand,
        CardPilePosition position = CardPilePosition.Bottom,
        bool preview = true, float previewTime = 1.2f,
        Func<List<CardModel>, List<CardModel>>? modifyCardsBeforePreview = null)
    {
        if (amount == 0 || CombatManager.Instance.IsOverOrEnding) return [];

        List<CardModel> cards = [];

        for (int i = 0; i < amount; i++)
        {
            cards.Add(combatState.CreateCard(canonicalCard, owner));
        }

        if (modifyCardsBeforePreview != null) cards = modifyCardsBeforePreview(cards);

        IReadOnlyList<CardPileAddResult> results =
            await CardPileCmd.AddGeneratedCardsToCombat(cards, pile, owner, position);

        if (pile != PileType.Hand && preview)
        {
            var previewStyle = amount > 5 ?
                CardPreviewStyle.MessyLayout :
                CardPreviewStyle.HorizontalLayout;
            CardCmd.PreviewCardPileAdd(results, previewTime, previewStyle);
        }

        return cards;
    }
    
    public static List<CardModel> GetRandomCards(CardModel sourceCard,
        PileType from, Func<CardModel, bool> filter, int amount = 1)
    {
        return GetRandomCards(sourceCard.Owner, from, filter, amount);
    }
    
    public static List<CardModel> GetRandomCards(Player player,
        PileType from, Func<CardModel, bool> filter, int amount = 1)
    {
        List<CardModel> cards = from.GetPile(player).Cards
            .Where(filter)
            .TakeRandom(amount, player.RunState.Rng.CombatCardSelection)
            .ToList();
        
        return cards;
    }
    
    public static List<CardModel> GetRandomCards(Player player,
        List<CardModel> cards, Func<CardModel, bool> filter, int amount = 1)
    {
        List<CardModel> selectedCards = cards
            .Where(filter)
            .TakeRandom(amount, player.RunState.Rng.CombatCardSelection)
            .ToList();
        
        return selectedCards;
    }
    
    // The reversed order annoys me otherwise...
    public static async Task<IEnumerable<CardModel>> Draw(PlayerChoiceContext context, CardModel card)
    {
        return await CommonActions.Draw(card, context);
    }

    /// For when powers with second amounts should update their second amount before being applied
    public static async Task<T?> ApplyWithExtra<T>(PlayerChoiceContext choiceContext,
        Creature target, decimal amount, 
        Creature? applier, CardModel? cardSource,
        Func<T, T> extraThings) where T : PowerModel
    {
        if (CombatManager.Instance.IsEnding || !target.CanReceivePowers) return null;

        var canonicalPower = ModelDb.Power<T>();
        var power = PowerCmd.FindExistingInstanceForStacking(canonicalPower, target, applier);
        
        bool alreadyExists = power != null;
        if (!alreadyExists) power = canonicalPower.ToMutable();
        
        if (power is not T tPower) return null;

        tPower = extraThings(tPower);

        if (alreadyExists)
        {
            await PowerCmd.ModifyAmount(choiceContext, tPower,
                amount, applier, cardSource);
        }
        else
        {
            await PowerCmd.Apply(choiceContext, tPower,
                target, amount, applier, cardSource);
        }

        return tPower;
    }
    
    /// For when powers with second amounts should update their second amount before being applied
    public static async Task<T?> ApplyWithExtra<T>(PlayerChoiceContext choiceContext,
        Creature target, DynamicVarSource source, 
        Func<T, T> extraThings) where T : PowerModel
    {
        return await ApplyWithExtra(choiceContext,
            target, source.DynamicVars.Power<T>().BaseValue,
            source.Owner, source.Card, extraThings);
    }
    
    /// For when powers with second amounts should update their second amount before being applied
    public static async Task<T?> ApplySelfWithExtra<T>(PlayerChoiceContext choiceContext,
        decimal amount, CardModel cardSource,
        Func<T, T> extraThings) where T : PowerModel
    {
        return await ApplyWithExtra(choiceContext, 
            cardSource.Owner.Creature, amount, 
            cardSource.Owner.Creature, cardSource, extraThings);
    }
    
    /// For when powers with second amounts should update their second amount before being applied
    public static async Task<T?> ApplySelfWithExtra<T>(PlayerChoiceContext choiceContext,
        DynamicVarSource source,
        Func<T, T> extraThings) where T : PowerModel
    {
        return await ApplyWithExtra(choiceContext,
            source.Owner!, source, extraThings);
    }
    
    #endregion
    
    public static async Task<IEnumerable<CardModel>> CreateCards<T>(
        int amount,
        MonsterModel sourceMonster, IReadOnlyList<Creature> targets,
        PileType pile = PileType.Hand,
        CardPilePosition position = CardPilePosition.Bottom,
        bool preview = true, float previewTime = 1.2f,
        Func<List<CardModel>, List<CardModel>>? modifyCardsBeforePreview = null)
        where T : CardModel
    {
        List<CardModel> allCards = [];

        foreach (var creature in targets.Where(c => c.Player != null))
        {
            allCards.AddRange(await CreateCards(
                ModelDb.Card<T>(), amount,
                creature.Player!, sourceMonster.CombatState,
                pile, position, preview, previewTime, modifyCardsBeforePreview));
        }
        
        return allCards;
    }
}