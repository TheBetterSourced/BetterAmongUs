using System;
using System.Runtime.CompilerServices;
using System.Text;
using BetterAmongUs.Helpers;
using BetterAmongUs.Modules;
using BetterAmongUs.Patches.Gameplay;
using InnerNet;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Mono
{
	// Token: 0x02000049 RID: 73
	
	
	internal class BetterPingTracker : MonoBehaviour
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000139 RID: 313 RVA: 0x0000B099 File Offset: 0x00009299
		// (set) Token: 0x0600013A RID: 314 RVA: 0x0000B0A0 File Offset: 0x000092A0
		internal static BetterPingTracker Instance { get; private set; }

		// Token: 0x0600013B RID: 315 RVA: 0x0000B0A8 File Offset: 0x000092A8
		internal void SetUp(TextMeshPro pingText, AspectPosition pingAspectPosition)
		{
			bool flag = BetterPingTracker.Instance != null;
			if (!flag)
			{
				bool flag2 = pingText == null || pingAspectPosition == null;
				if (flag2)
				{
					Logger.Error("BetterPingTracker.SetUp() called with null parameters!", "Error", false, true);
				}
				else
				{
					BetterPingTracker.Instance = this;
					this.text = pingText;
					this.aspectPosition = pingAspectPosition;
				}
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000B10C File Offset: 0x0000930C
		private void Update()
		{
			bool flag = this.aspectPosition == null || this.text == null;
			if (!flag)
			{
				this.aspectPosition.DistanceFromEdge = new Vector3(4f, 0.1f, -5f);
				this.aspectPosition.Alignment = (AspectPosition.EdgeAlignments)10;
				this.text.outlineWidth = 0.3f;
				StringBuilder stringBuilder = new StringBuilder();
				bool flag2 = AmongUsClient.Instance != null && !GameState.IsFreePlay;
				if (flag2)
				{
					string value = Utils.Color32ToHex(Utils.LerpColor(new Color[]
					{
						Color.green,
						Color.yellow,
						new Color(1f, 0.5f, 0f),
						Color.red
					}, new ValueTuple<float, float>(25f, 250f), (float)AmongUsClient.Instance.Ping, false));
					StringBuilder stringBuilder2 = stringBuilder;
					string format = "{0}: <b>{1}</b>\n";
					string arg = Translator.GetString("Ping", null, false, true, false).ToUpper();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
					defaultInterpolatedStringHandler.AppendLiteral("<");
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral(">");
					defaultInterpolatedStringHandler.AppendFormatted<int>(AmongUsClient.Instance.Ping);
					defaultInterpolatedStringHandler.AppendLiteral("</color>");
					stringBuilder2.AppendFormat(format, arg, defaultInterpolatedStringHandler.ToStringAndClear());
				}
				bool flag3 = GameState.IsLobby && GameState.IsHost && GameState.IsVanillaServer && !GameState.IsLocalGame;
				if (flag3)
				{
					string value2 = Utils.Color32ToHex(Utils.LerpColor(new Color[]
					{
						Color.green,
						Color.yellow,
						new Color(1f, 0.5f, 0f),
						Color.red
					}, new ValueTuple<float, float>(0f, 300f), LobbyPatch.GameStartManagerPatch.lobbyTimer, true));
					StringBuilder stringBuilder3 = stringBuilder;
					string format2 = "{0}: <b>{1}</b>\n";
					string arg2 = Translator.GetString("Timer", null, false, true, false).ToUpper();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(10, 2);
					defaultInterpolatedStringHandler2.AppendLiteral("<");
					defaultInterpolatedStringHandler2.AppendFormatted(value2);
					defaultInterpolatedStringHandler2.AppendLiteral(">");
					defaultInterpolatedStringHandler2.AppendFormatted(LobbyPatch.GameStartManagerPatch.lobbyTimerDisplay);
					defaultInterpolatedStringHandler2.AppendLiteral("</color>");
					stringBuilder3.AppendFormat(format2, arg2, defaultInterpolatedStringHandler2.ToStringAndClear());
				}
				StringBuilder stringBuilder4 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder4;
				StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(55, 1, stringBuilder4);
				appendInterpolatedStringHandler.AppendLiteral("<color=#00dbdb><size=75%>BetterAmongUs ");
				appendInterpolatedStringHandler.AppendFormatted(BAUPlugin.GetVersionText(true));
				appendInterpolatedStringHandler.AppendLiteral("</size></color>\n");
				stringBuilder5.Append(ref appendInterpolatedStringHandler);
				stringBuilder.Append("<color=#8A8A8A>https://github.com/D1GQ/BetterAmongUs-Public</color>\n".Size(52f));
				bool value3 = BAUPlugin.ShowFPS.Value;
				if (value3)
				{
					float num = 1f / Time.deltaTime;
					stringBuilder.AppendFormat("<color=#0dff00><size=75%>FPS: <b>{0}</b></size></color>\n", (int)num);
				}
				bool flag4 = GameState.IsInGamePlay && !GameState.IsFreePlay && AmongUsClient.Instance != null;
				if (flag4)
				{
					ClientData host = AmongUsClient.Instance.GetHost();
					bool flag5 = ((host != null) ? host.Character : null) != null;
					if (flag5)
					{
						stringBuilder.AppendFormat("<size=75%>{0}: {1}</size>\n", Translator.GetString("Host", null, false, true, false), host.Character.GetPlayerNameAndColor());
					}
				}
				TextMeshPro textMeshPro = this.text;
				bool flag6 = textMeshPro == null;
				if (!flag6)
				{
					textMeshPro.SetText(stringBuilder.ToString(), true);
				}
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000B4D0 File Offset: 0x000096D0
		private void OnDestroy()
		{
			bool flag = BetterPingTracker.Instance == this;
			if (flag)
			{
				BetterPingTracker.Instance = null;
			}
		}

		// Token: 0x040000A9 RID: 169
		private AspectPosition aspectPosition;

		// Token: 0x040000AA RID: 170
		private TextMeshPro text;
	}
}
