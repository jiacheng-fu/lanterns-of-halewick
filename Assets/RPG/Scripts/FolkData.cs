using System.Collections.Generic;

namespace RPG
{
    /// What the people of each place wear. Those who give work or take part in the story keep the looks they have always had.
    public static partial class GameData
    {
        /// By person, or by person and scene for those who turn up in several towns. The sheets and portraits come from Tools/make_region_folk.py.
        static readonly Dictionary<string, string> dressed = new Dictionary<string, string>
        {
            // Port Halewick and Westfield
            { "pedlar", "Adult-F-002~port3" }, { "ef1", "Adult-M-008d~port3" }, { "ef2", "Adult-F-001~port3" }, { "ef3", "Old-F-001~port3" }, { "efkid1", "Child-M-002d~port3" }, { "efkid2", "Child-F-001d~port3" },
            { "efhand", "Adult-M-003~port3" }, { "halfhost", "Adult-F-006~port3" }, { "halfguest", "Adult-M-005~port3" }, { "half2", "Old-M-001~port3" }, { "half3", "Adult-M-002d~port3" }, { "smith", "Adult-F-004~port3" },
            { "armorer", "Adult-M-006~port3" }, { "grocer", "Adult-F-005d~port3" }, { "innkeeper", "Adult-M-009~port3" }, { "gull1", "Old-M-001~port4" }, { "forge1", "Child-M-002~port3" }, { "arm1", "Adult-M-006d~port3" },
            { "chapel1", "Old-F-001d~port3" }, { "grandma", "Old-F-001d~port4" }, { "guest", "Adult-M-004~port3" }, { "kid3", "Child-F-002~port3" }, { "kid4", "Child-M-002~port4" }, { "kid5", "Child-F-001~port3" },
            { "t1", "Adult-F-001~port4" }, { "t2", "Adult-F-002~port4" }, { "t3", "Adult-F-003~port3" }, { "t4", "Adult-M-001d~port3" }, { "t5", "Adult-M-002d~port4" }, { "t6", "Adult-M-003~port4" },
            { "t7", "Adult-M-004d~port3" }, { "t8", "Adult-M-005~port4" }, { "t9", "Adult-M-008~port3" }, { "t10", "Old-F-001~port4" }, { "t11", "Adult-M-002~port3" }, { "t12", "Adult-M-004~port4" },
            { "t13", "Adult-F-003d~port3" }, { "t14", "Adult-F-001d~port3" }, { "t16", "Adult-M-008~port4" }, { "t17", "Adult-M-005~port3" }, { "t18", "Adult-F-002d~port3" }, { "t19", "Adult-F-006~port4" },
            { "t24", "Old-M-001d~port3" }, { "t25", "Adult-M-007~port3" },
            // the charcoal burners
            { "char1", "Adult-M-006~wood3" }, { "char2", "Old-F-001~wood3" }, { "char3", "Child-M-001d~wood3" }, { "woodcutter", "Adult-M-006~wood4" }, { "herbalist", "Adult-F-004d~wood3" },
            // Greenhollow
            { "shepherd", "Adult-M-002~farm3" }, { "nettle1", "Adult-M-002~farm4" }, { "nettle2", "Adult-F-006~farm3" }, { "nettlekid", "Child-F-002~farm3" }, { "fold1", "Adult-M-004~farm3" }, { "fold2", "Old-F-001~farm3" },
            { "miller", "Adult-M-003d~farm3" }, { "weaver", "Adult-F-001~farm3" }, { "appleboy", "Child-M-001d~farm3" }, { "applegirl", "Child-F-002d~farm3" }, { "oldapple", "Old-F-001~farm4" }, { "cartman", "Adult-M-005~farm3" },
            { "gardener", "Adult-F-006~farm4" }, { "applehost", "Adult-M-009~farm3" }, { "appleguest", "Adult-F-003~farm3" }, { "farm1", "Adult-M-001~farm3" }, { "apple2", "Adult-M-008d~farm3" }, { "apple3", "Adult-F-006d~farm3" },
            { "hand1", "Adult-M-001~farm4" }, { "hand2", "Adult-F-005~farm3" }, { "hand3", "Adult-M-003~farm3" }, { "kid6", "Child-F-001d~farm3" }, { "v1@Greenhollow", "Adult-M-001d~farm3" }, { "v2@Greenhollow", "Adult-F-002~farm3" },
            { "v3@Greenhollow", "Adult-F-006d~farm4" }, { "v4@Greenhollow", "Adult-M-004d~farm3" }, { "v5@Greenhollow", "Adult-F-003~farm4" }, { "v6@Greenhollow", "Adult-M-002d~farm3" }, { "v7@Greenhollow", "Child-M-001~farm3" }, { "v8@Greenhollow", "Old-F-001d~farm3" },
            // Saltcove
            { "beachkid", "Child-M-002~coast3" }, { "rest1", "Old-M-001~coast3" }, { "rest2", "Adult-F-005~coast3" }, { "restkid", "Child-M-002d~coast3" }, { "netmaker", "Adult-F-002d~coast3" }, { "fishwife", "Adult-F-004~coast3" },
            { "oldsalt", "Old-M-001~coast4" }, { "saltgirl", "Child-F-001d~coast3" }, { "painter", "Adult-M-004~coast3" }, { "codhost", "Adult-M-007~coast3" }, { "cod2", "Adult-F-005~coast4" }, { "angler", "Adult-M-006~coast3" },
            { "sailor1", "Adult-M-002~coast3" }, { "sailor2", "Adult-M-009d~coast3" }, { "net", "Adult-F-002~coast3" }, { "v1@Saltcove", "Adult-M-001~coast3" }, { "v2@Saltcove", "Adult-F-002~coast4" }, { "v3@Saltcove", "Adult-F-006~coast3" },
            { "v4@Saltcove", "Adult-M-004~coast4" }, { "v5@Saltcove", "Adult-F-003~coast3" }, { "v6@Saltcove", "Adult-M-002~coast4" }, { "v7@Saltcove", "Child-M-001~coast3" }, { "v8@Saltcove", "Old-F-001d~coast3" },
            // Frostpeak
            { "chopper", "Adult-M-006d~peak3" }, { "furrier", "Adult-F-006d~peak3" }, { "snowkid", "Child-M-002~peak3" }, { "snowkid2", "Child-F-002~peak3" }, { "oldfrost", "Old-M-001~peak3" }, { "mittenhost", "Adult-F-004d~peak3" },
            { "mitten2", "Adult-M-003~peak3" }, { "mitten3", "Adult-F-001~peak3" }, { "pick1", "Adult-M-008~peak3" }, { "pick3", "Adult-M-001~peak3" }, { "trapper", "Adult-M-005~peak3" }, { "v1@Frostpeak", "Adult-M-001~peak4" },
            { "v2@Frostpeak", "Adult-F-002~peak3" }, { "v3@Frostpeak", "Adult-F-006~peak3" }, { "v4@Frostpeak", "Adult-M-004d~peak3" }, { "v5@Frostpeak", "Adult-F-003~peak3" }, { "v6@Frostpeak", "Adult-M-002~peak3" }, { "v7@Frostpeak", "Child-M-001~peak3" },
            { "v8@Frostpeak", "Old-F-001~peak3" },
            // Suncleft
            { "dunegrocer", "Adult-M-004d~dune3" }, { "spicer", "Adult-F-002~dune3" }, { "rugseller", "Adult-M-005~dune3" }, { "storyteller", "Old-M-001d~dune3" }, { "dunekid1", "Child-F-001~dune3" }, { "dunekid2", "Child-M-001d~dune3" },
            { "gardener2", "Adult-F-006d~dune3" }, { "datepicker", "Adult-M-002d~dune3" }, { "granary", "Old-F-001d~dune3" }, { "potter", "Adult-F-003d~dune3" }, { "w1", "Adult-M-008d~dune3" }, { "w2", "Adult-F-004d~dune3" },
            { "w3", "Adult-F-005d~dune3" }, { "w4", "Old-M-001d~dune4" }, { "w5", "Adult-M-001d~dune3" }, { "w6", "Adult-F-001d~dune3" }, { "seraiguest", "Adult-M-006d~dune3" }, { "serai2", "Adult-M-003d~dune3" },
            { "camp1", "Old-F-001d~dune4" }, { "camp2", "Adult-M-007d~dune3" }, { "campkid", "Child-M-002d~dune3" },
            // the Fenmere
            { "fenweaver", "Old-F-001~fen3" }, { "boatwright", "Adult-M-008d~fen3" }, { "mossgirl", "Child-F-002~fen3" }, { "kidfen1", "Child-M-001~fen3" }, { "kidfen2", "Child-F-001~fen3" }, { "fishpen", "Adult-M-005~fen3" },
            { "fenbride", "Adult-F-002d~fen3" }, { "mender", "Adult-F-005d~fen3" }, { "roofer", "Adult-M-001~fen3" }, { "ducker", "Adult-F-006~fen3" }, { "fenherb", "Adult-F-001d~fen3" }, { "fv1", "Adult-M-003d~fen3" },
            { "fv2", "Adult-F-003~fen3" }, { "fv3", "Old-M-001~fen3" }, { "fv4", "Adult-F-001~fen3" }, { "fv5", "Old-M-001~fen4" }, { "heronhost", "Adult-F-006d~fen3" }, { "heronguest", "Adult-M-006~fen3" },
            { "heron2", "Old-F-001d~fen3" }, { "heron3", "Adult-M-009~fen3" }, { "peat2", "Adult-F-003~fen4" }, { "peat3", "Child-M-002~fen3" },
        };
        /// The place whose clothes are worn in a scene.
        static readonly Dictionary<string, string> dress = new Dictionary<string, string> { { "Greenhollow", "farm" }, { "Saltcove", "coast" }, { "Frostpeak", "peak" }, { "Suncleft", "dune" }, { "Fenmere", "fen" }, { "Whisperwood", "wood" } };
        public static string Dress(string scene) => dress.TryGetValue(scene ?? "", out var s) ? s : Land.Of(scene)?.Dress ?? "port";
        /// Children who want a game, and travellers in trouble: they have something to say, so they need a portrait too.
        public static readonly Dictionary<string, string[]> Players = new Dictionary<string, string[]>
        {
            { "port", new[] { "Child-F-001~port5", "Child-M-001d~port5", "Child-F-b~port5", "Child-M-002~port5" } },
            { "farm", new[] { "Child-F-002~farm5", "Child-M-001~farm5", "Child-M-b~farm5", "Child-F-001d~farm5" } },
            { "coast", new[] { "Child-F-001~coast5", "Child-M-002~coast5", "Child-F-b~coast5", "Child-M-001d~coast5" } },
            { "peak", new[] { "Child-F-002~peak5", "Child-M-001~peak5", "Child-M-b~peak5", "Child-F-001~peak5" } },
            { "dune", new[] { "Child-F-001d~dune5", "Child-M-001d~dune5", "Child-F-b~dune5", "Child-M-002d~dune5" } },
            { "fen", new[] { "Child-F-001~fen5", "Child-M-002d~fen5", "Child-F-b~fen5", "Child-M-001~fen5" } },
            { "wood", new[] { "Child-F-002d~wood5", "Child-M-002~wood5", "Child-F-001~wood5", "Child-M-b~wood5" } },
        };
        public static readonly Dictionary<string, string[]> Stranded = new Dictionary<string, string[]>
        {
            { "port", new[] { "Adult-M-007~port5", "Adult-F-005~port5" } },
            { "farm", new[] { "Adult-M-006~farm5", "Adult-F-004d~farm5" } },
            { "coast", new[] { "Adult-M-004~coast5", "Adult-F-001d~coast5" } },
            { "peak", new[] { "Adult-M-001~peak5", "Adult-F-003~peak5" } },
            { "dune", new[] { "Adult-M-008d~dune5", "Adult-F-005d~dune5" } },
            { "fen", new[] { "Adult-M-009d~fen5", "Adult-F-002~fen5" } },
            { "wood", new[] { "Adult-M-006d~wood5", "Adult-F-005~wood5" } },
        };
        public static string Wears(string id, string scene) => dressed.TryGetValue(id + "@" + scene, out var s) || dressed.TryGetValue(id, out s) ? s : Npcs[id].sprite;
    }
}
