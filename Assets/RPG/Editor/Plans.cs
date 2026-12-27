using System.Collections.Generic; using UnityEngine;

/// The town plans, drawn to scale by tools/towns. How they were worked out is told in docs/towns.md.
public static partial class WorldBuilder
{
    static readonly Layout Harbourtown = new Layout
    {
        name = "Port Halewick", look = "Port", open = -1, wall = P(296.5f, 161.5f, 300.5f, 169f, 300f, 183f, 294f, 203f, 286f, 215f, 272f, 223.4f, 258f, 229f, 246f, 230f, 232f, 213f, 196f, 213f, 172f, 198f, 150f, 192f, 134f, 164f, 133f, 122f, 145f, 102f, 149f, 84f, 171f, 80f, 187f, 76.5f, 203f, 76.5f, 216f, 76f, 240f, 75.6f, 252f, 76.6f, 261f, 85f, 270f, 94f, 282f, 100f, 299f, 104f, 302.5f, 122f, 302f, 139f, 296.5f, 149f), towers = new[] { 1, 2, 3, 5, 6, 16, 17, 19, 21, 22, 23, 24, 25 }, opens = new[] { 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 },
        ways = { (new Vector2(296.5f, 155.3f), new Vector2(1, 0), "The High Road") }, holes = {  },
        streets = new[]
        {
            new Street(5.4f, false, P(302f, 155f, 296f, 155.4f, 284f, 156.4f, 274f, 157f, 263f, 154.4f, 253f, 150.6f, 246f, 150f)),
            new Street(3.6f, false, P(234.4f, 150f, 232.6f, 157f)),
            new Street(4.4f, false, P(200f, 127.5f, 200.6f, 132f, 206f, 138.6f, 209.8f, 147f, 210.6f, 157f)),
            new Street(4.4f, false, P(212f, 165f, 213.4f, 176f, 210.6f, 186f, 209.4f, 197f)),
            new Street(4f, false, P(235f, 181.5f, 224f, 181f, 212.6f, 178.6f)),
            new Street(3.4f, false, P(196f, 160f, 190.6f, 155f, 189f, 149f)),
            new Street(3.4f, false, P(197f, 164f, 191f, 169.6f, 186f, 170f)),
            new Street(3f, false, P(234.4f, 145.6f, 234.4f, 199f)),
            new Street(4.4f, false, P(235.6f, 197.4f, 197f, 197.4f)),
            new Street(2.8f, false, P(198f, 197f, 198f, 177.4f)),
            new Street(2.8f, false, P(198f, 174.2f, 186f, 174.2f)),
            new Street(2.6f, false, P(185.9f, 174f, 185.9f, 143f)),
            new Street(2.8f, false, P(221.8f, 144f, 221.8f, 134.4f, 214f, 134.4f, 214f, 126f, 190f, 126f)),
            new Street(4.2f, false, P(178.4f, 191.4f, 177.6f, 170f, 177.6f, 150f, 180.4f, 140f, 187f, 134f, 188f, 126f, 187.4f, 117f, 193f, 109f, 196f, 102f)),
            new Street(3.6f, false, P(187f, 134f, 200.6f, 132.6f)),
            new Street(3.4f, false, P(178f, 167f, 166f, 165.4f, 155f, 167.6f, 147f, 174f)),
            new Street(3.4f, false, P(178f, 181f, 166f, 180.6f, 154f, 182f)),
            new Street(3.2f, false, P(177.6f, 152f, 167.5f, 151.6f, 167.5f, 149f)),
            new Street(3f, false, P(167.5f, 143.6f, 169.6f, 140.6f, 171f, 132f, 171.6f, 120.6f, 187f, 118f)),
            new Street(3.2f, false, P(171.4f, 120.6f, 161f, 119.4f, 152f, 120f)),
            new Street(3f, false, P(162.8f, 140f, 157f, 138f)),
            new Street(4.4f, false, P(196f, 102f, 184f, 98f, 170f, 96.6f, 156f, 92f)),
            new Street(4.4f, false, P(198f, 117.6f, 196.6f, 109f, 196.6f, 102f, 200f, 94.4f, 209f, 94.6f, 212f, 100f)),
            new Street(3.4f, false, P(193.4f, 99f, 190f, 88f, 178f, 84.6f, 164f, 86f)),
            new Street(3.2f, false, P(201f, 116.8f, 214f, 117f, 226f, 117.4f, 232f, 122.6f, 234f, 126.6f, 246f, 127f, 246.2f, 159f)),
            new Street(4.4f, false, P(212f, 100f, 222f, 106f, 238f, 108.6f, 254f, 109f, 267f, 113.6f, 275f, 123f, 277.6f, 137f, 280.4f, 148f, 287f, 155f)),
            new Street(3f, false, P(213.2f, 109f, 213.2f, 102f)),
            new Street(3.2f, false, P(255f, 109.6f, 254.6f, 119f, 260.6f, 128.6f, 275.6f, 130.4f)),
            new Street(3f, false, P(267f, 113.6f, 269f, 100f)),
            new Street(3.4f, false, P(233f, 107f, 233f, 90f, 236f, 84.4f, 255f, 86f)),
            new Street(4f, false, P(267.6f, 156f, 265f, 166f, 267.4f, 181f, 268.4f, 193f, 264.4f, 203.6f)),
            new Street(3f, false, P(268f, 183.7f, 276f, 183.7f)),
            new Street(3.2f, false, P(286.6f, 158f, 285.4f, 170f, 286.2f, 190f, 286.4f, 203f, 281f, 210.6f, 268f, 212.4f, 262f, 216.8f)),
            new Street(3.2f, false, P(265.6f, 136.2f, 257f, 138f, 254.6f, 151f)),
            new Street(3f, false, P(272.6f, 136.3f, 278f, 137f)),
            new Street(2.8f, false, P(246f, 158.6f, 262f, 158.8f)),
            new Street(2.8f, false, P(262.2f, 158f, 262.2f, 178f)),
            new Street(3f, false, P(247.3f, 109f, 247.3f, 108f))
        },
        squares = new Vector2[][] { P(195.6f, 157f, 214f, 156f, 232.6f, 157.2f, 231.4f, 166.6f, 216f, 167.8f, 196.4f, 166.4f), P(245.6f, 177.6f, 262f, 177.4f, 271.6f, 176.6f, 272.6f, 186.4f, 252f, 186.6f, 245.6f, 186.6f), P(236.8f, 82f, 256f, 84f, 257.6f, 101.4f, 236.8f, 101.4f), P(141f, 138.8f, 161.6f, 137.6f, 161.6f, 141f, 150f, 141.2f, 148.6f, 146f, 141f, 146f), P(191f, 96f, 202f, 97f, 201.4f, 107f, 191.6f, 108f) }, greens = new Vector2[][] { P(238f, 96.6f, 243.4f, 96.6f, 243.4f, 101f, 238f, 101f), P(251.4f, 96.6f, 257.4f, 96.6f, 257.4f, 101f, 251.4f, 101f) },
        yards = new Raised[] {  },
        // x, z, turn, width, depth, floors, door in the long side, what it is
        lots = new[]
        {
            new Lot(247.6f, 89.6f, 0f, 8, 10, 2, false, "church"), new Lot(247.6f, 81.6f, 0f, 8, 8, 2, false, "church2"), new Lot(253.6f, 94.4f, 0f, 4, 4, 6, false, "steeple"), new Lot(200.3f, 151.5f, 0f, 8, 8, 3, false, "hall"),
            new Lot(206f, 153.4f, 0f, 4, 4, 5, false, "clock"), new Lot(224.4f, 151.4f, 0f, 14, 12, 2, false, "House1_08_TD:inn"), new Lot(170.6f, 158f, 0f, 12, 10, 2, false, "House1_06_TD:smith"), new Lot(224f, 99.9f, 0f, 12, 10, 2, false, "House1_13_TD:guild"),
            new Lot(264f, 147f, 0f, 16, 11, 2, false, "House1_04_TD"), new Lot(160f, 110.8f, 0f, 12, 12, 2, false, "House1_02_TD"), new Lot(275.6f, 196f, -90f, 12, 9, 2, false, "House1_09_TD"), new Lot(165.4f, 174.2f, 0f, 14, 9, 2, false, "House1_05_TD"),
            new Lot(154f, 132.4f, 0f, 12, 7, 2, false, "House2_04"), new Lot(143.6f, 132.6f, 0f, 6, 6, 2, false, "House2_02"), new Lot(257f, 219.4f, 0f, 6, 6, 2, false, "House2_02"), new Lot(229.64f, 191.09f, 0f, 6, 8, 4, false, "wharf"),
            new Lot(224f, 191.07f, 0f, 6, 8, 1, false, "wharf"), new Lot(218.36f, 191.08f, 0f, 6, 8, 2, false, "wharf"), new Lot(204.76f, 191.1f, 0f, 4, 8, 4, false, "wharf"), new Lot(199.65f, 170.41f, -90.9f, 4, 8, 1, true, ""),
            new Lot(205.27f, 171.14f, -0.9f, 4, 6, 2, false, ""), new Lot(220.82f, 170.97f, -85.4f, 4, 8, 3, true, ""), new Lot(227.45f, 171.61f, 4.6f, 6, 6, 2, false, ""), new Lot(208.2f, 177.06f, -11.5f, 4, 6, 3, true, ""),
            new Lot(205.6f, 181.44f, 74.4f, 4, 8, 2, false, ""), new Lot(199.74f, 137.77f, -140.7f, 4, 6, 1, true, ""), new Lot(200.97f, 142.75f, 116.8f, 4, 8, 3, false, ""), new Lot(230.04f, 177.08f, -92.6f, 4, 6, 2, true, ""),
            new Lot(224.23f, 176.52f, -97.9f, 4, 6, 3, true, ""), new Lot(219.3f, 175.88f, -11.9f, 4, 4, 2, false, ""), new Lot(217.68f, 184.06f, -105.6f, 4, 8, 1, false, ""), new Lot(205.94f, 131.25f, -145.6f, 4, 6, 2, true, ""),
            new Lot(209.28f, 135.9f, -56.2f, 4, 4, 3, false, ""), new Lot(212.5f, 139.96f, -65.7f, 6, 6, 2, false, ""), new Lot(214.21f, 148.44f, -171.7f, 4, 8, 3, true, ""), new Lot(214.86f, 154.15f, -85.4f, 4, 4, 2, false, ""),
            new Lot(229.14f, 185.26f, -92.6f, 4, 8, 1, true, ""), new Lot(201.47f, 185.16f, -90f, 4, 4, 2, false, ""), new Lot(193.79f, 151.52f, -159.3f, 4, 6, 3, true, ""), new Lot(190.61f, 160.28f, -132.8f, 4, 6, 1, true, ""),
            new Lot(190.04f, 165.19f, 39.9f, 4, 4, 2, false, ""), new Lot(193.85f, 129.44f, -90f, 4, 6, 3, true, "kids"), new Lot(191.15f, 137.63f, -84.1f, 4, 6, 2, true, ""), new Lot(292.37f, 149.1f, 4.8f, 6, 8, 3, false, ""),
            new Lot(251.08f, 145.48f, -95.5f, 4, 6, 2, true, "bram"), new Lot(292.07f, 160.67f, -85.2f, 4, 6, 3, true, ""), new Lot(271.27f, 163.16f, -12.1f, 4, 8, 2, false, ""), new Lot(250.59f, 155.33f, -6.2f, 4, 4, 1, false, ""),
            new Lot(261.93f, 189.79f, 94.8f, 6, 8, 2, false, ""), new Lot(269.8f, 170.02f, -170.9f, 4, 6, 1, true, ""), new Lot(270.64f, 174.67f, -80.9f, 4, 4, 2, false, ""), new Lot(273.97f, 188.38f, -85.2f, 4, 8, 3, false, ""),
            new Lot(252.38f, 138.22f, 73.4f, 6, 6, 2, false, ""), new Lot(250f, 113.95f, 87.6f, 6, 6, 1, false, ""), new Lot(249.22f, 119.32f, 98.5f, 4, 8, 2, false, ""), new Lot(252.57f, 124.44f, 122f, 6, 6, 1, false, ""),
            new Lot(254.23f, 128.97f, 122f, 4, 8, 2, false, ""), new Lot(258.49f, 115.39f, -92.4f, 4, 4, 1, false, ""), new Lot(261.45f, 121.04f, -148f, 6, 8, 2, true, ""), new Lot(267.29f, 125.57f, -96.8f, 4, 6, 1, true, ""),
            new Lot(232.36f, 112.11f, -99.2f, 4, 6, 2, true, ""), new Lot(238.12f, 112.65f, -94.7f, 4, 6, 1, true, ""), new Lot(243.84f, 113.06f, -91.4f, 4, 6, 2, true, ""), new Lot(266.94f, 120.24f, -139.6f, 4, 6, 1, true, ""),
            new Lot(275.57f, 146.87f, 104.3f, 4, 4, 2, false, ""), new Lot(259.52f, 106.49f, -109.5f, 4, 6, 1, true, ""), new Lot(264.08f, 107.75f, -19.5f, 4, 4, 2, false, ""), new Lot(272.56f, 113.18f, -139.3f, 4, 8, 1, true, ""),
            new Lot(277.27f, 119.33f, -143.5f, 4, 6, 2, true, ""), new Lot(284.05f, 144f, -163.1f, 4, 6, 1, true, ""), new Lot(256.09f, 190.35f, 1f, 4, 6, 2, false, ""), new Lot(172.92f, 185.56f, 92.1f, 4, 6, 3, false, ""),
            new Lot(172.9f, 147.85f, 76.9f, 4, 6, 2, false, ""), new Lot(176.35f, 139.66f, 70.9f, 4, 4, 3, false, ""), new Lot(179.4f, 133.68f, -47.6f, 6, 8, 2, true, ""), new Lot(183.4f, 127.55f, -5.3f, 4, 6, 1, true, ""),
            new Lot(182.5f, 122.44f, 93.8f, 4, 6, 2, false, ""), new Lot(184.01f, 113.11f, 59.2f, 6, 6, 3, false, ""), new Lot(187.9f, 108.76f, -34.4f, 4, 6, 2, true, ""), new Lot(201.76f, 112.37f, -170.8f, 4, 6, 1, true, ""),
            new Lot(196.03f, 93.08f, 60.5f, 4, 4, 2, false, ""), new Lot(200.31f, 89.38f, 4.9f, 4, 6, 1, false, ""), new Lot(185.91f, 94.28f, -103.9f, 4, 8, 2, true, ""), new Lot(178.38f, 92f, -95.7f, 6, 8, 1, true, ""),
            new Lot(172.77f, 91.4f, -5.7f, 4, 6, 2, false, ""), new Lot(167.79f, 91.18f, -108.2f, 4, 6, 1, true, ""), new Lot(161.63f, 89.23f, -108.2f, 4, 6, 2, true, ""), new Lot(185.32f, 103.22f, -108.1f, 4, 6, 1, true, ""),
            new Lot(178.59f, 101.91f, -95.7f, 4, 8, 2, true, ""), new Lot(171.09f, 100.84f, -98.8f, 4, 8, 1, true, ""), new Lot(163.56f, 98.99f, -108.2f, 4, 8, 2, true, ""), new Lot(157.05f, 97.79f, -18.2f, 6, 6, 1, false, ""),
            new Lot(193.89f, 88.08f, -157.4f, 4, 6, 2, true, ""), new Lot(188.96f, 82.77f, -16.2f, 6, 6, 1, false, ""), new Lot(182.35f, 81.97f, -105.7f, 4, 8, 2, true, ""), new Lot(161.86f, 162.26f, -78.7f, 4, 6, 1, true, ""),
            new Lot(156.34f, 163.58f, -77.5f, 4, 6, 2, true, ""), new Lot(148.63f, 167.66f, -51.3f, 4, 8, 1, true, ""), new Lot(155.48f, 172.28f, -55.5f, 4, 6, 2, true, ""), new Lot(151.31f, 176.48f, 38.7f, 4, 6, 1, false, ""),
            new Lot(156.65f, 177.72f, 6.7f, 4, 4, 2, false, ""), new Lot(166.16f, 184.83f, -87.6f, 4, 8, 1, true, ""), new Lot(160.39f, 185.92f, 6.7f, 4, 6, 2, false, ""), new Lot(176.64f, 123.37f, -80.4f, 4, 6, 1, true, ""),
            new Lot(166.87f, 133.94f, -8.2f, 4, 8, 2, true, ""), new Lot(167.45f, 127.2f, -3f, 4, 6, 1, true, ""), new Lot(176.94f, 115.02f, 9.6f, 6, 6, 2, false, ""), new Lot(169.12f, 115.55f, -6.6f, 4, 6, 1, false, ""),
            new Lot(163.79f, 123.41f, -6.6f, 4, 4, 2, false, ""), new Lot(159.53f, 123.25f, 2.9f, 4, 4, 1, false, ""), new Lot(207.22f, 113.04f, -90.9f, 4, 6, 2, true, ""), new Lot(217.87f, 113.46f, -91.9f, 4, 6, 1, true, ""),
            new Lot(223.51f, 113.63f, -92.1f, 4, 6, 2, true, ""), new Lot(240.17f, 122.05f, -1.9f, 6, 6, 1, false, ""), new Lot(271.85f, 105.14f, 171.6f, 4, 8, 2, true, ""), new Lot(264.77f, 102.6f, -8.4f, 4, 6, 1, true, ""),
            new Lot(281.91f, 166.68f, -5.1f, 4, 8, 2, true, ""), new Lot(289.89f, 184.7f, -177.7f, 4, 8, 1, true, ""), new Lot(289.89f, 191.3f, -178.8f, 4, 6, 2, true, ""), new Lot(289.96f, 196.95f, -179.1f, 4, 6, 1, true, ""),
            new Lot(290.04f, 201.72f, -90.7f, 4, 4, 2, false, ""), new Lot(284.88f, 211.24f, -38.2f, 4, 6, 1, true, ""), new Lot(279.13f, 214.63f, -81.8f, 4, 6, 2, true, ""), new Lot(157.06f, 150.07f, -1.8f, 4, 6, 1, false, ""),
            new Lot(278.68f, 178.63f, 3.9f, 4, 6, 1, false, ""), new Lot(141.39f, 162.91f, 5.9f, 4, 8, 1, false, ""), new Lot(142.63f, 115.13f, -87f, 4, 6, 2, true, ""), new Lot(292.98f, 176.69f, -81.2f, 4, 6, 2, true, ""),
            new Lot(175.91f, 108.13f, -4.9f, 4, 6, 2, false, ""), new Lot(161.54f, 151.39f, -9.7f, 4, 6, 2, false, ""), new Lot(176.49f, 127.87f, 6.5f, 4, 4, 2, false, ""), new Lot(147.75f, 153.04f, -87.2f, 4, 6, 1, true, ""),
            new Lot(276.58f, 106.7f, 3.1f, 4, 6, 2, false, ""), new Lot(225.84f, 84.05f, 0.4f, 4, 4, 1, false, ""), new Lot(192.87f, 144.65f, -99.7f, 4, 6, 2, true, "armour"), new Lot(207.97f, 82.8f, 1.9f, 4, 8, 2, false, ""),
            new Lot(293.39f, 167.47f, -82.3f, 4, 6, 2, true, ""), new Lot(207.34f, 104.75f, 6.1f, 4, 8, 1, false, ""), new Lot(197.52f, 81.39f, 3f, 4, 6, 2, false, ""), new Lot(153.93f, 88.31f, 0.3f, 4, 8, 1, false, ""),
            new Lot(208.08f, 203.81f, 6.9f, 4, 4, 2, false, ""), new Lot(148.69f, 181.8f, 9.5f, 4, 4, 2, false, ""), new Lot(150.16f, 159.18f, -9.5f, 4, 4, 1, false, ""), new Lot(295.94f, 183.44f, 6.1f, 4, 4, 2, false, ""),
            new Lot(221.74f, 89.5f, -83.3f, 4, 6, 2, true, ""), new Lot(263.71f, 96.69f, -97.6f, 4, 6, 2, true, ""), new Lot(263.5f, 220.62f, -8.7f, 4, 4, 1, false, "")
        },
        // x, z, turn, width, depth, what it is used for
        crofts = new Croft[]
        {
            new Croft(292f, 107.6f, 0f, 12f, 6.6f, "orchard"), new Croft(292f, 115.6f, 0f, 14.6f, 6.6f, "veg"), new Croft(292f, 123.6f, 0f, 14.6f, 6.6f, "orchard"), new Croft(292f, 131.6f, 0f, 14.6f, 6.6f, "veg"), new Croft(203.21f, 176.04f, 78.5f, 3.57f, 5.6f, "veg"),
            new Croft(200.66f, 180.06f, 74.4f, 2.93f, 2f, "yard"), new Croft(196.42f, 140.49f, 129.3f, 3.57f, 4f, "veg"), new Croft(223.28f, 185.32f, -105.6f, 2.93f, 3.2f, "yard"), new Croft(208.65f, 129.39f, -55.6f, 3.57f, 2f, "veg"), new Croft(216.34f, 138.22f, -65.7f, 4.17f, 2f, "nets"),
            new Croft(191.19f, 140.93f, -174.1f, 4.77f, 2f, "veg"), new Croft(291.88f, 143.19f, 4.8f, 5.37f, 3.6f, "orchard"), new Croft(250.5f, 142.12f, -5.5f, 3.57f, 2f, "orchard"), new Croft(279.68f, 187.9f, -85.2f, 3.53f, 3.2f, "veg"), new Croft(231.8f, 115.55f, 170.8f, 4.77f, 2.4f, "veg"),
            new Croft(237.84f, 116.13f, 175.3f, 5.37f, 2.4f, "nets"), new Croft(219.2f, 111.5f, 180, 3.4f, 1.6f, "nets"), new Croft(242.84f, 117.13f, 178.6f, 3.57f, 3.6f, "veg"), new Croft(276.03f, 112.17f, -49.3f, 4.21f, 2f, "orchard"), new Croft(279.52f, 116.17f, -53.5f, 2.97f, 2.8f, "yard"), new Croft(287.28f, 143.33f, -73.1f, 4.77f, 2f, "yard"),
            new Croft(180.12f, 127.25f, 84.7f, 2.97f, 2f, "veg"), new Croft(180.34f, 109.87f, 59.2f, 3.57f, 3.2f, "veg"), new Croft(183.19f, 106.99f, 55.6f, 2.97f, 5.2f, "veg"), new Croft(185.92f, 90.48f, -13.9f, 5.41f, 2.8f, "yard"), new Croft(177.6f, 87.69f, -5.7f, 4.81f, 2f, "veg"),
            new Croft(161.7f, 85.16f, -18.2f, 2.97f, 3.2f, "yard"), new Croft(155.17f, 101.6f, 161.8f, 4.17f, 2f, "orchard"), new Croft(191f, 78.98f, -16.2f, 3.57f, 2f, "veg"), new Croft(160.98f, 157.86f, 11.3f, 5.37f, 4.4f, "orchard"), new Croft(155.32f, 159f, 12.5f, 4.77f, 4.8f, "nets"),
            new Croft(146.76f, 163.4f, 38.7f, 4.81f, 4.4f, "nets"), new Croft(166.32f, 188.72f, -177.6f, 6.61f, 3.2f, "veg"), new Croft(169.9f, 108.78f, -6.6f, 3.53f, 7.2f, "yard"), new Croft(261.52f, 102.12f, 81.6f, 4.77f, 2f, "yard"), new Croft(277.84f, 166.32f, 84.9f, 6.61f, 3.6f, "orchard"),
            new Croft(293.78f, 191.22f, -88.8f, 5.37f, 3.2f, "orchard"), new Croft(293.24f, 196.3f, -89.1f, 4.17f, 2f, "veg")
        },
        fill = new (string, float, float, float)[]
        {
            ("fruit", 269.58f, 202.2f, 1.9f), ("fruit", 220.89f, 81.53f, 1.9f), ("fruit", 225.69f, 80.08f, 1.9f), ("fruit", 221.38f, 85.53f, 1.9f), ("fruit", 236.02f, 79.03f, 1.9f), ("fruit", 271.57f, 221.14f, 1.9f), ("fruit", 231.73f, 78.27f, 1.9f), ("fruit", 154.42f, 188.36f, 1.9f),
            ("fruit", 291.5f, 171.61f, 1.9f), ("fruit", 218.43f, 78.5f, 1.9f), ("fruit", 151.64f, 98.42f, 1.9f), ("fruit", 136.99f, 159.94f, 1.9f), ("fruit", 145.33f, 176.72f, 1.9f), ("fruit", 142.46f, 171.31f, 1.9f), ("fruit", 151.1f, 94.15f, 1.9f), ("fruit", 269.03f, 97.88f, 1.9f),
            ("fruit", 144.98f, 107.99f, 1.9f), ("fruit", 139.34f, 119.05f, 1.9f), ("fruit", 216.33f, 97.71f, 1.9f), ("fruit", 241.16f, 78.09f, 1.9f), ("fruit", 149.94f, 187.53f, 1.9f), ("fruit", 273.45f, 99.11f, 1.9f), ("fruit", 152.09f, 108.12f, 1.9f), ("fruit", 265.78f, 93f, 1.9f),
            ("fruit", 143.45f, 119.01f, 1.9f), ("fruit", 297.41f, 173.63f, 1.9f), ("nets", 280.08f, 130.69f, 1.1f), ("bush", 209.19f, 170.76f, 1.1f), ("nets", 262.15f, 90.16f, 1.1f), ("nets", 287.94f, 147.88f, 1.1f), ("nets", 206.78f, 185.93f, 1.1f), ("pots", 162.25f, 146.22f, 1.1f),
            ("nets", 293.84f, 186.77f, 1.1f), ("pots", 145.53f, 159.05f, 1.1f), ("nets", 216.27f, 91.65f, 1.1f), ("tree", 295.49f, 170.19f, 1.1f), ("pots", 287.21f, 137.98f, 1.1f), ("pots", 255.73f, 223.43f, 1.1f), ("pots", 241.09f, 104.92f, 1.1f), ("pots", 136.85f, 163.3f, 1.1f),
            ("pots", 201.34f, 193.38f, 1.1f), ("pots", 215.33f, 143.33f, 1.1f), ("pots", 151.18f, 117.27f, 1.1f), ("nets", 278.91f, 111.64f, 1.1f), ("tree", 161f, 134.98f, 1.1f), ("tree", 210.94f, 83.18f, 1.1f), ("pots", 255.64f, 82.38f, 1.1f), ("bush", 203.83f, 145.87f, 1.1f),
            ("bush", 296.3f, 144.33f, 1.1f), ("nets", 213.6f, 193.69f, 1.1f), ("bush", 278.62f, 203.66f, 1.1f), ("nets", 146.12f, 122.09f, 1.1f), ("nets", 277.78f, 100.37f, 1.1f), ("pots", 200.88f, 146.67f, 1.1f), ("pots", 263.38f, 194.41f, 1.1f), ("tree", 173.63f, 170.92f, 1.1f),
            ("nets", 252.89f, 220.76f, 1.1f), ("nets", 151.07f, 137.05f, 1.1f), ("bush", 295.36f, 136.35f, 1.1f), ("tree", 253.52f, 80.42f, 1.1f), ("bush", 172.65f, 81.97f, 1.1f), ("nets", 143.76f, 152.67f, 1.1f), ("nets", 177.43f, 81.23f, 1.1f), ("nets", 231.63f, 173.7f, 1.1f),
            ("tree", 188.39f, 156.75f, 1.1f), ("tree", 274.36f, 208.04f, 1.1f), ("bush", 219.05f, 92.75f, 1.1f), ("pots", 196.85f, 87.48f, 1.1f), ("bush", 299.95f, 138.15f, 1.1f), ("bush", 147f, 114.72f, 1.1f), ("bush", 271.66f, 124.69f, 1.1f), ("tree", 274.73f, 141.17f, 1.1f),
            ("barrel", 142.51f, 136.94f, 0.75f), ("barrel", 279.72f, 106.41f, 0.75f), ("bush", 135.01f, 125.7f, 0.75f), ("barrel", 190.69f, 105.56f, 0.75f), ("bush", 272.66f, 127.59f, 0.75f), ("barrel", 142.05f, 154.32f, 0.75f), ("bush", 215.16f, 186.66f, 0.75f), ("barrel", 262.74f, 115.77f, 0.75f),
            ("barrel", 150.82f, 89.55f, 0.75f), ("logs", 166.85f, 122.68f, 0.75f), ("pots", 229.67f, 125.25f, 0.75f), ("barrel", 281.35f, 160.08f, 0.75f), ("barrel", 213.56f, 187.95f, 0.75f), ("logs", 139.29f, 169.25f, 0.75f), ("bush", 274.37f, 204.1f, 0.75f), ("logs", 142.47f, 112.44f, 0.75f),
            ("bush", 262.61f, 140.78f, 0.75f), ("barrel", 208.45f, 168.14f, 0.75f), ("pots", 287.95f, 205.42f, 0.75f), ("barrel", 161.12f, 102.39f, 0.75f), ("barrel", 276.35f, 208.52f, 0.75f), ("bush", 197.55f, 167.32f, 0.75f), ("bush", 168.19f, 168.45f, 0.75f), ("logs", 152.5f, 185.41f, 0.75f),
            ("barrel", 167.03f, 110.57f, 0.75f), ("logs", 202.4f, 79.45f, 0.75f), ("barrel", 226.18f, 167.81f, 0.75f), ("pots", 156.61f, 174.84f, 0.75f), ("pots", 206.64f, 147.44f, 0.75f), ("barrel", 147.46f, 148.13f, 0.75f), ("barrel", 261.85f, 131.19f, 0.75f), ("logs", 279.47f, 125.24f, 0.75f),
            ("bush", 287.03f, 207.24f, 0.75f), ("pots", 218.44f, 83.16f, 0.75f), ("pots", 276.95f, 153.33f, 0.75f), ("pots", 255.18f, 215.85f, 0.75f), ("pots", 164.91f, 102.17f, 0.75f), ("bush", 142.74f, 168.14f, 0.75f), ("barrel", 274.57f, 176.26f, 0.75f), ("barrel", 209.79f, 77.74f, 0.75f),
            ("bush", 263.57f, 210.26f, 0.75f), ("bush", 216.18f, 171.5f, 0.75f), ("barrel", 200.95f, 108.01f, 0.75f), ("barrel", 147.31f, 109.45f, 0.75f), ("barrel", 210.55f, 91.7f, 0.75f), ("pots", 148.8f, 128.02f, 0.75f), ("barrel", 263.41f, 204.86f, 0.75f), ("barrel", 148.03f, 179.26f, 0.75f),
            ("barrel", 246.17f, 123.67f, 0.75f), ("barrel", 186.7f, 78.3f, 0.75f), ("barrel", 260.75f, 218.34f, 0.75f), ("pots", 141.15f, 121.39f, 0.75f), ("bush", 192.23f, 148.03f, 0.75f), ("bush", 138.2f, 164.83f, 0.75f), ("barrel", 292.58f, 138f, 0.75f), ("barrel", 156.12f, 146.14f, 0.75f),
            ("bush", 206.43f, 98.88f, 0.75f), ("bush", 158.13f, 84.71f, 0.75f), ("bush", 172.06f, 117.09f, 0.75f), ("barrel", 297.15f, 168.33f, 0.75f), ("bush", 146.56f, 117.83f, 0.75f), ("barrel", 137.58f, 167.33f, 0.75f), ("pots", 292.88f, 200.88f, 0.75f), ("barrel", 224.12f, 92.48f, 0.75f),
            ("logs", 272.45f, 207.64f, 0.75f), ("logs", 296.02f, 146.56f, 0.75f), ("bush", 276.4f, 102.24f, 0.75f), ("pots", 267.25f, 131.91f, 0.75f), ("barrel", 162.58f, 101.69f, 0.75f), ("barrel", 295f, 172.43f, 0.75f), ("logs", 174.93f, 81.47f, 0.75f), ("logs", 148.6f, 92.77f, 0.75f),
            ("pots", 163.35f, 147.72f, 0.75f), ("barrel", 153.52f, 123.67f, 0.75f), ("pots", 182.73f, 79.24f, 0.75f), ("barrel", 152.43f, 115.11f, 0.75f), ("barrel", 289.36f, 138.4f, 0.75f), ("barrel", 175.4f, 132.45f, 0.75f), ("bush", 208.18f, 78.11f, 0.75f), ("barrel", 153.33f, 127.27f, 0.75f)
        },
        feats = new (string, float, float, float)[]
        {
            ("fountain", 206.4f, 163.2f, 0f), ("lantern", 211f, 161.5f, 0f), ("Well2", 197.6f, 104.6f, 0f), ("Signboard1", 288f, 153f, 90f), ("fountain", 266f, 111.4f, 0f), ("Crane2", 229f, 198.5f, 0f),
            ("Crane2", 252.4f, 185.2f, 0f), ("Cargo_group1", 217f, 198.4f, 0f), ("Cargo_group1", 200.6f, 196.2f, 0f), ("Cargo_group2", 247.6f, 178.8f, 0f), ("Fishnet1", 262f, 185.4f, 20f), ("Cart", 292f, 157.4f, 80f),
            ("Bench", 222.6f, 166.4f, 0f), ("Bench", 201f, 157.8f, 0f), ("Bench", 240f, 99f, 30f), ("Bench", 255.6f, 99f, -30f), ("well", 146.4f, 138.8f, 0f), ("Cargo_group2", 142.4f, 146.6f, 0f),
            ("Bench", 154f, 137.4f, 0f), ("Barrel2", 160.8f, 131f, 0f), ("Cart_cargo", 188.6f, 100.6f, 30f), ("Trough", 283f, 153.6f, 0f), ("Well2", 176.4f, 166f, 0f), ("Cargo_group1", 176.6f, 188.4f, 0f),
            ("Fishnet1", 156f, 185f, 60f)
        },
        folk = new (string, float, float, float)[]
        {
            ("mayor", 214.6f, 164f, 1.5f), ("lyra", 204f, 166f, 2f), ("elise", 203.4f, 136f, 2f), ("tobin", 292f, 154f, 1.5f), ("guard", 287f, 155.6f, 1f), ("cook", 258f, 184.4f, 1.5f),
            ("bram", 228f, 158.8f, 2f), ("grocer", 250.6f, 183f, 0f), ("bard", 208f, 165.6f, 1f), ("dancer", 207f, 158.6f, 2f), ("noble", 196.6f, 109f, 5f), ("mask", 177.4f, 160f, 2f),
            ("kid1", 201f, 134f, 8f), ("kid2", 207f, 142f, 8f), ("kid3", 214f, 158f, 9f), ("t1", 220.27f, 162.8f, 8f), ("t2", 212.6f, 176f, 8f), ("t3", 209.27f, 149.35f, 8f),
            ("t4", 188f, 126f, 9f), ("t5", 184f, 98f, 9f), ("t6", 253.2f, 182.6f, 8f), ("t7", 267f, 176f, 9f), ("t8", 264f, 155f, 9f), ("t9", 232f, 107f, 9f),
            ("t10", 177.6f, 164f, 8f), ("t12", 212f, 190f, 4f), ("t13", 247.87f, 182.95f, 0f), ("t14", 254.48f, 181.69f, 5f), ("t15", 262f, 181f, 5f), ("t16", 249f, 185f, 5f),
            ("t17", 215.28f, 158.25f, 2f), ("t18", 206.4f, 166f, 0f), ("t19", 208.88f, 166.69f, 0f), ("t20", 280f, 156f, 6f), ("t21", 272f, 157.4f, 6f), ("t22", 216f, 164f, 1.5f),
            ("t23", 197.9f, 99.8f, 4f), ("t24", 200.6f, 130f, 2f), ("t25", 266f, 181f, 3f), ("kid4", 256f, 184f, 7f), ("kid5", 211f, 182f, 6f), ("@town1", 153f, 120f, 0f),
            ("@town2", 228f, 117.6f, 0f), ("@town3", 268f, 196f, 0f), ("@town4", 178f, 182f, 0f), ("@town5", 262f, 216.4f, 0f), ("@town6", 262f, 128.6f, 0f), ("@net", 157f, 181.4f, 0f),
            ("@square", 207.5f, 159.91f, 0f), ("@start", 209f, 193f, 0f), ("@cat1", 201f, 162.6f, 0f), ("@cat2", 255.81f, 181.17f, 0f), ("@cat3", 199.08f, 194.55f, 0f), ("@dog1", 214.9f, 160.4f, 0f),
            ("@dog2", 200.8f, 131f, 0f), ("@hen1", 270f, 184f, 0f), ("@hen2", 269f, 178.6f, 0f), ("@hen3", 261.81f, 127.17f, 0f)
        },
        lamps = P(290.74f, 158.3f, 280.41f, 154.16f, 270.1f, 158.6f, 260.14f, 155.94f, 251.37f, 152.92f, 202.46f, 131.21f, 204.61f, 140.25f, 207.99f, 148.86f, 214.44f, 168.72f, 210.74f, 178.28f, 212.26f, 188.72f, 231.08f, 179.57f, 221.44f, 178.67f, 192.08f, 158.35f, 195.07f, 167.79f, 235.65f, 154.1f, 233.15f, 164.1f, 235.65f, 189.1f, 231.6f, 199.35f, 221.6f, 195.45f, 211.6f, 199.35f, 201.6f, 195.45f, 196.85f, 185.5f, 194f, 175.35f, 184.85f, 165.5f, 184.85f, 155.5f, 220.65f, 140f, 215.9f, 133.25f, 212.85f, 126.3f, 195.3f, 124.85f, 176.4f, 187.47f, 179.73f, 177.34f, 175.75f, 164.41f, 177.05f, 145.09f, 182.26f, 135.81f, 185.82f, 128.53f, 189.37f, 118.67f, 193.62f, 111.34f, 191.14f, 135.13f, 167.9f, 167.12f, 158.54f, 168.37f, 148.88f, 170.64f, 170.96f, 182.22f, 160.87f, 179.74f, 170.89f, 140.47f, 172.33f, 130.44f, 171.6f, 119.33f, 181.46f, 117.67f, 163.11f, 118.28f, 159.43f, 137.51f, 191.59f, 102.59f, 182.46f, 99.81f, 172.9f, 94.93f, 163.69f, 92.47f, 199.11f, 101.17f, 203.5f, 92.53f, 193.6f, 94.75f, 187.21f, 88.72f, 178.13f, 86.04f, 167.89f, 84.15f, 205.02f, 115.51f, 214.95f, 118.38f, 224.95f, 118.72f, 231.26f, 124.14f, 240.62f, 125.47f, 247.38f, 131.56f, 247.44f, 141.56f, 216.43f, 100.39f, 224f, 108.3f, 234.49f, 106.05f, 251.67f, 106.99f, 261.84f, 109.7f, 268f, 117.78f, 277.19f, 124.11f, 275.18f, 134.65f, 281.28f, 143.55f, 253.42f, 115.04f, 258.97f, 123.45f, 265.5f, 127.83f, 267.22f, 103.52f, 231.55f, 98.5f, 236.4f, 86.72f, 263.77f, 163.79f, 264.56f, 174.34f, 265.9f, 184.11f, 266.43f, 193.26f, 273.5f, 182.45f, 284.71f, 163.34f, 284.19f, 173.49f, 287.29f, 183.38f, 284.9f, 193.44f, 287.26f, 204.13f, 279.73f, 209.41f, 270.19f, 213.46f, 261.96f, 138.34f), stalls = P(203f, 161f, 218f, 160.4f, 219.4f, 164.6f, 229f, 161f, 228.4f, 165f, 251f, 181f, 255.4f, 179.4f, 259.6f, 182f, 266.4f, 184.4f, 195.6f, 99.4f)
    };

