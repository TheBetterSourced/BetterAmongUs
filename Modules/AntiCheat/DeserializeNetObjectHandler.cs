using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Managers;
using BetterAmongUs.Patches.Gameplay.UI;
using Hazel;
using InnerNet;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000073 RID: 115
	internal class DeserializeNetObjectHandler : RPCHandler
	{
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0001254C File Offset: 0x0001074C
		internal override byte GameDataTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00012560 File Offset: 0x00010760
		
		internal override void HandleGameData(MessageReader reader)
		{
			uint num = reader.ReadPackedUInt32();
			InnerNetObject innerNetObject = base.innerNetClient.FindObjectByNetId<InnerNetObject>(num);
			bool flag = ((innerNetObject != null) ? innerNetObject.TryCast<CustomNetworkTransform>() : null) && GameState.IsMeeting && MeetingHudPatch.timeOpen > 5f;
			if (flag)
			{
				CustomNetworkTransform customNetworkTransform = innerNetObject.Cast<CustomNetworkTransform>();
				PlayerControl playerControl = (customNetworkTransform != null) ? customNetworkTransform.myPlayer : null;
				bool flag2 = playerControl == null;
				if (!flag2)
				{
					bool flag3 = BetterNotificationManager.NotifyCheat(playerControl, "Attempting to move in meeting", "", true, true);
					if (flag3)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 3);
						defaultInterpolatedStringHandler.AppendFormatted<bool>(innerNetObject.TryCast<CustomNetworkTransform>() != null);
						defaultInterpolatedStringHandler.AppendLiteral(" && ");
						defaultInterpolatedStringHandler.AppendFormatted<bool>(GameState.IsMeeting);
						defaultInterpolatedStringHandler.AppendLiteral(" && ");
						defaultInterpolatedStringHandler.AppendFormatted<bool>(MeetingHud.Instance.state > 0);
						base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), playerControl);
					}
				}
			}
		}
	}
}
