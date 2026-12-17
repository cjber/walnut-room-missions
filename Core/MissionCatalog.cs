using System.Collections.Generic;
using System.Linq;

namespace WalnutRoomMissions
{
    /// <summary>One objective of a mission, in the shape of a vanilla <c>Data/SpecialOrders</c> objective.</summary>
    /// <param name="Type">Vanilla objective class name without the <c>Objective</c> suffix, like <c>Ship</c>.</param>
    /// <param name="RequiredCount">The amount needed to complete the objective.</param>
    /// <param name="Data">Objective data understood by the vanilla objective class.</param>
    public sealed record ObjectiveDef(string Type, int RequiredCount, IReadOnlyDictionary<string, string> Data);

    /// <summary>An item stack given on completion, on top of the Qi Gems.</summary>
    /// <param name="ItemId">Unqualified object ID in <c>Data/Objects</c>.</param>
    /// <param name="Amount">Stack size.</param>
    public sealed record RewardItem(string ItemId, int Amount);

    /// <summary>A Walnut Room mission added to the Qi special orders board.</summary>
    /// <param name="Key">Short mission key; the order ID and string keys are derived from it.</param>
    /// <param name="Duration">A vanilla <c>QuestDuration</c> name.</param>
    /// <param name="RequiredTags">Vanilla special order tags that must match for the board to offer it.</param>
    /// <param name="Gems">Base Qi Gem reward before the reward multiplier.</param>
    /// <param name="Item">Extra item reward.</param>
    /// <param name="Objectives">Objectives, all required.</param>
    public sealed record MissionDef(
        string Key,
        string Duration,
        string RequiredTags,
        int Gems,
        RewardItem Item,
        IReadOnlyList<ObjectiveDef> Objectives)
    {
        /// <summary>The <c>Data/SpecialOrders</c> key.</summary>
        public string OrderId => MissionCatalog.Prefix + this.Key;

        /// <summary>The <c>Strings/SpecialOrderStrings</c> key for the board title.</summary>
        public string NameKey => $"{this.OrderId}_Name";

        /// <summary>The <c>Strings/SpecialOrderStrings</c> key for the board description.</summary>
        public string TextKey => $"{this.OrderId}_Text";

        /// <summary>The <c>Strings/SpecialOrderStrings</c> key for the sentence describing the item reward.</summary>
        public string RewardKey => $"{this.OrderId}_Reward";

        /// <summary>The <c>Strings/SpecialOrderStrings</c> key for an objective line.</summary>
        public string ObjectiveKey(int index) => $"{this.OrderId}_Objective_{index}_Text";

        /// <summary>Every string key this mission needs.</summary>
        public IEnumerable<string> StringKeys =>
            new[] { this.NameKey, this.TextKey, this.RewardKey }.Concat(this.Objectives.Select((_, i) => this.ObjectiveKey(i)));

        /// <summary>The board description text, naming the item reward only when one is granted.</summary>
        public string OrderText(bool includeItemReward) =>
            includeItemReward ? $"[{this.TextKey}] [{this.RewardKey}]" : $"[{this.TextKey}]";
    }

    /// <summary>The missions this mod adds to the Walnut Room board.</summary>
    public static class MissionCatalog
    {
        public const string Prefix = "cjber.WalnutRoomMissions_";
        public const string QiOrderType = "Qi";
        public const string IslandTag = "island";
        public const string QiDropBox = "QiChallengeBox";
        public const string QiDropBoxLocation = "QiNutRoom";

        /// <summary>The same tile vanilla Qi donation challenges highlight in the Walnut Room.</summary>
        public const string QiDropBoxIndicator = "1 3";

        /// <summary>Vanilla durations a mission may use.</summary>
        public static readonly IReadOnlyList<string> Durations = new[] { "Week", "Month", "TwoWeeks", "TwoDays", "ThreeDays", "OneDay" };