    static readonly Layout Apple = new Layout
    {
        name = "Applewick", look = "Farm", open = -1, wall = P(104f, 187.5f, 120f, 187.5f, 134f, 191f, 147f, 198f, 157f, 209f, 163f, 223f, 164f, 238f, 160f, 253f, 151f, 267f, 138f, 278f, 120f, 285f, 104f, 285f, 88f, 279f, 75f, 270f, 66f, 257f, 61f, 242f, 61f, 227f, 66f, 215.5f, 77f, 207.5f, 84f, 196f, 94f, 189.5f), towers = new[] { 2, 4, 6, 8, 12, 14, 16, 18, 20 },
        ways = { (new Vector2(112f, 187.5f), new Vector2(0, -1), "Valley Road") }, holes = { new Vector2(112f, 285f) },
        streets = new[]
        {
            new Street(5f, false, P(112f, 292f, 112f, 277f, 117f, 270f, 121.6f, 261f, 122.4f, 250f, 119.4f, 238f, 115.8f, 224f, 113f, 212.5f, 112f, 204f, 112f, 181f)),
            new Street(4f, false, P(112f, 276.5f, 103f, 273.5f, 94.5f, 268f, 90.4f, 260f, 92f, 249f, 98f, 236f, 104.4f, 222f, 112.8f, 212.8f)),
            new Street(3.4f, true, P(113f, 213.6f, 102f, 213.2f, 92f, 212.4f, 83f, 215.4f, 74.6f, 222f, 69.8f, 232f, 69.6f, 244f, 73.8f, 256f, 82.4f, 265.5f, 94f, 268.6f)),
            new Street(3.4f, true, P(113f, 212.6f, 126f, 211.4f, 138f, 212f, 148f, 217f, 154.6f, 227f, 156.2f, 240f, 152.4f, 253f, 143f, 264f, 130f, 271.6f, 113f, 276.6f)),
            new Street(3.6f, false, P(97.4f, 237.6f, 84f, 240f, 69.6f, 238.4f)),
            new Street(3.8f, false, P(119.8f, 240f, 131f, 239f, 144f, 236f, 156f, 234.6f)),
            new Street(3.2f, true, P(122.2f, 255f, 135f, 256.4f, 150.6f, 256f))
        },
        squares = new Vector2[][] { P(132.6f, 231.6f, 144.6f, 229.6f, 146f, 239.8f, 134f, 242f) }, greens = new Vector2[][] { P(109f, 217.4f, 111.4f, 217.8f, 116.6f, 238.6f, 119.2f, 250.4f, 118.4f, 260.4f, 114f, 268f, 107f, 271f, 97.4f, 266.4f, 93.8f, 259.6f, 95.4f, 249.6f, 101.2f, 237f) },
        yards = new Raised[] { new Raised(1.8f, new Vector2(97.6f, 210.4f), P(94f, 210.4f, 108.6f, 210.4f, 108.6f, 191f, 99f, 191f, 94f, 194.6f)) },
        // x, z, turn, width, depth, floors, door in the long side, what it is
        lots = new[]
        {
            new Lot(103f, 198.6f, 0f, 8, 10, 2, false, "church"), new Lot(103f, 206.4f, 0f, 4, 4, 4, false, "tower"), new Lot(120.6f, 204f, 0f, 8, 8, 2, false, "inn"), new Lot(131f, 204.6f, -90f, 6, 10, 2, true, "hall"),
            new Lot(151.4f, 211.4f, 0f, 4, 4, 3, false, "mill"), new Lot(95.5f, 273.68f, -122.9f, 4, 8, 2, true, ""), new Lot(87.02f, 261.97f, 109.9f, 4, 4, 1, false, ""), new Lot(86.86f, 255.54f, -8.3f, 4, 8, 2, true, ""),
            new Lot(88.08f, 248.94f, -13.6f, 4, 6, 1, true, ""), new Lot(89.61f, 244.11f, 65.2f, 4, 4, 2, false, ""), new Lot(93.03f, 232.05f, 65.4f, 6, 8, 1, false, ""), new Lot(95.11f, 227.81f, 65.4f, 4, 8, 2, false, ""),
            new Lot(96.82f, 224.41f, 65.4f, 4, 8, 1, false, ""), new Lot(123f, 268.16f, 152.9f, 4, 6, 2, true, ""), new Lot(127.2f, 263.4f, -108.3f, 6, 8, 1, false, ""), new Lot(127.68f, 250.68f, -88.3f, 6, 6, 2, false, ""),
            new Lot(127.89f, 245.2f, -76f, 4, 8, 1, false, ""), new Lot(123.52f, 234.82f, -165.6f, 4, 6, 2, true, ""), new Lot(124.02f, 229.82f, -75.6f, 4, 8, 1, false, ""), new Lot(121.6f, 223.68f, -165.9f, 6, 10, 2, true, ""),
            new Lot(118.89f, 216.67f, -166.3f, 4, 6, 1, true, ""), new Lot(88.43f, 208.8f, -76f, 6, 10, 2, true, ""), new Lot(79.93f, 212.11f, -59f, 6, 8, 1, true, ""), new Lot(74.96f, 215.41f, 38.2f, 4, 6, 2, false, ""),
            new Lot(87.63f, 235.48f, 10.2f, 4, 4, 1, false, ""), new Lot(82.62f, 234.88f, -2.4f, 6, 6, 2, false, ""), new Lot(76.73f, 235.23f, -96.3f, 4, 6, 1, true, ""), new Lot(84.27f, 243.73f, -87.7f, 4, 6, 2, true, ""),
            new Lot(78.27f, 244.3f, -6.3f, 6, 6, 1, false, ""), new Lot(73.67f, 242.94f, -6.3f, 4, 4, 2, false, ""), new Lot(148.87f, 240.49f, 6.7f, 6, 6, 1, false, ""), new Lot(128.71f, 235.18f, -83.4f, 4, 6, 2, true, ""),
            new Lot(148.48f, 231.36f, -83.3f, 4, 8, 1, true, ""), new Lot(131.98f, 259.73f, -6.2f, 4, 4, 1, false, ""), new Lot(138.99f, 259.96f, -88.5f, 4, 8, 1, true, ""), new Lot(134.57f, 251.32f, -93.1f, 6, 8, 2, true, ""),
            new Lot(141.28f, 251.55f, 1.5f, 6, 6, 1, false, ""), new Lot(146f, 251.58f, 1.5f, 4, 6, 2, false, ""), new Lot(146.19f, 210.77f, -26.6f, 4, 6, 1, false, "barn"), new Lot(152.94f, 217.37f, -145.8f, 4, 8, 1, true, "barn"),
            new Lot(156.65f, 222.83f, -147f, 4, 6, 1, true, "barn"), new Lot(158.66f, 228.92f, -172.6f, 4, 6, 1, true, "barn"), new Lot(159.44f, 235.54f, -173f, 4, 6, 1, true, "barn"), new Lot(159.87f, 240.67f, -96.6f, 4, 4, 1, false, "barn"),
            new Lot(158.78f, 245.6f, 163.7f, 4, 6, 1, true, "barn"), new Lot(157.07f, 250.97f, 163.7f, 4, 6, 1, true, "barn"), new Lot(154.16f, 256.5f, -37.2f, 4, 6, 1, true, "barn"), new Lot(150.63f, 261.01f, -40.5f, 4, 6, 1, true, "barn"),
            new Lot(146.87f, 265.33f, -43.5f, 4, 6, 1, true, "barn"), new Lot(142.03f, 269.14f, -59.7f, 4, 6, 1, true, "barn"), new Lot(137.52f, 272.6f, 30.3f, 6, 6, 1, false, "barn"), new Lot(132.01f, 274.69f, -65.2f, 4, 6, 1, true, "barn"),
            new Lot(126.74f, 277.66f, 16.4f, 6, 6, 1, false, "barn"), new Lot(71.09f, 220.86f, -33.3f, 4, 6, 1, true, "barn"), new Lot(67.67f, 225.71f, 64.4f, 6, 6, 1, false, "barn"), new Lot(66.15f, 234.22f, -4f, 4, 8, 1, true, "barn"),
            new Lot(65.76f, 240.85f, -1f, 4, 6, 1, true, "barn"), new Lot(66.74f, 246.96f, 17.3f, 4, 6, 1, true, "barn"), new Lot(68.75f, 253.26f, 19.3f, 4, 8, 1, true, "barn"), new Lot(72.59f, 260.35f, -140.4f, 4, 8, 1, true, "barn"),
            new Lot(78.08f, 266.31f, -137.2f, 4, 6, 1, true, "barn"), new Lot(143.16f, 218.88f, -116.6f, 4, 6, 2, true, ""), new Lot(147.44f, 224.94f, -146.6f, 6, 8, 1, true, ""), new Lot(150.29f, 246.44f, -16.3f, 4, 6, 2, true, ""),
            new Lot(134.48f, 264.43f, 30.3f, 4, 4, 1, false, ""), new Lot(80.47f, 223.54f, -49.8f, 6, 8, 2, true, ""), new Lot(75.65f, 228.8f, 154.4f, 4, 6, 1, true, ""), new Lot(76.08f, 250.31f, -160.7f, 4, 6, 2, true, ""),
            new Lot(79.53f, 256.45f, -137.8f, 4, 8, 1, true, ""), new Lot(121.01f, 279.17f, 16.4f, 6, 6, 1, false, ""), new Lot(84.43f, 270.15f, -105.5f, 4, 8, 1, true, ""), new Lot(89.71f, 272.31f, -15f, 4, 6, 1, false, ""),
            new Lot(117.57f, 192.38f, -81.5f, 4, 6, 1, true, ""), new Lot(140.96f, 202.67f, -3.3f, 4, 4, 1, false, ""), new Lot(92.61f, 216.43f, 7.6f, 4, 4, 1, false, ""), new Lot(106.2f, 281.87f, -2.6f, 4, 4, 1, false, ""),
            new Lot(98.61f, 216.7f, 1.2f, 4, 4, 1, false, ""), new Lot(140.55f, 208.17f, -9f, 4, 4, 1, false, ""), new Lot(123.06f, 196.54f, -3.2f, 4, 4, 1, false, "")
        },
        // x, z, turn, width, depth, what it is used for
        crofts = new Croft[]
        {
            new Croft(93.78f, 277.44f, 147.1f, 6.01f, 3.6f, "veg"), new Croft(83.23f, 253.5f, 81.7f, 4.21f, 3.2f, "orchard"), new Croft(83.77f, 248.51f, 76.4f, 4.17f, 4f, "veg"), new Croft(86.18f, 228.91f, 65.4f, 5.37f, 6.8f, "veg"), new Croft(88.44f, 224.76f, 65.4f, 3.53f, 6.4f, "paddock"),
            new Croft(88.33f, 220.53f, 65.4f, 3.53f, 10.4f, "veg"), new Croft(126.34f, 268.86f, -117.1f, 3.57f, 2f, "veg"), new Croft(137.6f, 243.08f, -76f, 2.93f, 11.6f, "paddock"), new Croft(134.22f, 227.2f, -75.6f, 3.53f, 12.8f, "orchard"), new Croft(130.34f, 221.48f, -75.9f, 8.45f, 11.6f, "veg"),
            new Croft(123.64f, 215.51f, -76.3f, 3.57f, 5.2f, "veg"), new Croft(86.98f, 202.97f, 14f, 9.05f, 5.6f, "veg"), new Croft(78.29f, 232.09f, -6.3f, 2.97f, 2f, "veg"), new Croft(129.53f, 231.77f, 6.6f, 2.97f, 2f, "orchard"), new Croft(135.4f, 247.15f, -3.1f, 6.01f, 2f, "paddock"),
            new Croft(141.15f, 246.54f, 1.5f, 5.37f, 3.6f, "orchard"), new Croft(145.86f, 246.17f, 1.5f, 2.93f, 4.4f, "veg"), new Croft(148.43f, 206.29f, -26.6f, 3.53f, 3.6f, "veg"), new Croft(156.16f, 215.54f, -55.8f, 6.61f, 2.8f, "orchard"), new Croft(159.41f, 221.04f, -57f, 5.37f, 2f, "paddock"),
            new Croft(134.48f, 277.17f, -155.2f, 2.97f, 2f, "veg"), new Croft(68.01f, 218.83f, 56.7f, 5.37f, 2.8f, "veg"), new Croft(140.79f, 222.27f, 153.4f, 4.17f, 3.6f, "veg"), new Croft(143.76f, 227.37f, 123.4f, 4.21f, 2.4f, "orchard"), new Croft(79.38f, 249.79f, -70.7f, 4.17f, 2f, "paddock")
        },
        fill = new (string, float, float, float)[]
        {
            ("fruit", 99.56f, 220.94f, 1.9f), ("fruit", 128.15f, 194.78f, 1.9f), ("fruit", 147.3f, 201.9f, 1.9f), ("fruit", 138.78f, 216.99f, 1.9f), ("fruit", 86.71f, 197.47f, 1.9f), ("fruit", 97.84f, 280.38f, 1.9f), ("fruit", 122.1f, 190.8f, 1.9f), ("fruit", 134.33f, 198.08f, 1.9f),
            ("fruit", 140.73f, 198.77f, 1.9f), ("fruit", 102.35f, 280.98f, 1.9f), ("fruit", 116.41f, 281.63f, 1.9f), ("fruit", 118.18f, 198.32f, 1.9f), ("fruit", 132.18f, 194.06f, 1.9f), ("fruit", 128.13f, 199.74f, 1.9f), ("fruit", 128.82f, 215.24f, 1.9f), ("fruit", 80.65f, 205.86f, 1.9f),
            ("fruit", 144.68f, 205f, 1.9f), ("fruit", 102.62f, 217.97f, 1.9f), ("fruit", 152.3f, 207.26f, 1.9f), ("bush", 136.58f, 208.72f, 1.2f), ("tree", 107.96f, 278.75f, 1.2f), ("bush", 91.96f, 195.19f, 1.2f), ("bush", 137.22f, 202.6f, 1.2f), ("hay", 137.62f, 198.38f, 1.2f),
            ("hay", 85.26f, 274.18f, 1.2f), ("hay", 100.26f, 276.86f, 1.2f), ("coop", 143.92f, 208.44f, 1.2f), ("bush", 137.29f, 205.24f, 1.2f), ("tree", 92.19f, 198.08f, 1.2f), ("coop", 128.57f, 258.63f, 1.2f), ("hay", 62.88f, 235.11f, 1.2f), ("hay", 63.66f, 229.14f, 1.2f),
            ("coop", 103.29f, 277.66f, 1.2f), ("tree", 127.41f, 191.24f, 1.2f), ("tree", 80.15f, 229.83f, 1.2f), ("tree", 95.47f, 220.28f, 1.2f), ("bush", 144.68f, 242f, 1.2f), ("hay", 131.98f, 200.54f, 1.2f), ("bush", 140.42f, 228.92f, 1.2f), ("hay", 110.68f, 271.91f, 1.2f),
            ("coop", 143.74f, 199.94f, 1.2f), ("bush", 83.37f, 260.15f, 1.2f), ("tree", 131.89f, 208.57f, 1.2f), ("bush", 149.82f, 251.2f, 1.2f), ("hay", 152.73f, 238.15f, 1.2f), ("bush", 89.27f, 195.21f, 1.2f), ("coop", 106.73f, 189.45f, 1.2f), ("coop", 88.82f, 217.21f, 1.2f),
            ("hay", 95.35f, 191.52f, 1.2f), ("coop", 154.69f, 209.52f, 1.2f), ("tree", 115.91f, 189.25f, 1.2f), ("tree", 133.33f, 215.04f, 1.2f), ("bush", 148.12f, 213.77f, 1.2f), ("hay", 65.29f, 222.14f, 0.75f), ("bush", 126.11f, 242.25f, 0.75f), ("barrel", 105.28f, 216.43f, 0.75f),
            ("barrel", 138.54f, 200.27f, 0.75f), ("barrel", 115.4f, 278.98f, 0.75f), ("hay", 138.75f, 219.96f, 0.75f), ("hay", 73.98f, 265.16f, 0.75f), ("hay", 131.54f, 246.98f, 0.75f), ("barrel", 161.95f, 230.15f, 0.75f), ("bush", 130.71f, 198.38f, 0.75f), ("barrel", 126.13f, 232.85f, 0.75f),
            ("hay", 72.92f, 245.55f, 0.75f), ("logs", 119.02f, 209.34f, 0.75f), ("logs", 143.65f, 202.35f, 0.75f), ("hay", 120.41f, 196.05f, 0.75f), ("barrel", 82.07f, 272.53f, 0.75f), ("hay", 78.57f, 208.59f, 0.75f), ("logs", 89.55f, 197.71f, 0.75f), ("hay", 63.22f, 231.05f, 0.75f),
            ("hay", 67.74f, 229.65f, 0.75f), ("bush", 72.8f, 234.82f, 0.75f), ("barrel", 118.2f, 189.52f, 0.75f), ("hay", 146.96f, 219.93f, 0.75f), ("logs", 65.63f, 229.32f, 0.75f), ("logs", 104.48f, 189.1f, 0.75f), ("bush", 137.28f, 194.42f, 0.75f), ("hay", 116.76f, 208.59f, 0.75f),
            ("hay", 71.01f, 214.45f, 0.75f), ("logs", 136.94f, 229.32f, 0.75f), ("bush", 125.62f, 201.49f, 0.75f), ("bush", 151.84f, 227.52f, 0.75f), ("hay", 125.09f, 204.88f, 0.75f), ("bush", 83.55f, 272.88f, 0.75f), ("bush", 63.34f, 232.99f, 0.75f), ("logs", 92.51f, 219.31f, 0.75f),
            ("bush", 63.12f, 241.77f, 0.75f), ("bush", 63.21f, 238.53f, 0.75f), ("barrel", 90.18f, 234.91f, 0.75f), ("barrel", 80.82f, 252.61f, 0.75f), ("hay", 84.04f, 263.38f, 0.75f), ("hay", 115.99f, 202.07f, 0.75f), ("bush", 75.86f, 268.57f, 0.75f), ("bush", 130.13f, 268.13f, 0.75f),
            ("barrel", 132.51f, 241.91f, 0.75f), ("hay", 143.84f, 271.12f, 0.75f), ("bush", 140.23f, 205.36f, 0.75f), ("logs", 101.87f, 189.53f, 0.75f), ("hay", 117.22f, 195.17f, 0.75f), ("logs", 162.25f, 234.41f, 0.75f), ("bush", 160.24f, 224.91f, 0.75f), ("bush", 124.98f, 199.92f, 0.75f),
            ("bush", 132.02f, 230.36f, 0.75f), ("barrel", 148.95f, 253.12f, 0.75f), ("barrel", 142.84f, 210.46f, 0.75f), ("logs", 161.58f, 227.32f, 0.75f), ("bush", 91.65f, 192.84f, 0.75f), ("barrel", 136.71f, 214.53f, 0.75f), ("barrel", 125.04f, 191.33f, 0.75f), ("logs", 120.77f, 271.5f, 0.75f),
            ("barrel", 115.59f, 204.59f, 0.75f)
        },
        feats = new (string, float, float, float)[]
        {
            ("appletree", 107.4f, 247f, 0f), ("well", 110.8f, 227.4f, 0f), ("fountain", 139.4f, 235.6f, 0f), ("Signboard1", 116.6f, 277.6f, 180f), ("Bench", 103.4f, 252f, 60f), ("Bench", 112f, 241.6f, -70f),
            ("Bench", 110f, 233.6f, 90f), ("Cart", 98.4f, 260.6f, 40f), ("Trough", 113.6f, 221.4f, 20f), ("Cargo_group1", 134.6f, 239.6f, 20f)
        },
        folk = new (string, float, float, float)[]
        {
            ("alder", 108f, 254f, 2f), ("miller", 148.03f, 218.64f, 2f), ("weaver", 95.6f, 243f, 1f), ("appleboy", 104.6f, 259f, 6f), ("applegirl", 110f, 257f, 6f), ("oldapple", 112.4f, 247.6f, 0f),
            ("cartman", 96.6f, 264f, 1f), ("gardener", 117f, 228f, 1f), ("v1", 103f, 227f, 3f), ("v2", 119f, 264.8f, 2f), ("v3", 86f, 215f, 3f), ("v4", 113.6f, 274f, 2f),
            ("v5", 70.4f, 246f, 3f), ("v6", 137.6f, 239.8f, 3f)
        },
        lamps = P(109.75f, 279f, 118.48f, 271.8f, 119.27f, 260.61f, 120.03f, 251.57f, 118.21f, 242.53f, 120.11f, 231.73f, 113.27f, 223.14f, 115.11f, 211.14f, 109.75f, 201.46f, 104.49f, 272.15f, 96.38f, 267.13f, 92f, 259.29f, 93.56f, 250.46f, 94.09f, 240.29f, 101.45f, 232.67f, 102.42f, 222.12f, 107.45f, 214.85f, 97.64f, 211.4f, 88.23f, 215.19f, 78.19f, 217.33f, 74.05f, 226.5f, 71.2f, 235.22f, 71.86f, 246.07f, 74.93f, 255.08f, 81.58f, 262.43f, 122.82f, 210.24f, 132.86f, 213.19f, 143.06f, 212.91f, 148.86f, 220.93f, 153.38f, 228.93f, 154.6f, 238.86f, 155.16f, 248.73f, 150.17f, 257.84f, 143.17f, 265.58f, 133.07f, 268.13f, 86.35f, 241.15f, 125.13f, 237.87f, 135.52f, 239.65f, 144.72f, 234.26f, 126.03f, 256.78f, 136.09f, 255.02f), stalls = P(114f, 261.6f, 110.8f, 265.6f, 105.6f, 267.2f, 101.2f, 264.6f, 115f, 255.4f, 136.6f, 232.6f, 142.6f, 238.4f)
    };

