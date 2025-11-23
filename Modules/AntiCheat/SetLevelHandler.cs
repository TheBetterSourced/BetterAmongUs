using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using BetterAmongUs.Mono;
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200008B RID: 139
	
	
	[RegisterRPCHandler]
	internal sealed class SetLevelHandler : RPCHandler
	{
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00013A28 File Offset: 0x00011C28
		internal override byte CallId
		{
			get
			{
				return 38;
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00013A3C File Offset: 0x00011C3C
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			bool flag = sender.DataIsCollected() && sender.BetterData().AntiCheatInfo.HasSetLevel && !GameState.IsLocalGame && GameState.IsVanillaServer;
			bool result;
			if (flag)
			{
				bool flag2 = BetterNotificationManager.NotifyCheat(sender, base.GetFormatSetText(), "", true, false);
				if (flag2)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 3);
					defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.DataIsCollected());
					defaultInterpolatedStringHandler.AppendLiteral(" && ");
					defaultInterpolatedStringHandler.AppendFormatted<bool>(!GameState.IsLocalGame);
					defaultInterpolatedStringHandler.AppendLiteral(" && ");
					defaultInterpolatedStringHandler.AppendFormatted<bool>(GameState.IsVanillaServer);
					base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
				}
				result = false;
			}
			else
			{
				sender.BetterData().AntiCheatInfo.HasSetLevel = true;
				result = true;
			}
			return result;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00013B0C File Offset: 0x00011D0C
		internal override void HandleAntiCheat(PlayerControl sender, MessageReader reader)
		{
			uint num = reader.ReadPackedUInt32();
			bool flag = (ulong)(num + 1U) > (ulong)((long)BetterGameSettings.DetectedLevelAbove.GetInt()) && BetterNotificationManager.NotifyCheat(sender, string.Format(Translator.GetString("AntiCheat.InvalidLevelRPC", null, false, true, false), num), "", true, false);
			if (flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
				defaultInterpolatedStringHandler.AppendFormatted<bool>((ulong)num > (ulong)((long)BetterGameSettings.DetectedLevelAbove.GetInt()));
				defaultInterpolatedStringHandler.AppendLiteral(" - ");
				defaultInterpolatedStringHandler.AppendFormatted<uint>(num);
				defaultInterpolatedStringHandler.AppendLiteral(" > ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(BetterGameSettings.DetectedLevelAbove.GetInt());
				base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
			}
		}
	}
}
