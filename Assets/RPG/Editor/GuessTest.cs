using UnityEngine;

/// The first graphics setting for a table of real chip names, as Windows, Linux and macOS spell them.
public static class GuessTest
{
    public static void All()
    {
        int bad = 0; void Is(int want, string gpu, int vram, int ram = 16000, int threads = 12) { int got = RPG.Settings.Guess(gpu, vram, ram, threads); if (got == want) return; bad++; Debug.Log($"[RPG] FAIL {gpu}, {vram} MB: {got}, should be {want}"); }
        // Framework Laptop 16 and its relatives, with every amount of shared memory
        foreach (int v in new[] { 0, 512, 2048, 4096, 8192, 15930 }) foreach (var n in new[] { "AMD Radeon 840M Graphics (RADV KRACKAN1)", "AMD Radeon 860M Graphics (RADV KRACKAN1)", "AMD Radeon 780M Graphics (RADV PHOENIX)", "AMD Radeon 890M Graphics (RADV STRIX1)", "AMD Radeon Graphics (RADV GFX1152)", "AMD Radeon Graphics (RADV GFX1150)", "AMD Radeon Graphics (radeonsi, gfx1152, LLVM 19.1.7, DRM 3.61, 6.14.0)", "AMD Radeon Graphics (radeonsi, phoenix, LLVM 18.1.8, DRM 3.57)", "AMD Radeon 780M", "AMD Radeon(TM) 860M Graphics", "AMD Radeon 680M (RADV REMBRANDT)", "AMD Radeon Graphics", "AMD Radeon(TM) Graphics", "AMD Custom GPU 0405 (RADV VANGOGH)", "Some new chip" }) Is(2, n, v);
        foreach (int v in new[] { 512, 4096, 16000 }) foreach (var n in new[] { "AMD Radeon Graphics (RADV RENOIR)", "AMD Radeon Vega 8 Graphics", "AMD Radeon RX Vega 10 Graphics", "AMD Radeon Graphics (RADV GFX1036)", "Mesa Intel(R) UHD Graphics 620 (KBL GT2)", "Intel(R) HD Graphics 620" }) Is(1, n, v);
        Is(2, "Mesa Intel(R) Iris(R) Xe Graphics (TGL GT2)", 3072); Is(2, "Intel(R) Iris(R) Xe Graphics", 128); Is(2, "Intel(R) Graphics (LNL)", 8000); Is(2, "Mesa Intel(R) Arc(tm) Graphics (MTL)", 15000); Is(0, "Intel(R) HD Graphics 4000", 1500); Is(3, "Intel(R) Arc(TM) B580 Graphics", 12000);
        Is(3, "NVIDIA GeForce RTX 5080", 15977); Is(3, "NVIDIA GeForce RTX 3060/PCIe/SSE2", 12000); Is(3, "AMD Radeon RX 7700S (RADV NAVI33)", 8176); Is(3, "AMD Radeon RX 6700 XT (RADV NAVI22)", 12000); Is(2, "NVIDIA GeForce GTX 1650", 4000); Is(1, "NVIDIA GeForce GTX 750 Ti", 2000); Is(1, "NVIDIA GeForce GTX 750", 2000); Is(1, "NVIDIA GeForce MX250", 2000); Is(0, "NVIDIA GeForce GT 710", 2000); Is(3, "AMD Radeon RX Vega 64", 8000); Is(1, "AMD Radeon RX 550", 2000);
        Is(2, "Apple M1", 10000); Is(3, "Apple M2 Pro", 16000); Is(0, "llvmpipe (LLVM 19.1.7, 256 bits)", 16000); Is(0, "Microsoft Basic Render Driver", 0); Is(1, "AMD Radeon Graphics", 512, 16000, 4); Is(0, "NVIDIA GeForce GTX 1060", 6000, 4000); Is(2, "NVIDIA GeForce GTX 1060", 6000, 16000, 4);
        Debug.Log($"[RPG] {(bad == 0 ? "PASS" : "FAIL")} graphics guesses, {bad} wrong"); if (bad > 0) UnityEditor.EditorApplication.Exit(2);
    }
}
