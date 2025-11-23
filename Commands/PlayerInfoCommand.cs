using System;
using System.Runtime.CompilerServices;
using System.Text;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000EC RID: 236
	
	
	[RegisterCommand]
	internal class PlayerInfoCommand : BaseCommand
	{
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x00020440 File Offset: 0x0001E640
		internal override string Name
		{
			get
			{
				return "player";
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x00020458 File Offset: 0x0001E658
		internal override string Description
		{
			get
			{
				return "Get a Players information";
			}
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0002046F File Offset: 0x0001E66F
		public PlayerInfoCommand()
		{
			this.playerArgument = new PlayerArgument(this, "{player}");
			base.Arguments = new BaseArgument[]
			{
				this.playerArgument
			};
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x000204A0 File Offset: 0x0001E6A0
		private PlayerArgument playerArgument { get; }

		// Token: 0x06000588 RID: 1416 RVA: 0x000204A8 File Offset: 0x0001E6A8
		internal override void Run()
		{
			PlayerControl playerControl = this.playerArgument.TryGetTarget();
			bool flag = playerControl != null;
			if (flag)
			{
				StringBuilder stringBuilder = new StringBuilder();
				string value = Utils.Color32ToHex(Palette.PlayerColors[playerControl.CurrentOutfit.ColorId]);
				string value2 = "┌ •";
				string value3 = "├ •";
				string value4 = "└ •";
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(48, 2, stringBuilder2);
				appendInterpolatedStringHandler.AppendLiteral("<size=150%><color=");
				appendInterpolatedStringHandler.AppendFormatted(value);
				appendInterpolatedStringHandler.AppendLiteral("><b>");
				bool flag2 = playerControl == null;
				string value5;
				if (flag2)
				{
					value5 = null;
				}
				else
				{
					NetworkedPlayerInfo data = playerControl.Data;
					value5 = ((data != null) ? data.PlayerName : null);
				}
				appendInterpolatedStringHandler.AppendFormatted(value5);
				appendInterpolatedStringHandler.AppendLiteral("</color> Info:</b></size>\n");
				stringBuilder3.Append(ref appendInterpolatedStringHandler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(29, 2, stringBuilder2);
				appendInterpolatedStringHandler.AppendFormatted(value2);
				appendInterpolatedStringHandler.AppendLiteral(" <color=#c1c1c1>ID: ");
				bool flag3 = playerControl == null;
				byte? value6;
				if (flag3)
				{
					value6 = null;
				}
				else
				{
					NetworkedPlayerInfo data2 = playerControl.Data;
					value6 = ((data2 != null) ? new byte?(data2.PlayerId) : null);
				}
				appendInterpolatedStringHandler.AppendFormatted<byte?>(value6);
				appendInterpolatedStringHandler.AppendLiteral("</color>\n");
				stringBuilder4.Append(ref appendInterpolatedStringHandler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(35, 2, stringBuilder2);
				appendInterpolatedStringHandler.AppendFormatted(value3);
				appendInterpolatedStringHandler.AppendLiteral(" <color=#c1c1c1>HashPUID: ");
				bool flag4 = playerControl == null;
				string text;
				if (flag4)
				{
					text = null;
				}
				else
				{
					NetworkedPlayerInfo data3 = playerControl.Data;
					text = ((data3 != null) ? data3.Puid : null);
				}
				appendInterpolatedStringHandler.AppendFormatted((text ?? "").GetHashStr());
				appendInterpolatedStringHandler.AppendLiteral("</color>\n");
				stringBuilder5.Append(ref appendInterpolatedStringHandler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(35, 2, stringBuilder2);
				appendInterpolatedStringHandler.AppendFormatted(value3);
				appendInterpolatedStringHandler.AppendLiteral(" <color=#c1c1c1>Platform: ");
				appendInterpolatedStringHandler.AppendFormatted(Utils.GetPlatformName(playerControl, false));
				appendInterpolatedStringHandler.AppendLiteral("</color>\n");
				stringBuilder6.Append(ref appendInterpolatedStringHandler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(36, 2, stringBuilder2);
				appendInterpolatedStringHandler.AppendFormatted(value4);
				appendInterpolatedStringHandler.AppendLiteral(" <color=#c1c1c1>FriendCode: ");
				bool flag5 = playerControl == null;
				string value7;
				if (flag5)
				{
					value7 = null;
				}
				else
				{
					NetworkedPlayerInfo data4 = playerControl.Data;
					value7 = ((data4 != null) ? data4.FriendCode : null);
				}
				appendInterpolatedStringHandler.AppendFormatted(value7);
				appendInterpolatedStringHandler.AppendLiteral("</color>");
				stringBuilder7.Append(ref appendInterpolatedStringHandler);
				BaseCommand.CommandResultText(stringBuilder.ToString(), false);
			}
		}
	}
}
