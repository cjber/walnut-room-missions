using System;
using System.Collections.Generic;
using System.Linq;

namespace WalnutRoomMissions
{
    /// <summary>A shop entry already present before this mod edits the shop.</summary>
    /// <param name="Id">The entry ID in <c>Data/Shops</c>.</param>
    /// <param name="ItemId">The qualified item ID the entry sells.</param>
    /// <param name="TradeItemId">The item required in trade, or <c>null</c> when bought with gold.</param>
    public sealed record ShopEntry(string? Id, string? ItemId, string? TradeItemId);

    /// <summary>The changes needed to merge this mod's loot into an existing shop.</summary>
    /// <param name="RemoveIds">Entry IDs to remove before adding offers.</param>
    /// <param name="AddOffers">Offers to add after removals.</param>
    public sealed record ShopEditPlan(IReadOnlyList<string> RemoveIds, IReadOnlyList<ShopOffer> AddOffers);

    /// <summary>Merges this mod's shop loot with entries other mods or the game already added.</summary>
    public static class ShopEditRules
    {
        /// <summary>
        /// Replace this mod's own stale entries, and skip an offer when another entry already sells the same item
        /// for Qi Gems so two mods do not list the same trade twice.
        /// </summary>
        public static ShopEditPlan Plan(IEnumerable<ShopEntry> existingEntries, IEnumerable<ShopOffer> offers)
        {
            List<ShopEntry> existing = existingEntries.ToList();
            var removeIds = new List<string>();
            var addOffers = new List<ShopOffer>();

            foreach (ShopOffer offer in offers)
            {
                ShopEntry[] ownEntries = existing.Where(entry => entry.Id == offer.EntryId).ToArray();
                removeIds.AddRange(ownEntries.Select(entry => entry.Id!));

                bool alreadySold = existing.Any(entry =>
                    entry.Id != offer.EntryId
                    && string.Equals(entry.ItemId, offer.ItemId, StringComparison.Ordinal)
                    && string.Equals(entry.TradeItemId, ShopLoot.QiGemItemId, StringComparison.Ordinal));
                if (!alreadySold)
                    addOffers.Add(offer);
            }

            return new ShopEditPlan(removeIds.Distinct(StringComparer.Ordinal).ToList(), addOffers);
        }
    }
}
