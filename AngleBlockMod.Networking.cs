using AngleBlockMod.Content.BuilderToggles;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AngleBlockMod;

// TBT: 多人

public partial class AngleBlockMod : Mod {
    public enum MessageTypes : byte {
        AnglePlayerSync,
    }

    public override void HandlePacket(BinaryReader reader, int whoAmI) {
        byte messageType = reader.ReadByte();
        if (messageType >= _handlers.Count) {
            Logger.WarnFormat("Unknown Message type: {0}", messageType);
            return;
        }
        _handlers[messageType](reader, whoAmI);
    }

    public delegate void PacketHandler(BinaryReader reader, int whoAmI);

    private static readonly List<PacketHandler> _handlers = [
        HandleAnglePlayerSync,
    ];

    private static void HandleAnglePlayerSync(BinaryReader reader, int whoAmI) {
        var playerWai = reader.ReadByte();
        var status = reader.ReadByte();
        var player = Main.player[playerWai];
        player.AngleToggleState = status;
        if (Main.netMode == NetmodeID.Server) {
            SendAnglePlayerSyncPacket(player, playerWai);
        }
    }
    public static void SendAnglePlayerSyncPacket(Player player, int toClient = -1) {
        if (!TryGetInstance(out var mod)) {
            return;
        }
        var packet = mod.GetPacket();
		packet.Write((byte)MessageTypes.AnglePlayerSync);
        var fromWho = player.whoAmI;
        var status = player.AngleToggleState;
        packet.Write((byte)fromWho);
        packet.Write((byte)status);
        packet.Send(toClient, fromWho);
    }
}
