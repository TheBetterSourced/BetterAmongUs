using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000ED RID: 237
	
	
	[RegisterCommand]
	internal class PlayersInfoCommand : BaseCommand
	{
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00020790 File Offset: 0x0001E990
		internal override string Name
		{
			get
			{
				return "players";
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x000207A8 File Offset: 0x0001E9A8
		internal override string Description
		{
			get
			{
				return "Get all Player information";
			}
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x000207C0 File Offset: 0x0001E9C0
		internal override void Run()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (PlayerControl playerControl in from player in BAUPlugin.AllPlayerControls
			where !player.isDummy
			select player)
			{
				string value = Utils.Color32ToHex(Palette.PlayerColors[playerControl.CurrentOutfit.ColorId]);
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder2);
				appendInterpolatedStringHandler.AppendLiteral("<color=");
				appendInterpolatedStringHandler.AppendFormatted(value);
				appendInterpolatedStringHandler.AppendLiteral("><b>");
				bool flag = playerControl == null;
				string value2;
				if (flag)
				{
					value2 = null;
				}
				else
				{
					NetworkedPlayerInfo data = playerControl.Data;
					value2 = ((data != null) ? data.PlayerName : null);
				}
				appendInterpolatedStringHandler.AppendFormatted(value2);
				appendInterpolatedStringHandler.AppendLiteral("</color> Info:</b>\n");
				stringBuilder3.Append(ref appendInterpolatedStringHandler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
				appendInterpolatedStringHandler.AppendLiteral("<color=#c1c1c1>");
				bool flag2 = playerControl == null;
				byte? value3;
				if (flag2)
				{
					value3 = null;
				}
				else
				{
					NetworkedPlayerInfo data2 = playerControl.Data;
					value3 = ((data2 != null) ? new byte?(data2.PlayerId) : null);
				}
				appendInterpolatedStringHandler.AppendFormatted<byte?>(value3);
				appendInterpolatedStringHandler.AppendLiteral("</color> - ");
				stringBuilder4.Append(ref appendInterpolatedStringHandler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
				appendInterpolatedStringHandler.AppendLiteral("<color=#c1c1c1>");
				bool flag3 = playerControl == null;
				string text;
				if (flag3)
				{
					text = null;
				}
				else
				{
					NetworkedPlayerInfo data3 = playerControl.Data;
					text = ((data3 != null) ? data3.Puid : null);
				}
				appendInterpolatedStringHandler.AppendFormatted((text ?? "").GetHashStr());
				appendInterpolatedStringHandler.AppendLiteral("</color> - ");
				stringBuilder5.Append(ref appendInterpolatedStringHandler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
				appendInterpolatedStringHandler.AppendLiteral("<color=#c1c1c1>");
				appendInterpolatedStringHandler.AppendFormatted(Utils.GetPlatformName(playerControl, false));
				appendInterpolatedStringHandler.AppendLiteral("</color> - ");
				stringBuilder6.Append(ref appendInterpolatedStringHandler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
				appendInterpolatedStringHandler.AppendLiteral("<color=#c1c1c1>");
				bool flag4 = playerControl == null;
				string value4;
				if (flag4)
				{
					value4 = null;
				}
				else
				{
					NetworkedPlayerInfo data4 = playerControl.Data;
					value4 = ((data4 != null) ? data4.FriendCode : null);
				}
				appendInterpolatedStringHandler.AppendFormatted(value4);
				appendInterpolatedStringHandler.AppendLiteral("</color>");
				stringBuilder7.Append(ref appendInterpolatedStringHandler);
				stringBuilder.Append("\n\n");
			}
			BaseCommand.CommandResultText(stringBuilder.ToString(), false);
		}
	}
}