    static readonly Layout Cove = new Layout
    {
        name = "Saltcove", look = "Coast", open = 19, wall = P(142f, 200.6f, 142f, 189f, 137f, 180f, 127f, 175f, 116f, 173.5f, 96f, 173.5f, 83f, 175.5f, 72f, 182f, 64f, 192f, 60f, 205f, 60f, 220f, 63f, 235f, 70f, 247f, 81f, 256.5f, 96f, 262f, 118f, 262f, 131f, 259f, 139f, 251f, 142f, 240f, 142f, 226f), towers = new[] { 0, 2, 4, 6, 8, 10, 12, 14, 15, 17, 19 },
        ways = { (new Vector2(106f, 173.5f), new Vector2(0, -1), "Coast Road"), (new Vector2(106f, 262f), new Vector2(0, 1), "South Beach") }, holes = {  },
        streets = new[]
        {
            new Street(5f, false, P(106f, 167f, 106f, 181f, 103.4f, 189f, 103.6f, 199f, 105.6f, 210f, 106f, 228f, 106f, 268f)),
            new Street(3.4f, false, P(104f, 188f, 115f, 187f, 127f, 187.6f, 137f, 191f, 138.6f, 199f)),
            new Street(3.4f, false, P(103.6f, 188.6f, 92f, 189.4f, 80f, 193.2f, 71.4f, 201.4f, 67f, 212f, 67.2f, 226f, 71.8f, 239f, 81.4f, 248.4f, 93f, 252.8f, 106f, 253.4f)),
            new Street(3.2f, false, P(101.6f, 206f, 90f, 205.6f, 79f, 208f, 67.6f, 210.6f)),
            new Street(3.2f, false, P(101.6f, 223f, 91f, 222f, 80f, 224.4f, 67.4f, 227.6f)),
            new Street(3.2f, false, P(106f, 239f, 95f, 238f, 84f, 238.6f, 71.8f, 239f)),
            new Street(3.4f, false, P(106f, 239.4f, 121f, 240f, 136f, 239.4f)),
            new Street(3.4f, false, P(106f, 253.4f, 119f, 253.4f, 129.4f, 250f, 135.4f, 241.6f, 136.4f, 227f))
        },
        squares = new Vector2[][] { P(100.8f, 198.5f, 142f, 198.5f, 142f, 204f, 115f, 204f, 115f, 222f, 142f, 222f, 142f, 228f, 115f, 228f, 100.8f, 228f), P(80.6f, 219.6f, 91.4f, 218.6f, 91.8f, 226.4f, 81f, 228f) }, greens = new Vector2[][] {  },
        yards = new Raised[] { new Raised(2f, new Vector2(86.2f, 189.1f), P(78.4f, 190.8f, 96f, 186.9f, 96f, 177.6f, 84.4f, 178f, 78.4f, 181.6f)) },
        basin = P(115f, 204f, 143f, 204f, 143f, 222f, 115f, 222f), channel = P(144f, 206f, 196f, 200f, 196f, 227f, 144f, 220f),
        // x, z, turn, width, depth, floors, door in the long side, what it is
        lots = new[]
        {
            new Lot(87.8f, 182.2f, -90f, 6, 10, 2, true, "church"), new Lot(94f, 182.6f, 0f, 4, 4, 4, false, "tower"), new Lot(108.44f, 194.5f, -0f, 4, 8, 1, false, "wharf"), new Lot(112.24f, 194.47f, -0f, 4, 8, 2, false, "wharf"),
            new Lot(116.96f, 194.47f, -0f, 6, 8, 3, false, "inn"), new Lot(121.68f, 194.51f, -0f, 4, 8, 2, false, "wharf"), new Lot(125.48f, 194.46f, -0f, 4, 8, 1, false, "wharf"), new Lot(130.2f, 195.41f, -0f, 6, 6, 2, false, "wharf"),
            new Lot(112.15f, 183.6f, -85.9f, 4, 8, 1, true, ""), new Lot(119.9f, 182.27f, -92.9f, 6, 8, 2, true, ""), new Lot(126.53f, 183.88f, -97.8f, 4, 6, 1, true, ""), new Lot(132.65f, 184.41f, -18.8f, 6, 6, 2, false, ""),
            new Lot(101.21f, 177.36f, 0f, 4, 6, 1, true, ""), new Lot(100.42f, 183.44f, -18f, 4, 6, 2, true, ""), new Lot(110.58f, 177.36f, -180f, 4, 6, 1, true, ""), new Lot(114.76f, 231.06f, -0f, 6, 6, 2, false, ""),
            new Lot(122.24f, 231.09f, -90f, 6, 10, 1, true, ""), new Lot(129.72f, 230.23f, -90f, 4, 6, 2, true, ""), new Lot(97.06f, 201.97f, -92f, 4, 8, 1, true, ""), new Lot(90.26f, 201.08f, 3.6f, 6, 6, 2, false, ""),
            new Lot(83.35f, 202.12f, -77.7f, 6, 8, 1, true, ""), new Lot(76.24f, 204.68f, -77.3f, 4, 8, 2, true, ""), new Lot(97.69f, 210.41f, -2f, 6, 6, 1, false, ""), new Lot(92.97f, 210.33f, -2f, 4, 6, 2, false, ""),
            new Lot(87.63f, 209.9f, -77.7f, 4, 6, 1, true, ""), new Lot(81.22f, 211.27f, -77.5f, 4, 8, 2, true, ""), new Lot(74.89f, 212.99f, -77.2f, 4, 6, 1, true, ""), new Lot(97.8f, 219f, -95.4f, 4, 6, 2, true, ""),
            new Lot(77.43f, 221.1f, -76.1f, 4, 6, 1, true, ""), new Lot(71.98f, 222.62f, -75.7f, 4, 6, 2, true, ""), new Lot(96.57f, 226.49f, -95.4f, 4, 8, 1, true, ""), new Lot(77.63f, 229.96f, -75.8f, 6, 8, 2, true, ""),
            new Lot(100.6f, 234.79f, -95.2f, 4, 6, 1, true, ""), new Lot(94.82f, 234.58f, -90.7f, 4, 6, 2, true, ""), new Lot(89.07f, 234.66f, -86.9f, 4, 6, 1, true, ""), new Lot(82.54f, 234.84f, -87.7f, 4, 8, 2, true, ""),
            new Lot(99.79f, 242.39f, -95.2f, 4, 8, 1, true, ""), new Lot(94.03f, 242.69f, 1.2f, 4, 6, 2, false, ""), new Lot(88.95f, 241.94f, -86.9f, 4, 6, 1, true, ""), new Lot(83.31f, 242.54f, -87.7f, 4, 6, 2, true, ""),
            new Lot(112.49f, 244.4f, -92.3f, 6, 8, 1, true, ""), new Lot(120.99f, 244.69f, -90f, 6, 10, 2, true, ""), new Lot(127.62f, 243.51f, 2.3f, 4, 4, 1, false, ""), new Lot(112.42f, 235.92f, -92.3f, 4, 8, 2, true, ""),
            new Lot(119.9f, 235.93f, -90.9f, 4, 6, 1, true, ""), new Lot(126.74f, 235.79f, -87.7f, 4, 8, 2, true, ""), new Lot(101.47f, 247.56f, 0f, 4, 6, 1, true, ""), new Lot(111.69f, 249.44f, -90f, 4, 6, 2, false, ""),
            new Lot(73.84f, 192.21f, -46.4f, 6, 8, 1, true, ""), new Lot(69.78f, 197.62f, -42.8f, 4, 6, 2, true, ""), new Lot(66.23f, 203.79f, -22.5f, 4, 6, 1, true, ""), new Lot(64.18f, 209.13f, -19.5f, 4, 6, 2, true, ""),
            new Lot(63.19f, 217.01f, 0.8f, 4, 8, 1, true, ""), new Lot(65.83f, 233.69f, 109.5f, 4, 4, 2, false, ""), new Lot(73.72f, 246.29f, -134.4f, 4, 6, 1, true, ""), new Lot(78.05f, 250.09f, -129.9f, 4, 6, 2, true, ""),
            new Lot(84.15f, 253.75f, -110.8f, 4, 8, 1, true, ""), new Lot(90.49f, 255.84f, -107.2f, 4, 6, 2, true, ""), new Lot(113.16f, 258.13f, -0f, 6, 6, 1, false, ""), new Lot(117.95f, 257.34f, 2.1f, 4, 4, 2, false, ""),
            new Lot(123.04f, 256.07f, -71.9f, 4, 6, 1, true, ""), new Lot(128.41f, 254.28f, -71.2f, 4, 6, 2, true, ""), new Lot(133.65f, 250.4f, -36.6f, 4, 6, 1, true, ""), new Lot(93.51f, 194.34f, 9.2f, 6, 6, 2, false, ""),
            new Lot(87.39f, 194.77f, -72.4f, 4, 6, 1, true, ""), new Lot(82.79f, 196.44f, 23.3f, 4, 4, 2, false, ""), new Lot(71.7f, 217.34f, -89.2f, 4, 6, 1, false, ""), new Lot(88.36f, 246.82f, -110.8f, 4, 6, 2, true, ""),
            new Lot(93.03f, 248.49f, -16.9f, 4, 4, 1, false, ""), new Lot(116.64f, 249.66f, -0f, 4, 4, 2, false, ""), new Lot(97.58f, 257.37f, 9.7f, 4, 4, 2, false, ""), new Lot(82.99f, 216.19f, 12.9f, 4, 4, 2, false, ""),
            new Lot(88f, 229.78f, 10f, 4, 4, 2, false, ""), new Lot(89.12f, 216.06f, 6.1f, 4, 4, 1, false, "")
        },
        // x, z, turn, width, depth, what it is used for
        crofts = new Croft[]
        {
            new Croft(120.14f, 177.47f, -2.9f, 7.21f, 3.2f, "yard"), new Croft(127.14f, 179.43f, -7.8f, 5.37f, 4.4f, "yard"), new Croft(97.72f, 177.36f, 90f, 5.37f, 2.4f, "yard"), new Croft(114.47f, 177.36f, -90f, 5.37f, 3.2f, "veg"), new Croft(97.17f, 198.68f, -2f, 7.21f, 2f, "orchard"),
            new Croft(76.98f, 201.14f, 12.7f, 4.21f, 2f, "veg"), new Croft(97.53f, 215.02f, 178f, 5.37f, 2.8f, "yard"), new Croft(93.07f, 216.15f, 178f, 2.93f, 5.2f, "veg"), new Croft(77.01f, 216.91f, -167.2f, 2.97f, 4f, "yard"), new Croft(96.2f, 230.36f, 174.6f, 7.21f, 3.2f, "veg"),
            new Croft(127.45f, 246.81f, -177.7f, 2.93f, 2f, "orchard"), new Croft(70.52f, 188.73f, 43.6f, 7.21f, 3.2f, "veg"), new Croft(66.93f, 194.98f, 47.2f, 5.37f, 3.2f, "orchard"), new Croft(63.19f, 202.53f, 67.5f, 5.37f, 2f, "nets")
        },
        fill = new (string, float, float, float)[]
        {
            ("fruit", 97.39f, 248.82f, 1.9f), ("fruit", 137.67f, 245.88f, 1.9f), ("fruit", 139.84f, 232.5f, 1.9f), ("fruit", 64.17f, 229.04f, 1.9f), ("fruit", 101.5f, 257.8f, 1.9f), ("fruit", 137.26f, 186.47f, 1.9f), ("fruit", 63.23f, 223.39f, 1.9f), ("fruit", 98.91f, 195.13f, 1.9f),
            ("fruit", 74.43f, 183.9f, 1.9f), ("fruit", 139.39f, 240.95f, 1.9f), ("fruit", 70.12f, 242.76f, 1.9f), ("tree", 71.61f, 229.45f, 1.1f), ("tree", 122.91f, 249.08f, 1.1f), ("pots", 132.26f, 234.15f, 1.1f), ("nets", 83.69f, 231.65f, 1.1f), ("nets", 77.65f, 234.78f, 1.1f),
            ("nets", 110.7f, 230.47f, 1.1f), ("pots", 134.96f, 197.27f, 1.1f), ("tree", 97.32f, 192.5f, 1.1f), ("nets", 74.15f, 235.09f, 1.1f), ("pots", 128.08f, 257.53f, 1.1f), ("nets", 79.25f, 197.82f, 1.1f), ("pots", 140.28f, 189.88f, 1.1f), ("nets", 131.3f, 179.13f, 1.1f),
            ("pots", 94.97f, 259.58f, 1.1f), ("tree", 97.79f, 245.59f, 1.1f), ("pots", 120.21f, 249.9f, 1.1f), ("nets", 140.27f, 235.65f, 1.1f), ("tree", 84.1f, 245.86f, 1.1f), ("tree", 139.84f, 229.2f, 1.1f), ("pots", 72.8f, 231.5f, 1.1f), ("nets", 86.05f, 213.78f, 1.1f),
            ("pots", 133.89f, 180.41f, 1.1f), ("tree", 83.01f, 229.5f, 1.1f), ("nets", 134.72f, 195.06f, 1.1f), ("nets", 89.84f, 176.23f, 1.1f), ("tree", 70.92f, 213.4f, 1.1f), ("nets", 65.53f, 199.16f, 1.1f), ("nets", 89.5f, 212.63f, 1.1f), ("bush", 99.26f, 192.02f, 0.75f),
            ("barrel", 85.35f, 230.49f, 0.75f), ("pots", 68.16f, 237.1f, 0.75f), ("logs", 140.27f, 192.05f, 0.75f), ("logs", 131.89f, 237.09f, 0.75f), ("barrel", 91f, 228.08f, 0.75f), ("bush", 130.07f, 257.35f, 0.75f), ("barrel", 87.63f, 197.66f, 0.75f), ("logs", 120.91f, 259.57f, 0.75f),
            ("pots", 93.75f, 257.41f, 0.75f), ("pots", 93.08f, 175.54f, 0.75f), ("logs", 133.34f, 232.57f, 0.75f), ("barrel", 109.67f, 180.9f, 0.75f), ("logs", 79.7f, 217.69f, 0.75f), ("logs", 109.46f, 260.41f, 0.75f), ("barrel", 77.3f, 181.8f, 0.75f), ("pots", 101.28f, 229.01f, 0.75f),
            ("barrel", 78.49f, 241.94f, 0.75f), ("pots", 124.83f, 258.81f, 0.75f), ("logs", 97.96f, 181.41f, 0.75f), ("bush", 112.93f, 180.8f, 0.75f), ("logs", 100.93f, 230.71f, 0.75f), ("pots", 135.42f, 181.57f, 0.75f), ("logs", 131.13f, 256.22f, 0.75f), ("logs", 123.35f, 259.16f, 0.75f),
            ("barrel", 94.21f, 255.8f, 0.75f), ("bush", 75.79f, 186.52f, 0.75f), ("logs", 110.41f, 233.23f, 0.75f), ("pots", 109.5f, 258.27f, 0.75f), ("barrel", 113.39f, 189.69f, 0.75f), ("barrel", 122.11f, 189.95f, 0.75f), ("pots", 139.3f, 188.28f, 0.75f), ("bush", 130.53f, 191.59f, 0.75f),
            ("pots", 91.89f, 229.58f, 0.75f), ("bush", 77.12f, 188.5f, 0.75f), ("barrel", 98.79f, 260.14f, 0.75f), ("barrel", 66.79f, 236.44f, 0.75f), ("bush", 138.4f, 238.05f, 0.75f), ("barrel", 97.31f, 182.9f, 0.75f), ("barrel", 61.7f, 206.05f, 0.75f), ("bush", 137.68f, 248.69f, 0.75f),
            ("logs", 116.26f, 189.79f, 0.75f), ("logs", 128.4f, 191.36f, 0.75f), ("bush", 133.24f, 235.95f, 0.75f), ("pots", 140.16f, 237.89f, 0.75f), ("pots", 94.05f, 219.59f, 0.75f), ("bush", 80.04f, 215.78f, 0.75f), ("pots", 136.89f, 250.47f, 0.75f), ("logs", 67.86f, 239.59f, 0.75f),
            ("logs", 139.47f, 243.65f, 0.75f)
        },
        feats = new (string, float, float, float)[]
        {
            ("well", 107.4f, 215f, 0f), ("Crane", 120.4f, 201.7f, 180f), ("Cargo_group2", 134.4f, 200.4f, 20f), ("Cargo_group1", 126.6f, 199.8f, 0f), ("Fishnet1", 118.4f, 226.6f, 10f), ("Fishnet1", 128f, 226.8f, 80f),
            ("Cargo_group1", 137.8f, 224.6f, 90f), ("Signboard5", 109.4f, 256.4f, 180f), ("Barrel1", 113.6f, 202.2f, 0f), ("Barrel2", 112.8f, 203f, 0f), ("fountain", 86.2f, 223.6f, 0f)
        },
        folk = new (string, float, float, float)[]
        {
            ("nerys", 109.28f, 219.85f, 2f), ("netmaker", 121.6f, 225.6f, 1f), ("fishwife", 108.8f, 208.6f, 0f), ("oldsalt", 113.6f, 214.8f, 0f), ("diver", 130.6f, 202.4f, 3f), ("saltgirl", 112f, 224.6f, 6f),
            ("painter", 116.6f, 200.4f, 1f), ("v2", 90f, 206.4f, 3f), ("v3", 123.4f, 200.2f, 2f), ("v4", 105f, 232f, 2f), ("v5", 84f, 191.8f, 3f), ("v6", 122f, 187.4f, 3f),
            ("v7", 67.6f, 218f, 2f), ("fisher", 125.63f, 202.64f, 2f), ("trader", 130.6f, 200.2f, 0f), ("sailor1", 137.4f, 202.4f, 3f), ("sailor2", 124.6f, 224f, 3f), ("net", 132f, 225.4f, 0f),
            ("beachkid", 108.6f, 225.6f, 5f), ("sunhat", 104f, 200.8f, 3f)
        },
        lamps = P(103.75f, 180f, 105.66f, 189.54f, 105.92f, 199.17f, 103.28f, 209.82f, 108.06f, 219.35f, 103.75f, 229.4f, 108.25f, 240.9f, 103.75f, 250.9f, 114.09f, 188.54f, 123.87f, 188.9f, 134.04f, 188.46f, 98.21f, 190.42f, 87.87f, 189.19f, 78.07f, 193.04f, 72.83f, 202.04f, 68.56f, 212.03f, 65.68f, 221.45f, 70.38f, 230.63f, 71.95f, 241.18f, 81.13f, 246.1f, 88.55f, 252.66f, 97.65f, 204.51f, 87.37f, 204.79f, 76.73f, 209.9f, 97.49f, 223.97f, 87.44f, 221.4f, 78.3f, 226.22f, 100.4f, 239.85f, 85.99f, 237.14f, 117.55f, 238.41f, 127.42f, 238.29f, 111.5f, 251.95f, 120.93f, 251.24f, 129.13f, 247.89f, 136.93f, 240.47f, 134.72f, 230.29f), stalls = P(111.4f, 207.6f, 111.4f, 212f, 111.4f, 218.6f, 103.4f, 216f, 103.4f, 221.6f)
    };