        /// <summary>Vanilla objective classes a mission may use.</summary>
        public static readonly IReadOnlyList<string> ObjectiveTypes = new[] { "Collect", "Deliver", "Donate", "Fish", "Gift", "ReachMineFloor", "Ship", "Slay" };

        private static Dictionary<string, string> Tags(string tags) => new() { ["AcceptedContextTags"] = tags };

        private static Dictionary<string, string> Donate(string tags) => new()
        {
            ["DropBox"] = QiDropBox,
            ["DropBoxGameLocation"] = QiDropBoxLocation,
            ["DropBoxIndicatorLocation"] = QiDropBoxIndicator,
            ["AcceptedContextTags"] = tags,
        };

        public static readonly IReadOnlyList<MissionDef> All = new[]
        {
            new MissionDef("VolcanicPurge", "Week", IslandTag, 30, new RewardItem("74", 1), new[]
            {
                new ObjectiveDef("Slay", 150, new Dictionary<string, string> { ["TargetName"] = "Magma,Lava Lurk,Hot Head,Dwarvish Sentry" }),
            }),
            new MissionDef("IridiumHarvest", "Week", IslandTag, 30, new RewardItem("918", 20), new[]
            {
                new ObjectiveDef("Ship", 300, Tags("quality_iridium,category_vegetable/category_fruits")),
            }),
            new MissionDef("TropicalAngler", "Week", IslandTag, 25, new RewardItem("GoldenMysteryBox", 2), new[]
            {
                new ObjectiveDef("Fish", 30, Tags("id_o_836/id_o_837/id_o_838")),
            }),
            new MissionDef("ArtisanEmpire", "Week", IslandTag, 40, new RewardItem("337", 10), new[]
            {
                new ObjectiveDef("Ship", 250000, new Dictionary<string, string> { ["AcceptedContextTags"] = "category_artisan_goods", ["UseShipmentValue"] = "true" }),
            }),
            new MissionDef("FossilDig", "TwoWeeks", IslandTag + ",!dropbox_" + QiDropBox, 35, new RewardItem("TreasureTotem", 3), new[]
            {
                new ObjectiveDef("Donate", 100, Donate("id_o_881")),
                new ObjectiveDef("Donate", 50, Donate("id_o_848")),
            }),
            new MissionDef("DeepDive", "Week", IslandTag, 50, new RewardItem("74", 2), new[]
            {
                new ObjectiveDef("ReachMineFloor", 200, new Dictionary<string, string> { ["SkullCave"] = "true" }),
            }),
            new MissionDef("DiamondRush", "Week", IslandTag, 25, new RewardItem("74", 1), new[]
            {
                new ObjectiveDef("Collect", 15, Tags("id_o_72")),
            }),
            new MissionDef("IslandFeast", "Week", IslandTag, 20, new RewardItem("GoldenAnimalCracker", 1), new[]
            {
                new ObjectiveDef("Ship", 100, Tags("category_cooking")),
            }),
            new MissionDef("IslandOrchard", "Week", IslandTag, 30, new RewardItem("919", 20), new[]
            {
                new ObjectiveDef("Ship", 300, Tags("id_o_91/id_o_832/id_o_834")),
            }),
            new MissionDef("DragonHoard", "TwoWeeks", IslandTag + ",!dropbox_" + QiDropBox, 40, new RewardItem("279", 3), new[]
            {
                new ObjectiveDef("Donate", 10, Donate("id_o_852")),
                new ObjectiveDef("Donate", 20, Donate("id_o_851")),
            }),
            new MissionDef("SerpentHunt", "Week", IslandTag, 30, new RewardItem("288", 10), new[]
            {
                new ObjectiveDef("Slay", 150, new Dictionary<string, string> { ["TargetName"] = "Serpent" }),
            }),
            new MissionDef("GoldenClutch", "Week", IslandTag, 35, new RewardItem("74", 1), new[]
            {
                new ObjectiveDef("Collect", 20, Tags("id_o_928")),
            }),
        };
    }
}
