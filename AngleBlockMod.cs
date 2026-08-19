using System.Diagnostics.CodeAnalysis;
using Terraria.ModLoader;

namespace AngleBlockMod;

public partial class AngleBlockMod : Mod {
    public static bool TryGetInstance([NotNullWhen(true)] out AngleBlockMod? instance) {
        instance = Instance;
        return instance != null;
    }
    public static AngleBlockMod? Instance { get; private set; }
    public override void Load() {
        Instance = this;
    }
}