    static readonly Layout Hearths = new Layout
    {
        name = "Cinderhearth", look = "Peak", open = -1, wall = P(98f, 300f, 114f, 300f, 128f, 297f, 141f, 289f, 151f, 276f, 155f, 262f, 150f, 247f, 150f, 230f, 144f, 217f, 134f, 207f, 122f, 200.5f, 110f, 197.5f, 97f, 198.5f, 84f, 203f, 73f, 212f, 65.5f, 225f, 62f, 240f, 62f, 256f, 66f, 272f, 75f, 286f, 86f, 295f), towers = new[] { 2, 4, 8, 10, 12, 14, 16, 18, 20 },
        ways = { (new Vector2(150f, 238.3f), new Vector2(1, 0), "Mountain Road") }, holes = { new Vector2(106f, 300f) },
        streets = new[]
        {
            new Street(5f, false, P(106f, 306f, 106f, 291f, 101.4f, 282f, 103f, 272f, 108.6f, 263f)),
            new Street(4.4f, false, P(108.6f, 263f, 104.8f, 254f, 107.6f, 246f, 111f, 240f)),
            new Street(5f, false, P(111f, 240f, 122f, 238.8f, 134f, 238.3f, 156f, 238.3f)),
            new Street(3.4f, false, P(103.4f, 238f, 95f, 233.5f, 90f, 226.5f, 93f, 218.8f, 101f, 214.6f, 109f, 214.4f)),
            new Street(3.4f, false, P(117f, 235f, 119.5f, 227.5f, 125f, 221.5f, 121.5f, 215.5f, 112f, 214.4f)),
            new Street(3.2f, false, P(102.4f, 261.6f, 91f, 262.4f, 80f, 258.4f, 71.8f, 249.6f, 69.8f, 238f, 73.4f, 226f, 82f, 219f, 91.6f, 221f)),
            new Street(3.2f, false, P(105.4f, 250.4f, 93f, 249.6f, 83f, 244.8f, 79.6f, 235.6f, 82f, 224f, 83f, 219f)),
            new Street(3.2f, false, P(101.6f, 281f, 90f, 281.4f, 79f, 275.6f, 71.4f, 264f, 71.4f, 250f)),
            new Street(3.4f, false, P(105f, 286.4f, 119f, 285.4f, 132f, 279.4f, 141.6f, 269f, 144f, 257.4f, 141f, 247f, 140f, 239f)),
            new Street(3.2f, false, P(119.4f, 263f, 130f, 262.4f, 137.8f, 256f, 141.4f, 248f))
        },
        squares = new Vector2[][] { P(102.5f, 236f, 108f, 232.8f, 116f, 233.2f, 121f, 236.4f, 119.5f, 243.6f, 113f, 246.4f, 105f, 245.4f), P(100.6f, 258f, 112f, 256f, 120.6f, 259.4f, 119.4f, 268f, 108f, 270.4f, 100.6f, 266.6f), P(103.6f, 212.2f, 116.6f, 212.2f, 117.4f, 218.4f, 110.5f, 221f, 103.8f, 218.4f) }, greens = new Vector2[][] {  },
        yards = new Raised[] { new Raised(1.8f, new Vector2(103.3f, 211.9f), P(101.4f, 211.9f, 116.6f, 211.9f, 117.4f, 206f, 112.6f, 200f, 105.6f, 200f, 101.2f, 205f)) },
        // x, z, turn, width, depth, floors, door in the long side, what it is
        lots = new[]
        {
            new Lot(108f, 205.4f, 0f, 6, 8, 2, false, "church"), new Lot(113.2f, 207.3f, 0f, 4, 4, 4, false, "tower"), new Lot(102.97f, 231.47f, 26.6f, 6, 6, 1, false, ""), new Lot(109.22f, 228.58f, 4.2f, 6, 8, 2, false, ""),
            new Lot(114.25f, 228.6f, -1.4f, 4, 8, 3, false, "inn"), new Lot(111.49f, 253.68f, -98.5f, 4, 8, 2, true, ""), new Lot(118.52f, 254.52f, -21.1f, 6, 6, 3, false, ""), new Lot(110.52f, 296.14f, 180f, 4, 6, 2, true, ""),
            new Lot(111.25f, 291.17f, -84.2f, 4, 6, 1, false, ""), new Lot(107.1f, 281.52f, -167f, 4, 6, 2, true, ""), new Lot(108.06f, 276.39f, -99.1f, 4, 6, 1, false, ""), new Lot(101.42f, 296.14f, -0f, 4, 6, 2, true, ""),
            new Lot(100.37f, 290.02f, 27.1f, 4, 6, 1, true, ""), new Lot(97.43f, 275.54f, -9.1f, 4, 8, 2, true, ""), new Lot(98.49f, 269.31f, 64.9f, 4, 6, 1, false, ""), new Lot(111.29f, 249.31f, -109.8f, 4, 4, 2, false, ""),
            new Lot(100.18f, 256.1f, 106.3f, 4, 6, 1, false, ""), new Lot(101.64f, 246.08f, 70.7f, 4, 6, 2, false, ""), new Lot(122.82f, 243.39f, -86f, 4, 6, 1, true, ""), new Lot(128.84f, 244.08f, 2.4f, 6, 6, 2, false, ""),
            new Lot(133.52f, 244.15f, 1.6f, 4, 6, 1, false, ""), new Lot(145.35f, 242.8f, -90f, 4, 6, 2, true, ""), new Lot(133.22f, 232.55f, 1.5f, 6, 6, 1, false, ""), new Lot(140.78f, 232.83f, -90f, 6, 10, 2, true, ""),
            new Lot(97.73f, 229.04f, -51.7f, 4, 6, 3, false, ""), new Lot(95.03f, 224.7f, 163.8f, 4, 6, 2, true, ""), new Lot(99.5f, 220.05f, -62.3f, 4, 6, 3, true, ""), new Lot(97.72f, 239.58f, -118.2f, 4, 6, 1, true, ""),
            new Lot(92.76f, 236.15f, -131.1f, 4, 6, 2, true, ""), new Lot(88.19f, 232.02f, -54.5f, 6, 6, 3, false, ""), new Lot(86.45f, 225.79f, 85.1f, 4, 4, 2, false, ""), new Lot(89.5f, 215.87f, 49.3f, 4, 6, 3, false, ""),
            new Lot(95.39f, 212.86f, -62.3f, 4, 8, 1, true, ""), new Lot(128.36f, 220.42f, -78.1f, 4, 4, 2, false, ""), new Lot(125.94f, 215.79f, -149.5f, 4, 6, 1, true, ""), new Lot(120.87f, 210.53f, -11.5f, 6, 6, 2, false, ""),
            new Lot(117.9f, 222.27f, 47.5f, 6, 6, 3, false, ""), new Lot(95.61f, 258.29f, 4f, 4, 4, 2, false, ""), new Lot(90.46f, 257.9f, -104.2f, 4, 6, 1, true, ""), new Lot(85.03f, 255.94f, -110f, 4, 6, 2, true, ""),
            new Lot(79.72f, 251.11f, -137f, 6, 8, 1, true, ""), new Lot(74.81f, 244.96f, -169.4f, 4, 8, 2, true, ""), new Lot(75.13f, 239.06f, -84.1f, 4, 6, 1, false, ""), new Lot(74.79f, 234.78f, -106.7f, 4, 4, 2, false, ""),
            new Lot(76f, 230.22f, 163.2f, 4, 6, 1, true, ""), new Lot(93.18f, 266.23f, -87.8f, 4, 6, 2, true, ""), new Lot(84.91f, 265.17f, -110f, 6, 10, 1, true, ""), new Lot(77.2f, 260.47f, -127.4f, 4, 8, 2, true, ""),
            new Lot(67.58f, 248.18f, 10.9f, 4, 6, 1, true, ""), new Lot(66.68f, 242.57f, 9.8f, 4, 6, 2, true, ""), new Lot(66.71f, 235.37f, -11.4f, 4, 8, 1, true, ""), new Lot(68.27f, 228.84f, -16.7f, 4, 6, 2, true, ""),
            new Lot(70.6f, 224.12f, 56.2f, 4, 4, 1, false, ""), new Lot(74.48f, 219.22f, -50.9f, 6, 8, 2, true, ""), new Lot(79.34f, 215.61f, 29.2f, 4, 6, 1, false, ""), new Lot(95.56f, 245.94f, -97.4f, 4, 6, 2, true, ""),
            new Lot(89.73f, 244.02f, -115.6f, 4, 6, 3, true, ""), new Lot(85.32f, 240.52f, -69.7f, 4, 4, 2, false, ""), new Lot(84.16f, 236.9f, -69.7f, 4, 4, 3, false, ""), new Lot(94.04f, 253.1f, -97.9f, 4, 6, 2, true, ""),
            new Lot(88.18f, 251.32f, -115.6f, 4, 6, 1, true, ""), new Lot(78.83f, 244.34f, 110.3f, 4, 4, 2, false, ""), new Lot(92.27f, 277.38f, -93.7f, 4, 6, 1, true, ""), new Lot(86.02f, 274.05f, -117.8f, 6, 8, 2, true, ""),
            new Lot(80.15f, 270.09f, -146.8f, 4, 6, 1, true, ""), new Lot(77.41f, 266.24f, -56.8f, 4, 4, 2, false, ""), new Lot(96.27f, 284.91f, -88f, 4, 6, 1, true, ""), new Lot(90.23f, 285.92f, -7.6f, 6, 6, 2, false, ""),
            new Lot(82.33f, 282.96f, -117.8f, 6, 10, 1, true, ""), new Lot(75.44f, 278.27f, -45.8f, 6, 6, 2, false, ""), new Lot(71.98f, 273.2f, 123.2f, 6, 6, 1, false, ""), new Lot(69.46f, 268.09f, 32.7f, 4, 6, 2, true, ""),
            new Lot(67.84f, 260.85f, 0.6f, 4, 8, 1, true, ""), new Lot(67.79f, 254.27f, -0f, 4, 6, 2, true, ""), new Lot(117.9f, 290.24f, -81.2f, 6, 8, 1, true, ""), new Lot(125.37f, 286.9f, -65.2f, 4, 8, 2, true, ""),
            new Lot(131.2f, 283.86f, -65.1f, 4, 6, 1, true, ""), new Lot(137.69f, 280.3f, -43.2f, 6, 8, 2, true, ""), new Lot(143.01f, 274.98f, -42.5f, 6, 8, 1, true, ""), new Lot(147.22f, 266.17f, 167.6f, 6, 10, 2, true, ""),
            new Lot(148.44f, 258.32f, -92.2f, 6, 6, 1, false, ""), new Lot(146.09f, 250.43f, -163.9f, 4, 8, 2, true, ""), new Lot(113.47f, 281.7f, -85.9f, 4, 8, 1, true, ""), new Lot(120.98f, 278.94f, -65.2f, 6, 8, 2, true, ""),
            new Lot(127.38f, 277.16f, -65.2f, 4, 6, 1, true, ""), new Lot(132.24f, 271.93f, -42.7f, 6, 8, 2, true, ""), new Lot(136.16f, 267.88f, 47.3f, 4, 6, 1, false, ""), new Lot(139.02f, 262.13f, -11.7f, 4, 8, 2, true, ""),
            new Lot(123.93f, 267.67f, 3.2f, 6, 6, 1, false, ""), new Lot(129.73f, 265.96f, -77.2f, 4, 6, 2, true, ""), new Lot(124.34f, 258.65f, -86.8f, 4, 8, 1, true, ""), new Lot(130.57f, 257.19f, 39.4f, 4, 4, 2, false, ""),
            new Lot(132.86f, 253.98f, 39.4f, 4, 6, 1, false, ""), new Lot(136.23f, 249.8f, -24.2f, 4, 6, 2, true, ""), new Lot(87.65f, 207.76f, 12.1f, 6, 6, 2, false, ""), new Lot(93.83f, 293.21f, 14.5f, 4, 6, 1, false, ""),
            new Lot(96.82f, 205.86f, -85.9f, 6, 8, 2, true, ""), new Lot(135.71f, 218.99f, -105.4f, 6, 8, 2, true, ""), new Lot(117.21f, 272.48f, -76.7f, 6, 8, 2, true, ""), new Lot(135.01f, 226f, -92.4f, 4, 6, 2, true, ""),
            new Lot(118.83f, 248.64f, -106.6f, 4, 6, 1, true, ""), new Lot(131.79f, 211.86f, -85.5f, 4, 6, 2, true, ""), new Lot(140.98f, 226.01f, 8.1f, 4, 6, 1, false, ""), new Lot(131.41f, 289.86f, -80.6f, 4, 6, 1, true, ""),
            new Lot(121.55f, 204.93f, -102.6f, 4, 6, 1, true, ""), new Lot(125.86f, 252.21f, -0.2f, 4, 6, 1, false, ""), new Lot(126.88f, 206.72f, -19f, 4, 4, 1, false, "store"), new Lot(102.8f, 224.13f, 23.6f, 4, 4, 1, false, "store"),
            new Lot(81.84f, 209.94f, 21.3f, 4, 4, 1, false, "store"), new Lot(92.58f, 271.34f, -27.9f, 4, 4, 1, false, "store")
        },
        // x, z, turn, width, depth, what it is used for
        crofts = new Croft[]
        {

        },
        fill = new (string, float, float, float)[]
        {
            ("pine", 128.76f, 224.29f, 1.6f), ("pine", 87.33f, 290.8f, 1.6f), ("pine", 129.52f, 248.91f, 1.6f), ("pine", 88.61f, 238.49f, 1.6f), ("pine", 140.29f, 284.34f, 1.6f), ("pine", 116.99f, 297.13f, 1.6f), ("pine", 85.52f, 212.7f, 1.6f), ("pine", 125.71f, 291.73f, 1.6f),
            ("pine", 80.44f, 287.17f, 1.6f), ("pine", 109.93f, 273.16f, 1.6f), ("pine", 109.47f, 222.93f, 1.6f), ("pine", 152.62f, 262.47f, 1.6f), ("pine", 131.71f, 208.02f, 1.6f), ("pine", 126f, 273.63f, 1.6f), ("pine", 90.3f, 293.98f, 1.6f), ("pine", 98.97f, 265.27f, 1.6f),
            ("pine", 135.52f, 287.17f, 1.6f), ("pine", 97.86f, 293.94f, 1.6f), ("pine", 105.66f, 221.44f, 1.6f), ("pine", 138.7f, 288.09f, 1.6f), ("pine", 64.35f, 250.54f, 1.6f), ("pine", 147.3f, 230.94f, 1.6f), ("pine", 137.25f, 213.69f, 1.6f), ("pine", 76.32f, 212.31f, 1.6f),
            ("pine", 151.7f, 266.25f, 1.6f), ("pine", 145.38f, 227.36f, 1.6f), ("pine", 125.45f, 210.24f, 1.6f), ("pine", 100.68f, 201.18f, 1.6f), ("pine", 123.36f, 295.64f, 1.6f), ("pine", 83.78f, 216.05f, 1.6f), ("logs", 117.84f, 276.11f, 0.9f), ("pine", 92.98f, 240.33f, 0.9f),
            ("bush", 131.59f, 222.29f, 0.9f), ("hay", 105.8f, 224.06f, 0.9f), ("bush", 144.23f, 222.23f, 0.9f), ("pine", 129.03f, 254.49f, 0.9f), ("logs", 74.98f, 262.45f, 0.9f), ("pine", 84.26f, 248.34f, 0.9f), ("logs", 74.18f, 256.23f, 0.9f), ("logs", 82.24f, 213.44f, 0.9f),
            ("bush", 92.8f, 202.32f, 0.9f), ("logs", 146.24f, 277.99f, 0.9f), ("logs", 77.88f, 225.69f, 0.9f), ("logs", 127.58f, 294.28f, 0.9f), ("logs", 116.87f, 202.34f, 0.9f), ("pine", 133.67f, 222.66f, 0.9f), ("logs", 119.75f, 218.42f, 0.9f), ("bush", 149.31f, 274.57f, 0.9f),
            ("hay", 91.16f, 210.95f, 0.9f), ("logs", 127.57f, 289.64f, 0.9f), ("logs", 120.47f, 233.96f, 0.9f), ("logs", 125.19f, 246.25f, 0.9f), ("hay", 113.82f, 278.19f, 0.9f), ("pine", 98.32f, 253.52f, 0.9f), ("logs", 99.87f, 224.95f, 0.9f), ("pine", 114.5f, 250.54f, 0.9f),
            ("logs", 123.13f, 248.77f, 0.9f), ("logs", 98.09f, 243.25f, 0.9f), ("logs", 113.55f, 298.22f, 0.9f), ("hay", 63.83f, 256.32f, 0.9f), ("logs", 92.85f, 209.95f, 0.9f), ("hay", 99.4f, 232.83f, 0.9f), ("pine", 64.16f, 247.38f, 0.9f), ("bush", 149.91f, 272.48f, 0.9f),
            ("bush", 138.19f, 246.3f, 0.9f), ("bush", 112.73f, 276.1f, 0.9f), ("bush", 115.58f, 201.04f, 0.9f), ("hay", 96.57f, 289.98f, 0.9f), ("logs", 133.86f, 248.26f, 0.9f), ("pine", 94.05f, 288.87f, 0.9f), ("hay", 149.79f, 254.35f, 0.9f), ("logs", 129.01f, 215.25f, 0.9f),
            ("logs", 112.94f, 223.61f, 0.9f), ("bush", 94.43f, 243.01f, 0.9f), ("logs", 86.17f, 222.52f, 0.9f), ("bush", 76.8f, 285.37f, 0.9f), ("pine", 123.5f, 272.94f, 0.9f), ("logs", 129.08f, 208.74f, 0.9f), ("hay", 135.41f, 262.74f, 0.9f), ("bush", 94.89f, 273.45f, 0.9f),
            ("bush", 140.81f, 221.57f, 0.9f), ("logs", 143.71f, 281.06f, 0.9f), ("hay", 101.85f, 227.49f, 0.9f), ("logs", 90.75f, 203.95f, 0.9f), ("logs", 133.15f, 263.92f, 0.9f), ("bush", 140.54f, 216.08f, 0.9f), ("logs", 128.89f, 268.97f, 0.9f), ("hay", 147.89f, 272.53f, 0.9f),
            ("bush", 84.17f, 233.2f, 0.9f), ("logs", 144.77f, 279.26f, 0.9f), ("logs", 114.32f, 296.58f, 0.9f), ("pine", 130.2f, 293.63f, 0.9f), ("logs", 84.14f, 229.55f, 0.9f), ("logs", 91.42f, 238.87f, 0.9f), ("logs", 72.95f, 215.59f, 0.9f), ("logs", 94.56f, 201.75f, 0.9f),
            ("logs", 100.05f, 209.69f, 0.9f), ("hay", 152.23f, 259.64f, 0.9f), ("pine", 96.49f, 242.07f, 0.9f), ("pine", 85.95f, 288.61f, 0.9f)
        },
        feats = new (string, float, float, float)[]
        {
            ("fire", 111.6f, 240.6f, 0f), ("fountain", 110.6f, 217f, 0f), ("fountain", 111.4f, 263f, 0f), ("Trunk_Lumber", 121.4f, 236.9f, 0f), ("Barrel1", 131f, 236.6f, 0f), ("Signboard3", 102.2f, 287.4f, 180f),
            ("Bench", 115.8f, 235f, 0f), ("Bench", 107f, 267.6f, 0f), ("Cargo_group1", 117f, 265.6f, 0f), ("Bench", 116.8f, 260f, -60f)
        },
        folk = new (string, float, float, float)[]
        {
            ("sigrun", 108f, 237.6f, 1f), ("chopper", 121.4f, 239f, 1f), ("furrier", 107.4f, 259.4f, 1f), ("snowkid", 113.6f, 259.4f, 5f), ("snowkid2", 107.6f, 235.4f, 5f), ("oldfrost", 115.2f, 239.4f, 0f),
            ("lookout", 142f, 238.6f, 3f), ("v1", 113f, 236.6f, 1f), ("v3", 105.4f, 252f, 2f), ("v5", 113.4f, 215.2f, 3f), ("v6", 105.8f, 216f, 2f), ("v7", 130f, 239f, 3f),
            ("v8", 84f, 246f, 2f), ("courier", 117f, 238f, 2f), ("climber", 123.4f, 224f, 2f), ("trapper", 94f, 232.6f, 2f)
        },
        lamps = P(103.75f, 293f, 104.59f, 283.3f, 100.27f, 274.84f, 108.22f, 267.87f, 105.25f, 260.07f, 108.37f, 249.71f, 114.73f, 237.33f, 124.34f, 236.45f, 133.85f, 236.05f, 99.19f, 237.39f, 93.87f, 229.43f, 93.66f, 221.09f, 100.41f, 216.55f, 117.36f, 229.32f, 125.36f, 223.25f, 119.83f, 216.77f, 98.5f, 263.23f, 89.51f, 260.42f, 80.59f, 257.18f, 74.6f, 250.63f, 69.31f, 243.09f, 72.41f, 234.01f, 75.45f, 226.08f, 83.7f, 217.97f, 101.32f, 251.49f, 86.04f, 247.76f, 79.83f, 240.13f, 81.97f, 230.81f, 93.15f, 282.64f, 83.72f, 279.61f, 78.23f, 271.97f, 73.03f, 264.02f, 110.59f, 287.45f, 120.48f, 286.31f, 127.89f, 279.7f, 136.9f, 276.23f, 140.38f, 267.73f, 142.31f, 258.43f, 143.14f, 249.17f, 123.32f, 261.43f, 133.09f, 261.61f), stalls = P(104.2f, 261.4f, 104.6f, 265.8f, 115.4f, 267.2f, 106.2f, 243.2f)
    };

