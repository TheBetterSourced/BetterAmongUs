using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200007E RID: 126
	[RegisterRPCHandler]
	internal sealed class PetHandler : RPCHandler
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600027C RID: 636 RVA: 0x00012C9C File Offset: 0x00010E9C
		internal override byte CallId
		{
			get
			{
				return 49;
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00012CB0 File Offset: 0x00010EB0
		
		internal override void HandleAntiCheat(PlayerControl sender, MessageReader reader)
		{
			bool flag = sender == null;
			string a;
			if (flag)
			{
				a = null;
			}
			else
			{
				NetworkedPlayerInfo.PlayerOutfit currentOutfit = sender.CurrentOutfit;
				a = ((currentOutfit != null) ? currentOutfit.PetId : null);
			}
			bool flag2 = a == "pet_EmptyPet" && BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, false);
			if (flag2)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
				bool flag3 = sender == null;
				string a2;
				if (flag3)
				{
					a2 = null;
				}
				else
				{
					NetworkedPlayerInfo.PlayerOutfit currentOutfit2 = sender.CurrentOutfit;
					a2 = ((currentOutfit2 != null) ? currentOutfit2.PetId : null);
				}
				defaultInterpolatedStringHandler.AppendFormatted<bool>(a2 == "pet_EmptyPet");
				base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
			}
		}
	}
}
