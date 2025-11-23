using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using AmongUs.GameOptions;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Structs;
using BetterAmongUs.Modules;
using Il2CppInterop.Runtime.Attributes;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Mono
{
	// Token: 0x0200004E RID: 78
	
	
	internal class MeetingInfoDisplay : PlayerInfoDisplay
	{
		// Token: 0x0600017C RID: 380 RVA: 0x0000BA10 File Offset: 0x00009C10
		internal void Init(PlayerControl player, PlayerVoteArea pva)
		{
			this._player = player;
			this._pva = pva;
			this._nameText = pva.NameText;
			this._infoText = base.InstantiatePlayerInfoText("InfoText_Info_TMP", new Vector3(0f, 0.28f), pva.transform);
			this._topText = base.InstantiatePlayerInfoText("InfoText_T_TMP", new Vector3(0f, 0.15f), pva.transform);
			this._infoText.fontSize = 1.3f;
			this._topText.fontSize = 1.3f;
			this._namePos = this._nameText.transform.localPosition - new Vector3(0f, 0.02f, 0f);
			this._infoPos = this._infoText.transform.localPosition;
			this._TopPos = this._topText.transform.localPosition;
			Transform transform = pva.transform.Find("PlayerLevel");
			transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, -2f);
			Transform transform2 = UnityEngine.Object.Instantiate<Transform>(transform, pva.transform);
			transform2.transform.SetSiblingIndex(pva.transform.Find("PlayerLevel").GetSiblingIndex() + 1);
			transform2.gameObject.name = "PlayerId";
			transform2.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, 1f);
			Transform transform3 = transform2.transform.Find("LevelLabel");
			Transform transform4 = transform2.transform.Find("LevelNumber");
			transform3.gameObject.DestroyTextTranslators();
			transform3.GetComponent<TextMeshPro>().text = "ID";
			transform4.GetComponent<TextMeshPro>().text = pva.TargetPlayerId.ToString();
			transform3.name = "IdLabel";
			transform4.name = "IdNumber";
			transform.transform.position += new Vector3(0.23f, 0f);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000BC38 File Offset: 0x00009E38
		protected override void LateUpdate()
		{
			bool flag = Time.frameCount - this._lastUpdateFrame < 5;
			if (!flag)
			{
				bool flag2 = this._pva == null;
				if (!flag2)
				{
					this._sbTag.Clear();
					this._sbInfo.Clear();
					bool flag3 = this._player != null;
					if (flag3)
					{
						this.UpdateInfo();
					}
					else
					{
						this.UpdateDisconnect();
					}
					this.UpdateTextPositions();
					this._pva.ColorBlindName.transform.localPosition = new Vector3(-0.91f, -0.19f, -0.05f);
					this._lastUpdateFrame = Time.frameCount;
				}
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000BCEC File Offset: 0x00009EEC
		private void UpdateTextPositions()
		{
			TextMeshPro infoText = this._infoText;
			bool flag = !string.IsNullOrEmpty((infoText != null) ? infoText.text : null);
			TextMeshPro topText = this._topText;
			bool flag2 = !string.IsNullOrEmpty((topText != null) ? topText.text : null);
			bool flag3 = flag && flag2;
			if (flag3)
			{
				this._nameText.transform.localPosition = this._namePos + new Vector3(0f, -0.1f, 0f);
				this._infoText.transform.localPosition = this._infoPos + new Vector3(0f, -0.1f, 0f);
				this._topText.transform.localPosition = this._TopPos + new Vector3(0f, -0.1f, 0f);
			}
			else
			{
				bool flag4 = flag || flag2;
				if (flag4)
				{
					this._nameText.transform.localPosition = this._namePos;
					this._infoText.transform.localPosition = this._TopPos;
					this._topText.transform.localPosition = this._TopPos;
				}
				else
				{
					this._nameText.transform.localPosition = this._namePos;
					this._infoText.transform.localPosition = this._infoPos;
					this._topText.transform.localPosition = this._TopPos;
				}
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000BE78 File Offset: 0x0000A078
		private void UpdateInfo()
		{
			PlayerControl player = this._player;
			bool flag = ((player != null) ? player.Data : null) == null || this._player.BetterData() == null;
			if (!flag)
			{
				this.SetPlayerTags(this._sbTag);
				MeetingInfoDisplay.FormatPlayerInfo(this._sbTag, this._sbInfo);
				string roleText = this.GetRoleText();
				this.UpdateNameTextPosition(roleText, this._sbInfo.ToString());
				MeetingInfoDisplay.UpdateTextIfChanged(this._infoText, this._sbInfo.ToString(), ref this._lastInfoText);
				MeetingInfoDisplay.UpdateTextIfChanged(this._topText, roleText, ref this._lastTopText);
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000BF2C File Offset: 0x0000A12C
		[HideFromIl2Cpp]
		private void SetPlayerTags(StringBuilder sbTag)
		{
			PlayerControl player = this._player;
			bool flag = ((player != null) ? player.Data : null) == null;
			if (!flag)
			{
				bool flag2 = MeetingInfoDisplay.ContainsPlayerData(BetterDataManager.BetterDataFile.SickoData, this._player.Data);
				if (flag2)
				{
					StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, sbTag);
					appendInterpolatedStringHandler.AppendLiteral("<color=#00f583>");
					appendInterpolatedStringHandler.AppendFormatted(this._cachedTranslations.SickoUser);
					appendInterpolatedStringHandler.AppendLiteral("</color>+++");
					sbTag.Append(ref appendInterpolatedStringHandler);
				}
				else
				{
					bool flag3 = MeetingInfoDisplay.ContainsPlayerData(BetterDataManager.BetterDataFile.AUMData, this._player.Data);
					if (flag3)
					{
						StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler2 = new StringBuilder.AppendInterpolatedStringHandler(26, 1, sbTag);
						appendInterpolatedStringHandler2.AppendLiteral("<color=#4f0000>");
						appendInterpolatedStringHandler2.AppendFormatted(this._cachedTranslations.AUMUser);
						appendInterpolatedStringHandler2.AppendLiteral("</color>+++");
						sbTag.Append(ref appendInterpolatedStringHandler2);
					}
					else
					{
						bool flag4 = MeetingInfoDisplay.ContainsPlayerData(BetterDataManager.BetterDataFile.KNData, this._player.Data);
						if (flag4)
						{
							StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler3 = new StringBuilder.AppendInterpolatedStringHandler(26, 1, sbTag);
							appendInterpolatedStringHandler3.AppendLiteral("<color=#8731e7>");
							appendInterpolatedStringHandler3.AppendFormatted(this._cachedTranslations.KNUser);
							appendInterpolatedStringHandler3.AppendLiteral("</color>+++");
							sbTag.Append(ref appendInterpolatedStringHandler3);
						}
						else
						{
							bool flag5 = MeetingInfoDisplay.ContainsPlayerData(BetterDataManager.BetterDataFile.CheatData, this._player.Data);
							if (flag5)
							{
								StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler4 = new StringBuilder.AppendInterpolatedStringHandler(26, 1, sbTag);
								appendInterpolatedStringHandler4.AppendLiteral("<color=#fc0000>");
								appendInterpolatedStringHandler4.AppendFormatted(this._cachedTranslations.KnownCheater);
								appendInterpolatedStringHandler4.AppendLiteral("</color>+++");
								sbTag.Append(ref appendInterpolatedStringHandler4);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		[HideFromIl2Cpp]
		private static void FormatPlayerInfo(StringBuilder sbTag, StringBuilder sbInfo)
		{
			bool flag = sbTag.Length == 0;
			if (!flag)
			{
				string[] array = sbTag.ToString().Split(new string[]
				{
					"+++"
				}, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					bool flag2 = !string.IsNullOrEmpty(array[i]);
					if (flag2)
					{
						sbInfo.Append(array[i]);
						bool flag3 = i < array.Length - 1;
						if (flag3)
						{
							sbInfo.Append(" - ");
						}
					}
				}
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000C180 File Offset: 0x0000A380
		private string GetRoleText()
		{
			bool flag = this._player == null;
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				string value = this._player.IsImpostorTeam() ? "#ff1919" : "#8cffff";
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
				defaultInterpolatedStringHandler.AppendLiteral("<color=");
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(">");
				defaultInterpolatedStringHandler.AppendFormatted(this._player.GetRoleName());
				defaultInterpolatedStringHandler.AppendLiteral("</color>");
				string text = defaultInterpolatedStringHandler.ToStringAndClear();
				bool flag2 = !this._player.IsImpostorTeam() && this._player.myTasks.Count > 0;
				if (flag2)
				{
					int num = 0;
					foreach (PlayerTask playerTask in this._player.myTasks)
					{
						bool isComplete = playerTask.IsComplete;
						if (isComplete)
						{
							num++;
						}
					}
					string str = text;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
					defaultInterpolatedStringHandler.AppendLiteral(" <color=#cbcbcb>(");
					defaultInterpolatedStringHandler.AppendFormatted<int>(num);
					defaultInterpolatedStringHandler.AppendLiteral("/");
					defaultInterpolatedStringHandler.AppendFormatted<int>(this._player.myTasks.Count);
					defaultInterpolatedStringHandler.AppendLiteral(")</color>");
					text = str + defaultInterpolatedStringHandler.ToStringAndClear();
				}
				bool flag3 = !this._player.IsImpostorTeammate() && (PlayerControl.LocalPlayer.IsAlive() || PlayerControl.LocalPlayer.Is((AmongUs.GameOptions.RoleTypes)4)) && !this._player.IsLocalPlayer();
				if (flag3)
				{
					result = string.Empty;
				}
				else
				{
					result = text;
				}
			}
			return result;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000C33C File Offset: 0x0000A53C
		private void UpdateNameTextPosition(string roleText, string infoText)
		{
			bool flag = !string.IsNullOrEmpty(roleText);
			bool flag2 = !string.IsNullOrEmpty(infoText);
			bool flag3 = flag && flag2;
			Vector3 localPosition;
			if (flag3)
			{
				localPosition = new Vector3(this._pva.NameText.transform.localPosition.x, -0.045f, 0f);
			}
			else
			{
				localPosition = new Vector3(this._pva.NameText.transform.localPosition.x, 0.015f, 0f);
			}
			this._pva.NameText.transform.localPosition = localPosition;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000C3D8 File Offset: 0x0000A5D8
		private static void UpdateTextIfChanged(TextMeshPro textMesh, string newText, ref string lastValue)
		{
			bool flag = textMesh == null;
			if (!flag)
			{
				bool flag2 = newText != lastValue;
				if (flag2)
				{
					textMesh.SetText(newText, true);
					lastValue = newText;
				}
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000C410 File Offset: 0x0000A610
		private static bool ContainsPlayerData(HashSet<UserInfo> dataList, NetworkedPlayerInfo playerData)
		{
			foreach (UserInfo userInfo in dataList)
			{
				bool flag = userInfo.CheckPlayerData(playerData);
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000C474 File Offset: 0x0000A674
		private void UpdateDisconnect()
		{
			string disconnectText = this.GetDisconnectText();
			bool flag = disconnectText != this._lastInfoText;
			if (flag)
			{
				TextMeshPro infoText = this._infoText;
				bool flag2 = infoText != null;
				if (flag2)
				{
					infoText.SetText("<color=#6b6b6b>" + disconnectText + "</color>", true);
				}
				this._lastInfoText = disconnectText;
			}
			bool flag3 = this._lastTopText != string.Empty;
			if (flag3)
			{
				TextMeshPro topText = this._topText;
				bool flag4 = topText != null;
				if (flag4)
				{
					topText.SetText("", true);
				}
				this._lastTopText = string.Empty;
			}
			Transform transform = this._pva.transform.Find("votePlayerBase");
			bool flag5 = transform != null;
			if (flag5)
			{
				transform.gameObject.SetActive(false);
			}
			Transform transform2 = this._pva.transform.Find("deadX_border");
			bool flag6 = transform2 != null;
			if (flag6)
			{
				transform2.gameObject.SetActive(false);
			}
			this._pva.ClearForResults();
			this._pva.SetDisabled();
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000C598 File Offset: 0x0000A798
		private string GetDisconnectText()
		{
			NetworkedPlayerInfo playerById = GameData.Instance.GetPlayerById(this._pva.TargetPlayerId);
			ExtendedPlayerInfo extendedPlayerInfo = (playerById != null) ? playerById.BetterData() : null;
			DisconnectReasons? disconnectReasons = (extendedPlayerInfo != null) ? new DisconnectReasons?(extendedPlayerInfo.DisconnectReason) : null;
			bool flag = disconnectReasons != null;
			if (flag)
			{
				switch (disconnectReasons.GetValueOrDefault())
				{
				case (DisconnectReasons)6:
				{
					bool flag2 = extendedPlayerInfo != null;
					string result;
					if (flag2)
					{
						ExtendedAntiCheatInfo antiCheatInfo = extendedPlayerInfo.AntiCheatInfo;
						bool valueOrDefault = ((antiCheatInfo != null) ? new bool?(antiCheatInfo.BannedByAntiCheat) : null).GetValueOrDefault();
						if (valueOrDefault)
						{
							result = this._cachedTranslations.DisconnectAntiCheat;
							goto IL_F3;
						}
					}
					result = this._cachedTranslations.DisconnectBanned;
					IL_F3:
					return result;
				}
				case (DisconnectReasons)7:
					return this._cachedTranslations.DisconnectKicked;
				case (DisconnectReasons)10:
					return this._cachedTranslations.DisconnectCheater;
				}
			}
			return this._cachedTranslations.DisconnectDefault;
		}

		// Token: 0x040000C7 RID: 199
		private PlayerVoteArea _pva;

		// Token: 0x040000C8 RID: 200
		private Vector3 _namePos;

		// Token: 0x040000C9 RID: 201
		private Vector3 _infoPos;

		// Token: 0x040000CA RID: 202
		private Vector3 _TopPos;

		// Token: 0x040000CB RID: 203
		private readonly StringBuilder _sbTag = new StringBuilder(256);

		// Token: 0x040000CC RID: 204
		private readonly StringBuilder _sbInfo = new StringBuilder(256);

		// Token: 0x040000CD RID: 205
		private string _lastInfoText = "";

		// Token: 0x040000CE RID: 206
		private string _lastTopText = "";

		// Token: 0x040000CF RID: 207
		private int _lastUpdateFrame;

		// Token: 0x040000D0 RID: 208
		private const int UPDATE_COOLDOWN = 5;

		// Token: 0x040000D1 RID: 209
		private MeetingInfoDisplay.CachedTranslations _cachedTranslations = new MeetingInfoDisplay.CachedTranslations();

		// Token: 0x02000135 RID: 309
		
		private class CachedTranslations
		{
			// Token: 0x04000222 RID: 546
			internal readonly string SickoUser = Translator.GetString("Player.SickoUser", null, false, true, false);

			// Token: 0x04000223 RID: 547
			internal readonly string AUMUser = Translator.GetString("Player.AUMUser", null, false, true, false);

			// Token: 0x04000224 RID: 548
			internal readonly string KNUser = Translator.GetString("Player.KNUser", null, false, true, false);

			// Token: 0x04000225 RID: 549
			internal readonly string KnownCheater = Translator.GetString("Player.KnownCheater", null, false, true, false);

			// Token: 0x04000226 RID: 550
			internal readonly string DisconnectLeft = Translator.GetString("DisconnectReasonMeeting.Left", null, false, true, false);

			// Token: 0x04000227 RID: 551
			internal readonly string DisconnectAntiCheat = Translator.GetString("DisconnectReasonMeeting.AntiCheat", null, false, true, false);

			// Token: 0x04000228 RID: 552
			internal readonly string DisconnectBanned = Translator.GetString("DisconnectReasonMeeting.Banned", null, false, true, false);

			// Token: 0x04000229 RID: 553
			internal readonly string DisconnectKicked = Translator.GetString("DisconnectReasonMeeting.Kicked", null, false, true, false);

			// Token: 0x0400022A RID: 554
			internal readonly string DisconnectCheater = Translator.GetString("DisconnectReasonMeeting.Cheater", null, false, true, false);

			// Token: 0x0400022B RID: 555
			internal readonly string DisconnectDefault = Translator.GetString("DisconnectReasonMeeting.Disconnect", null, false, true, false);
		}
	}
}