    static readonly Layout Oasis = new Layout
    {
        name = "Amberwell", look = "Dune", open = -1, wall = P(151f, 214f, 151f, 238f, 147f, 250f, 138f, 259f, 124f, 265f, 106f, 267f, 88f, 264f, 74f, 257f, 65f, 246f, 61f, 232f, 61f, 216f, 65f, 203f, 74f, 191f, 86f, 180f, 108f, 178f, 126f, 178.5f, 138f, 184f, 147f, 196f), towers = new[] { 0, 1, 3, 5, 7, 9, 11, 13, 14, 16 },
        ways = { (new Vector2(151f, 226f), new Vector2(1, 0), "The Caravan Road"), (new Vector2(97f, 179f), new Vector2(0, -1), "Dune Gate") }, holes = {  },
        streets = new[]
        {
            new Street(5f, false, P(158f, 226f, 146f, 226f, 134f, 227.4f, 121f, 228.4f)),
            new Street(4f, false, P(104f, 220f, 103f, 208f, 100f, 198f, 97f, 188f, 97f, 172f)),
            new Street(2.8f, false, P(138f, 226f, 138f, 214f, 133f, 204.6f, 120f, 199.6f, 100f, 198.6f)),
            new Street(2.8f, false, P(94f, 226f, 82.4f, 222f, 76f, 211f, 80f, 199.4f, 89f, 193.6f, 98f, 192f)),
            new Street(2.6f, false, P(119.6f, 220f, 119f, 210f, 118.4f, 200f)),
            new Street(2.6f, false, P(93.6f, 220f, 90.4f, 210f, 79f, 205.4f)),
            new Street(2.6f, false, P(138f, 214.4f, 145f, 208.6f, 143f, 198.4f, 134.4f, 190.4f)),
            new Street(2.6f, false, P(77.4f, 214.6f, 69f, 216.6f, 67.4f, 228f, 76.4f, 235.4f, 92.4f, 233.6f)),
            new Street(2.8f, true, P(98f, 238f, 97f, 249.4f, 84.6f, 253.6f, 74.6f, 246.4f, 72.8f, 234f)),
            new Street(2.8f, true, P(117.6f, 238f, 120f, 249.6f, 132f, 251.6f, 141.4f, 244f, 142.6f, 227.6f)),
            new Street(2.6f, true, P(97f, 249.4f, 120f, 249.6f))
        },
        squares = new Vector2[][] { P(92f, 219.4f, 121.4f, 219.4f, 123f, 229f, 121.6f, 238.6f, 106.4f, 240.2f, 92.6f, 238.4f, 90.6f, 228f) }, greens = new Vector2[][] {  },
        yards = new Raised[] { new Raised(2.4f, new Vector2(118.4f, 197f), P(107f, 197f, 130.4f, 197f, 130.4f, 187f, 124f, 181.4f, 107f, 181f)) },
        // x, z, turn, width, depth, floors, door in the long side, what it is
        lots = new[]
        {
            new Lot(121.4f, 187.4f, 0f, 8, 8, 3, false, "keep"), new Lot(112.4f, 187.6f, 0f, 8, 8, 2, false, "keep2"), new Lot(126.8f, 185.6f, 0f, 4, 4, 5, false, "tower"), new Lot(86.8f, 230.2f, 90f, 8, 8, 1, false, "shrine"),
            new Lot(110.6f, 214.2f, 0f, 8, 8, 2, false, "hall"), new Lot(96.64f, 215.45f, -0f, 4, 8, 2, false, ""), new Lot(146.18f, 220.53f, -87.1f, 6, 8, 1, true, ""), new Lot(133.56f, 221.82f, 5.6f, 6, 6, 2, false, ""),
            new Lot(126.84f, 221.29f, 4.4f, 4, 8, 1, false, ""), new Lot(148.16f, 232.64f, 0f, 4, 8, 2, false, ""), new Lot(137.64f, 231.61f, -83.3f, 4, 6, 1, true, ""), new Lot(130.62f, 234.04f, 4.4f, 4, 8, 2, false, ""),
            new Lot(108.57f, 207.07f, -79.5f, 6, 8, 1, false, ""), new Lot(105.66f, 202.62f, -73.3f, 4, 4, 2, false, ""), new Lot(103.02f, 193.35f, -163.3f, 4, 8, 1, true, ""), new Lot(102.36f, 186.04f, -85.9f, 6, 6, 2, false, ""),
            new Lot(98.13f, 207.72f, 12.8f, 4, 8, 1, true, ""), new Lot(95.33f, 200.52f, 16.7f, 6, 8, 2, true, ""), new Lot(91.34f, 188.91f, 98.5f, 6, 8, 1, false, ""), new Lot(91.07f, 183.66f, 90f, 4, 8, 2, false, ""),
            new Lot(123.62f, 212.95f, -176.6f, 6, 10, 1, true, ""), new Lot(122.54f, 205.52f, -176.6f, 4, 6, 2, true, ""), new Lot(115.19f, 207.28f, 3.4f, 4, 6, 1, true, ""), new Lot(94.17f, 209.51f, -67.2f, 4, 4, 2, false, ""),
            new Lot(89.45f, 205.48f, -112.2f, 4, 6, 1, true, ""), new Lot(84.14f, 203.53f, -112f, 4, 6, 2, true, ""), new Lot(88.76f, 216.21f, 17.7f, 4, 8, 1, true, ""), new Lot(82.97f, 212.09f, -22f, 6, 6, 2, false, ""),
            new Lot(138.35f, 207.11f, -152f, 4, 8, 1, true, ""), new Lot(135.89f, 200.39f, -37.4f, 4, 8, 3, false, ""), new Lot(132.56f, 216.76f, 90f, 4, 8, 1, false, ""), new Lot(132.48f, 211.57f, 28f, 4, 6, 3, true, ""),
            new Lot(128.63f, 206.72f, -111.4f, 4, 6, 1, true, ""), new Lot(84.77f, 218.47f, -48f, 4, 4, 2, false, ""), new Lot(87.29f, 199.02f, -57.2f, 4, 6, 3, true, ""), new Lot(80.07f, 225.41f, -37.4f, 6, 6, 1, false, ""),
            new Lot(77.01f, 219.56f, 30.2f, 4, 6, 2, true, ""), new Lot(72.17f, 212.45f, 104.6f, 4, 6, 3, false, ""), new Lot(72.08f, 206.05f, 71f, 6, 8, 2, false, ""), new Lot(73.59f, 201.58f, 71f, 4, 8, 3, false, ""),
            new Lot(75.65f, 197.74f, 61.1f, 4, 6, 1, false, ""), new Lot(81.66f, 194.13f, -57.2f, 4, 8, 2, true, ""), new Lot(143.41f, 214.41f, -50.4f, 4, 6, 1, true, ""), new Lot(134.15f, 194.76f, -132.9f, 4, 6, 2, true, ""),
            new Lot(65.33f, 217.86f, -15.9f, 4, 8, 1, true, ""), new Lot(64.33f, 224.49f, -8f, 4, 6, 2, true, ""), new Lot(65.17f, 230.37f, -53.6f, 4, 4, 1, false, ""), new Lot(67.54f, 234.09f, -39.4f, 4, 6, 2, false, ""),
            new Lot(85.75f, 238.76f, -83.6f, 6, 10, 1, true, ""), new Lot(72.88f, 220.34f, 23.7f, 4, 6, 2, false, ""), new Lot(72.39f, 225.56f, -98f, 4, 6, 1, false, ""), new Lot(76f, 229.39f, -39.4f, 4, 6, 2, false, ""),
            new Lot(80.5f, 231.49f, 6.4f, 4, 4, 1, false, ""), new Lot(79.4f, 190.45f, -57.2f, 4, 6, 2, true, ""), new Lot(134.27f, 187.27f, -87.7f, 4, 6, 1, true, ""), new Lot(84.6f, 187.05f, 32.8f, 4, 4, 1, false, ""),
            new Lot(131.01f, 199.77f, -21f, 4, 4, 1, false, ""), new Lot(140.55f, 201.74f, 101.1f, 4, 4, 2, false, ""), new Lot(66.71f, 211.51f, 24.3f, 4, 4, 2, false, "")
        },
        // x, z, turn, width, depth, what it is used for
        crofts = new Croft[]
        {
            new Croft(127f, 242f, 0f, 9.6f, 7.2f, "veg"), new Croft(102f, 255f, 0f, 9.6f, 7.2f, "veg"), new Croft(112f, 255f, 0f, 9.6f, 7.2f, "orchard"), new Croft(122f, 257f, 0f, 9.6f, 7.2f, "orchard"), new Croft(104f, 244f, 0f, 7.4f, 5.6f, "palms"),
            new Croft(112f, 244f, 0f, 7.4f, 5.6f, "veg"), new Croft(88f, 245f, 0f, 7.4f, 5.6f, "orchard"), new Croft(92f, 257f, 0f, 7.4f, 5.6f, "palms"), new Croft(135f, 241f, 0f, 5.6f, 5.4f, "orchard"), new Croft(69f, 242f, 0f, 5.6f, 5.4f, "veg"),
            new Croft(130f, 256f, 0f, 5.6f, 5.4f, "veg"), new Croft(99f, 261f, 0f, 5.4f, 4f, "veg"), new Croft(125f, 236f, 0f, 3.8f, 3.6f, "palms"), new Croft(146f, 239f, 0f, 3.8f, 3.6f, "veg"), new Croft(78f, 243f, 0f, 3.8f, 3.6f, "palms"),
            new Croft(141f, 250f, 0f, 3.8f, 3.6f, "palms"), new Croft(77f, 254f, 0f, 3.8f, 3.6f, "veg"), new Croft(136f, 254f, 0f, 3.8f, 3.6f, "palms"), new Croft(85f, 258f, 0f, 3.8f, 3.6f, "palms"), new Croft(135f, 236f, 0f, 3f, 3f, "veg"),
            new Croft(94f, 241f, 0f, 3f, 3f, "palms"), new Croft(145f, 243f, 0f, 3f, 3f, "veg"), new Croft(82f, 244f, 0f, 3f, 3f, "palms"), new Croft(94f, 245f, 0f, 3f, 3f, "palms"), new Croft(71f, 247f, 0f, 3f, 3f, "palms"),
            new Croft(81f, 256f, 0f, 3f, 3f, "veg")
        },
        fill = new (string, float, float, float)[]
        {
            ("palm", 136.47f, 257.36f, 1.3f), ("palm", 144.94f, 232.73f, 1.3f), ("palm", 90.15f, 221.62f, 1.3f), ("palm", 121.75f, 261.98f, 1.3f), ("palm", 85.69f, 190.2f, 1.3f), ("palm", 117.77f, 263.4f, 1.3f), ("palm", 134.77f, 245.16f, 1.3f), ("palm", 139.37f, 190.78f, 1.3f),
            ("palm", 66.28f, 206.06f, 1.3f), ("palm", 128.54f, 211.57f, 1.3f), ("palm", 83.54f, 249.39f, 1.3f), ("palm", 141.26f, 205.77f, 1.3f), ("palm", 147.03f, 211.62f, 1.3f), ("palm", 110.61f, 260.16f, 1.3f), ("palm", 142.66f, 246.48f, 1.3f), ("palm", 109.5f, 263.22f, 1.3f),
            ("palm", 73.35f, 250.62f, 1.3f), ("palm", 89.92f, 201.74f, 1.3f), ("palm", 105.36f, 262.42f, 1.3f), ("palm", 127.62f, 198.89f, 1.3f), ("palm", 99.86f, 212.82f, 1.3f), ("palm", 114.33f, 264.21f, 1.3f), ("palm", 70.54f, 238f, 1.3f), ("palm", 107.89f, 260.5f, 1.3f),
            ("palm", 100.23f, 215.84f, 1.3f), ("palm", 115.83f, 211.86f, 1.3f), ("palm", 146.1f, 247.03f, 1.3f), ("palm", 127.46f, 181.38f, 1.3f), ("palm", 89.43f, 261.15f, 1.3f), ("palm", 130.06f, 248.08f, 1.3f), ("palm", 64.74f, 237.51f, 1.3f), ("palm", 130.42f, 183.67f, 1.3f),
            ("palm", 145.99f, 216.41f, 1.3f), ("palm", 94.41f, 261.42f, 1.3f), ("palm", 133.48f, 183.98f, 1.3f), ("palm", 79.44f, 209.88f, 1.3f), ("palm", 115.79f, 202.43f, 1.3f), ("palm", 140.78f, 253.39f, 1.3f), ("palm", 95.81f, 252.74f, 1.3f), ("palm", 141.04f, 220f, 1.3f),
            ("palm", 103.14f, 181.28f, 1.3f), ("palm", 123.13f, 219.73f, 1.3f), ("palm", 125.87f, 247.22f, 1.3f), ("palm", 103.75f, 264.58f, 1.3f), ("palm", 123.72f, 223.92f, 1.3f), ("palm", 70.6f, 250.01f, 1.3f), ("palm", 147.66f, 208.43f, 1.3f), ("palm", 76.16f, 238.1f, 1.3f),
            ("palm", 114.29f, 260.6f, 1.3f), ("palm", 148.31f, 214.2f, 1.3f), ("palm", 141.71f, 192.22f, 1.3f), ("palm", 116.38f, 215.66f, 1.3f), ("palm", 103.17f, 260.57f, 1.3f), ("palm", 130.24f, 260.36f, 1.3f), ("palm", 63.44f, 233.84f, 1.3f), ("palm", 110.22f, 201.93f, 1.3f),
            ("jars", 86.65f, 192.12f, 0.75f), ("barrel", 142.5f, 194.81f, 0.75f), ("rugs", 93.24f, 248f, 0.75f), ("barrel", 145.48f, 249.32f, 0.75f), ("bush", 84.85f, 225.74f, 0.75f), ("jars", 69.83f, 209.68f, 0.75f), ("jars", 123.31f, 198.54f, 0.75f), ("bush", 105.37f, 180.09f, 0.75f),
            ("barrel", 67.97f, 213.8f, 0.75f), ("barrel", 131.76f, 196.87f, 0.75f), ("jars", 100.73f, 180.89f, 0.75f), ("barrel", 127.11f, 209.36f, 0.75f), ("rugs", 132.96f, 190.04f, 0.75f), ("jars", 123.57f, 247.44f, 0.75f), ("barrel", 69.46f, 199.63f, 0.75f), ("jars", 112.76f, 202.24f, 0.75f),
            ("jars", 120.82f, 241.7f, 0.75f), ("jars", 82.05f, 259.07f, 0.75f), ("barrel", 126.22f, 262.37f, 0.75f), ("bush", 63.03f, 216.39f, 0.75f), ("barrel", 73.74f, 252.65f, 0.75f), ("barrel", 120.43f, 252.3f, 0.75f), ("jars", 123.78f, 263.1f, 0.75f), ("barrel", 86.17f, 249.19f, 0.75f),
            ("rugs", 92.43f, 196.64f, 0.75f), ("barrel", 80.54f, 246.47f, 0.75f), ("barrel", 116.29f, 180.1f, 0.75f), ("barrel", 147.41f, 204.8f, 0.75f), ("jars", 144.9f, 197.55f, 0.75f), ("rugs", 148.71f, 240.12f, 0.75f), ("rugs", 75.39f, 194.37f, 0.75f), ("bush", 86.5f, 221.06f, 0.75f),
            ("jars", 124.66f, 261.45f, 0.75f), ("jars", 138.07f, 188.87f, 0.75f), ("barrel", 137.22f, 251.11f, 0.75f), ("barrel", 149.16f, 237.29f, 0.75f), ("barrel", 80.8f, 248.01f, 0.75f), ("bush", 91.77f, 262.9f, 0.75f), ("barrel", 81.71f, 215.83f, 0.75f), ("rugs", 143.84f, 249.89f, 0.75f),
            ("bush", 108.92f, 179.65f, 0.75f), ("jars", 67.82f, 201.8f, 0.75f), ("jars", 104.88f, 189.74f, 0.75f), ("rugs", 125.4f, 198.67f, 0.75f), ("jars", 91.66f, 240.66f, 0.75f), ("rugs", 74.04f, 254.49f, 0.75f)
        },
        feats = new (string, float, float, float)[]
        {
            ("oasis", 106.6f, 229.2f, 0f), ("well", 138.6f, 236.4f, 0f), ("well", 79.6f, 239.2f, 0f), ("Signboard3", 129.6f, 223.4f, 180f), ("Cargo_group1", 126.2f, 232.4f, 20f), ("Trough", 133.4f, 231.4f, 0f)
        },
        folk = new (string, float, float, float)[]
        {
            ("dunemayor", 106.6f, 221.6f, 1f), ("watermaster", 99.4f, 226.4f, 1f), ("dunesmith", 120.2f, 231.6f, 0f), ("dunegrocer", 98.6f, 221.6f, 0f), ("spicer", 115.4f, 234.8f, 1f), ("rugseller", 93.8f, 231.6f, 1f),
            ("storyteller", 103.4f, 237.6f, 0f), ("dunekid1", 110.6f, 237.4f, 6f), ("dunekid2", 97.6f, 229.6f, 6f), ("gardener2", 98.4f, 247f, 3f), ("datepicker", 119f, 246f, 3f), ("dunewatch", 144f, 227.6f, 2f),
            ("dunewatch2", 97.4f, 185f, 2f), ("granary", 118.6f, 200.2f, 1f), ("mapmaker", 119.4f, 214f, 1f), ("potter", 81.6f, 221.4f, 1f), ("w1", 134f, 206f, 3f), ("w2", 79.4f, 201f, 3f),
            ("w3", 122f, 227.6f, 3f), ("w4", 103.6f, 211f, 3f), ("w5", 70f, 217f, 3f), ("w6", 140.27f, 243.35f, 3f)
        },
        lamps = P(145.27f, 228.35f, 134.81f, 225.04f, 125.28f, 230.33f, 101.92f, 216.16f, 100.76f, 206.63f, 97.89f, 197.05f, 98.75f, 186.92f, 136.85f, 217.5f, 135.96f, 207.72f, 127.95f, 201.43f, 118.14f, 198.36f, 108.03f, 200.15f, 89.84f, 225.78f, 82.52f, 219.93f, 77.5f, 211.28f, 80.02f, 202.86f, 86.28f, 196.72f, 118.31f, 216.07f, 119.81f, 205.96f, 91.38f, 216.51f, 87.55f, 207.72f, 142.91f, 211.7f, 144.8f, 202.11f, 139.31f, 193.53f, 72.29f, 216.9f, 67.01f, 223.25f, 72.2f, 230.59f, 80.2f, 236.03f, 90.13f, 234.91f, 98.8f, 242.09f, 94.21f, 249.13f, 85.48f, 254.52f, 77.59f, 247.14f, 72.44f, 239.5f, 119.54f, 241.68f, 121.94f, 251.09f, 131.35f, 250.64f, 140.49f, 246.21f, 140.83f, 236.04f, 102.49f, 250.5f, 112.49f, 250.58f), stalls = P(96.4f, 222.9f, 101f, 221.9f, 112.4f, 221.9f, 117f, 222.9f, 118.6f, 235.2f, 113f, 237f, 100.2f, 237f, 95f, 234.6f)
    };
}
