using System.Collections.Generic;
using System.Linq;

namespace WalnutRoomMissions
{
    /// <summary>A step on Mr. Qi's ladder of regard, reached by completing the missions this mod adds.</summary>
    /// <param name="Number">1 for the first rank.</param>
    /// <param name="Key">Short rank key; the mail and string keys are derived from it.</param>
    /// <param name="MissionsRequired">Distinct missions completed to reach it.</param>
    /// <param name="Gift">Item Qi encloses with the rank letter.</param>
    public sealed record StandingRank(int Number, string Key, int MissionsRequired, RewardItem Gift)
    {
        /// <summary>The mail flag set on the player once the rank is reached; rank letters and the shop's reserve stock test it.</summary>
        public string FlagKey => $"{MissionCatalog.Prefix}Rank_{this.Key}";

        /// <summary>The <c>Data/Mail</c> key of the letter Qi sends on reaching the rank.</summary>
        public string LetterKey => $"{MissionCatalog.Prefix}Letter_{this.Key}";

        /// <summary>The i18n key of the rank's name, used in the letter title and console.</summary>
        public string NameKey => $"rank.{this.Key}.name";

        /// <summary>The i18n key of the letter body.</summary>
        public string LetterTextKey => $"rank.{this.Key}.letter";

        /// <summary>The game state query that is true once the player reached this rank, for per-player offers like the shop's reserve stock.</summary>
        public string Condition => $"PLAYER_HAS_MAIL Current {this.FlagKey}";

        /// <summary>The game state query that opens the rank's contract on the board, reading the team's completed missions live.</summary>
        public string BoardCondition => $"{QiStanding.MissionsCompletedQueryKey} {this.MissionsRequired}";

        /// <summary>The full <c>Data/Mail</c> value: body, the enclosed gift and the title.</summary>
        public string MailText(string body, string title) =>
            $"{body}%item object {this.Gift.ItemId} {this.Gift.Amount} %%[#]{title}";
    }

    /// <summary>The player's standing as the game currently shows it: flagged rank, mission count, and what comes next.</summary>
    /// <param name="MissionsCompleted">Distinct missions of this mod completed, contracts excluded.</param>
    /// <param name="CurrentRank">The highest rank whose flag is already in the player's mail flags, or <c>null</c> before any.</param>
    /// <param name="PendingRank">The highest rank earned by completed missions whose flag is not set yet, when higher than <paramref name="CurrentRank"/>; otherwise <c>null</c>.</param>
    /// <param name="NextRank">The next rank above both recorded progress and unlocked perks, or <c>null</c> at the top.</param>
    public sealed record StandingStatus(
        int MissionsCompleted,
        StandingRank? CurrentRank,
        StandingRank? PendingRank,
        StandingRank? NextRank);

    /// <summary>The standing ladder and the rules that place a player on it.</summary>
    public static class QiStanding
    {
        public const string MissionsCompletedQueryKey = MissionCatalog.Prefix + "MISSIONS_COMPLETED";

        public static readonly IReadOnlyList<StandingRank> Ranks = new[]
        {
            new StandingRank(1, "Regular", 3, new RewardItem("288", 5)),
            new StandingRank(2, "Partner", 6, new RewardItem("279", 2)),
            new StandingRank(3, "Insider", 9, new RewardItem("74", 1)),
        };

        /// <summary>Every i18n key the ladder needs.</summary>
        public static IEnumerable<string> StringKeys => Ranks.SelectMany(rank => new[] { rank.NameKey, rank.LetterTextKey });

        /// <summary>The distinct missions of this mod, contracts excluded, among the completed special order IDs.</summary>
        public static int CountMissions(IEnumerable<string> completedOrderIds)
        {
            HashSet<string> completed = completedOrderIds.ToHashSet();
            return MissionCatalog.All.Count(mission => completed.Contains(mission.OrderId));
        }

        /// <summary>What the player's standing shows from completed missions and the mail flags actually set.</summary>
        public static StandingStatus Status(IEnumerable<string> completedOrderIds, IEnumerable<string> receivedMailFlags)
        {
            int completed = CountMissions(completedOrderIds);
            HashSet<string> flags = receivedMailFlags.ToHashSet();
            StandingRank? current = Ranks.LastOrDefault(rank => flags.Contains(rank.FlagKey));
            StandingRank? pending = Reached(completed)
                .LastOrDefault(rank => current is null || rank.Number > current.Number);
            int progress = System.Math.Max(completed, current?.MissionsRequired ?? 0);
            return new StandingStatus(completed, current, pending, Next(progress));
        }

        /// <summary>Every rank reached with this many completed missions, lowest first.</summary>
        public static IReadOnlyList<StandingRank> Reached(int missionsCompleted) =>
            Ranks.Where(rank => missionsCompleted >= rank.MissionsRequired).ToList();

        /// <summary>The next rank to earn, or <c>null</c> at the top.</summary>
        public static StandingRank? Next(int missionsCompleted) =>
            Ranks.FirstOrDefault(rank => missionsCompleted < rank.MissionsRequired);

        /// <summary>The rank with this number.</summary>
        public static StandingRank ByNumber(int number) => Ranks.First(rank => rank.Number == number);
    }
}
