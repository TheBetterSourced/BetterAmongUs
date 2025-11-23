using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using AmongUs.Data;
using AmongUs.GameOptions;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Structs;
using BetterAmongUs.Modules;
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using Il2CppInterop.Runtime.Attributes;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Mono
{
	// Token: 0x02000051 RID: 81
	
	
	internal class PlayerInfoDisplay : MonoBehaviour
	{
		// Token: 0x0600018F RID: 399 RVA: 0x0000C7F4 File Offset: 0x0000A9F4
		internal void Init(PlayerControl player)
		{
			this._player = player;
			Transform transform = player.gameObject.transform.Find("Names/NameText_TMP");
			this._nameText = ((transform != null) ? transform.GetComponent<TextMeshPro>() : null);
			this._infoText = this.InstantiatePlayerInfoText("InfoText_Info_TMP", new Vector3(0f, 0.25f), transform);
			this._topText = this.InstantiatePlayerInfoText("InfoText_T_TMP", new Vector3(0f, 0.15f), transform);
			this._bottomText = this.InstantiatePlayerInfoText("InfoText_B_TMP", new Vector3(0f, -0.15f), transform);
			this._infoText.fontSize = 1.3f;
			this._topText.fontSize = 1.3f;
			this._bottomText.fontSize = 1.3f;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000C8D0 File Offset: 0x0000AAD0
		protected TextMeshPro InstantiatePlayerInfoText(string name, Vector3 positionOffset, Transform parent)
		{
			TextMeshPro textMeshPro = UnityEngine.Object.Instantiate<TextMeshPro>(this._nameText, parent);
			textMeshPro.name = name;
			GameObjectExtensions.DestroyChildren(textMeshPro.transform);
			textMeshPro.transform.position += positionOffset;
			TextMeshPro component = textMeshPro.GetComponent<TextMeshPro>();
			component.text = string.Empty;
			textMeshPro.gameObject.SetActive(true);
			return component;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000C93C File Offset: 0x0000AB3C
		private void ResetText()
		{
			TextMeshPro infoText = this._infoText;
			bool flag = infoText != null;
			if (flag)
			{
				infoText.SetText(string.Empty, true);
			}
			TextMeshPro topText = this._topText;
			bool flag2 = topText != null;
			if (flag2)
			{
				topText.SetText(string.Empty, true);
			}
			TextMeshPro bottomText = this._bottomText;
			bool flag3 = bottomText == null;
			if (!flag3)
			{
				bottomText.SetText(string.Empty, true);
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000C9B4 File Offset: 0x0000ABB4
		protected virtual void LateUpdate()
		{
			bool flag = Time.frameCount - this._lastUpdateFrame < 10;
			if (!flag)
			{
				this._sbTag.Clear();
				this._sbTagTop.Clear();
				this._sbTagBottom.Clear();
				this.UpdatePlayerInfo();
				this.UpdatePlayerHighlight();
				this.UpdateColorBlindTextPosition();
				this._nameText.transform.parent.localPosition = new Vector3(0f, 0.8f, -0.5f);
				this._lastUpdateFrame = Time.frameCount;
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000CA48 File Offset: 0x0000AC48
		private void UpdatePlayerInfo()
		{
			PlayerControl player = this._player;
			bool flag = ((player != null) ? player.Data : null) == null;
			if (!flag)
			{
				ExtendedPlayerInfo betterData = this._player.BetterData();
				bool flag2 = !this._player.DataIsCollected();
				if (flag2)
				{
					this._nameText.text = this._cachedTranslations.Loading;
				}
				else
				{
					bool flag3 = !BAUPlugin.LobbyPlayerInfo.Value && GameState.IsLobby;
					if (flag3)
					{
						this.ResetText();
						this._player.RawSetName(this._player.Data.PlayerName);
					}
					else
					{
						string text = this._player.Data.PlayerName;
						Utils.GetHashPuid(this._player);
						string value = Utils.GetPlatformName(this._player, true);
						string value3;
						string value2 = this.ValidateFriendCode(out value3);
						bool streamerMode = DataManager.Settings.Gameplay.StreamerMode;
						if (streamerMode)
						{
							value = this._cachedTranslations.PlatformHidden;
						}
						this.SetPlayerOutline(this._sbTag);
						bool flag4 = GameState.IsInGame && GameState.IsLobby && !GameState.IsFreePlay;
						if (flag4)
						{
							this.SetLobbyInfo(ref text, betterData, this._sbTag);
							StringBuilder sbTagTop = this._sbTagTop;
							StringBuilder stringBuilder = sbTagTop;
							StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, sbTagTop);
							appendInterpolatedStringHandler.AppendLiteral("<color=#9e9e9e>");
							appendInterpolatedStringHandler.AppendFormatted(value);
							appendInterpolatedStringHandler.AppendLiteral("</color>+++");
							StringBuilder stringBuilder2 = stringBuilder.Append(ref appendInterpolatedStringHandler);
							StringBuilder stringBuilder3 = stringBuilder2;
							StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler2 = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
							appendInterpolatedStringHandler2.AppendLiteral("<color=#ffd829>Lv: ");
							appendInterpolatedStringHandler2.AppendFormatted<uint>(this._player.Data.PlayerLevel + 1U);
							appendInterpolatedStringHandler2.AppendLiteral("</color>+++");
							stringBuilder3.Append(ref appendInterpolatedStringHandler2);
							stringBuilder2 = this._sbTagBottom;
							StringBuilder stringBuilder4 = stringBuilder2;
							appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(19, 2, stringBuilder2);
							appendInterpolatedStringHandler.AppendLiteral("<color=");
							appendInterpolatedStringHandler.AppendFormatted(value3);
							appendInterpolatedStringHandler.AppendLiteral(">");
							appendInterpolatedStringHandler.AppendFormatted(value2);
							appendInterpolatedStringHandler.AppendLiteral("</color>+++");
							stringBuilder4.Append(ref appendInterpolatedStringHandler);
						}
						else
						{
							bool flag5 = (GameState.IsInGame || GameState.IsFreePlay) && !GameState.IsHideNSeek;
							if (flag5)
							{
								this.SetInGameInfo(this._sbTagTop);
							}
						}
						bool flag6 = !this._player.IsInShapeshift();
						if (flag6)
						{
							bool flag7 = this._player.IsImpostorTeammate();
							if (flag7)
							{
								text = text.ToColor(Colors.ImpostorRed);
							}
							this._player.RawSetName(text);
						}
						else
						{
							NetworkedPlayerInfo networkedPlayerInfo = Utils.PlayerDataFromPlayerId(this._player.shapeshiftTargetPlayerId);
							ExtendedPlayerInfo extendedPlayerInfo = networkedPlayerInfo.BetterData();
							string text2 = ((extendedPlayerInfo != null) ? extendedPlayerInfo.RealName : null) ?? networkedPlayerInfo.PlayerName;
							bool flag8 = this._player.IsImpostorTeammate();
							if (flag8)
							{
								text2 = text2.ToColor(Colors.ImpostorRed);
							}
							bool flag9 = networkedPlayerInfo != null;
							if (flag9)
							{
								this._player.RawSetName(text2);
							}
						}
						PlayerInfoDisplay.UpdateTextIfChanged(this._topText, this._sbTagTop, ref this._lastTopText);
						PlayerInfoDisplay.UpdateTextIfChanged(this._bottomText, this._sbTagBottom, ref this._lastBottomText);
						PlayerInfoDisplay.UpdateTextIfChanged(this._infoText, this._sbTag, ref this._lastInfoText);
					}
				}
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000CDC4 File Offset: 0x0000AFC4
		private static void UpdateTextIfChanged(TextMeshPro textMesh, StringBuilder sb, ref string lastValue)
		{
			bool flag = textMesh == null;
			if (!flag)
			{
				string text = Utils.FormatInfo(sb);
				bool flag2 = text != lastValue;
				if (flag2)
				{
					bool flag3 = textMesh != null;
					if (flag3)
					{
						textMesh.SetText(text, true);
					}
					lastValue = text;
				}
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000CE10 File Offset: 0x0000B010
		private string ValidateFriendCode(out string color)
		{
			color = "#FFFFFF";
			PlayerControl player = this._player;
			bool flag = ((player != null) ? player.Data : null) == null;
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				string text = this._player.Data.FriendCode;
				bool flag2 = !string.IsNullOrEmpty(text) && PlayerInfoDisplay._friendCodePattern.IsMatch(text) && PlayerInfoDisplay._hashtagPattern.IsMatch(text) && !text.Contains(' ');
				bool flag3 = flag2;
				if (flag3)
				{
					int length = Regex.Replace(text, "^#[0-9]{4}$", string.Empty).Length;
					bool flag4 = length > 10 || length < 5;
					flag2 = flag4;
				}
				bool flag5 = !flag2;
				color = (flag5 ? "#00f7ff" : "#ff0000");
				bool flag6 = string.IsNullOrEmpty(text);
				if (flag6)
				{
					text = this._cachedTranslations.NoFriendCode;
					color = "#ff0000";
					this._TryKick();
				}
				else
				{
					bool flag7 = !flag5;
					if (flag7)
					{
						this._TryKick();
					}
				}
				bool streamerMode = DataManager.Settings.Gameplay.StreamerMode;
				if (streamerMode)
				{
					text = new string('*', text.Length);
				}
				result = text.Trim();
			}
			return result;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000CF50 File Offset: 0x0000B150
		[HideFromIl2Cpp]
		private void SetPlayerOutline(StringBuilder sbTag)
		{
			PlayerControl player = this._player;
			bool flag = ((player != null) ? player.Data : null) == null;
			if (!flag)
			{
				Utils.GetHashPuid(this._player);
				string friendCode = this._player.Data.FriendCode;
				Color color = this._player.cosmetics.currentBodySprite.BodySprite.material.GetColor("_OutlineColor");
				bool flag2 = PlayerInfoDisplay.ContainsPlayerData(BetterDataManager.BetterDataFile.SickoData, this._player.Data);
				if (flag2)
				{
					StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, sbTag);
					appendInterpolatedStringHandler.AppendLiteral("<color=#00f583>");
					appendInterpolatedStringHandler.AppendFormatted(this._cachedTranslations.SickoUser);
					appendInterpolatedStringHandler.AppendLiteral("</color>+++");
					sbTag.Append(ref appendInterpolatedStringHandler);
					this._player.SetOutlineByHex(true, "#00f583");
				}
				else
				{
					bool flag3 = PlayerInfoDisplay.ContainsPlayerData(BetterDataManager.BetterDataFile.AUMData, this._player.Data);
					if (flag3)
					{
						StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler2 = new StringBuilder.AppendInterpolatedStringHandler(26, 1, sbTag);
						appendInterpolatedStringHandler2.AppendLiteral("<color=#4f0000>");
						appendInterpolatedStringHandler2.AppendFormatted(this._cachedTranslations.AUMUser);
						appendInterpolatedStringHandler2.AppendLiteral("</color>+++");
						sbTag.Append(ref appendInterpolatedStringHandler2);
						this._player.SetOutlineByHex(true, "#4f0000");
					}
					else
					{
						bool flag4 = PlayerInfoDisplay.ContainsPlayerData(BetterDataManager.BetterDataFile.KNData, this._player.Data);
						if (flag4)
						{
							StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler3 = new StringBuilder.AppendInterpolatedStringHandler(26, 1, sbTag);
							appendInterpolatedStringHandler3.AppendLiteral("<color=#8731e7>");
							appendInterpolatedStringHandler3.AppendFormatted(this._cachedTranslations.KNUser);
							appendInterpolatedStringHandler3.AppendLiteral("</color>+++");
							sbTag.Append(ref appendInterpolatedStringHandler3);
							this._player.SetOutlineByHex(true, "#8731e7");
						}
						else
						{
							bool flag5 = PlayerInfoDisplay.ContainsPlayerData(BetterDataManager.BetterDataFile.CheatData, this._player.Data);
							if (flag5)
							{
								StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler4 = new StringBuilder.AppendInterpolatedStringHandler(26, 1, sbTag);
								appendInterpolatedStringHandler4.AppendLiteral("<color=#fc0000>");
								appendInterpolatedStringHandler4.AppendFormatted(this._cachedTranslations.KnownCheater);
								appendInterpolatedStringHandler4.AppendLiteral("</color>+++");
								sbTag.Append(ref appendInterpolatedStringHandler4);
								this._player.SetOutlineByHex(true, "#fc0000");
							}
							else
							{
								bool flag6 = PlayerInfoDisplay._cachedColors.Any((KeyValuePair<string, Color32> kvp) => color == kvp.Value);
								if (flag6)
								{
									this._player.SetOutline(false, null);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000D1EC File Offset: 0x0000B3EC
		[HideFromIl2Cpp]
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

		// Token: 0x06000198 RID: 408 RVA: 0x0000D250 File Offset: 0x0000B450
		[HideFromIl2Cpp]
		private void SetLobbyInfo(ref string newName, ExtendedPlayerInfo betterData, StringBuilder sbTag)
		{
			bool flag = betterData == null;
			if (!flag)
			{
				bool flag2 = this._player.IsHost() && BAUPlugin.LobbyPlayerInfo.Value;
				if (flag2)
				{
					newName = this._player.GetPlayerNameAndColor();
				}
				bool flag3 = (this._player.IsLocalPlayer() || betterData.IsBetterUser) && !GameState.IsInGamePlay;
				if (flag3)
				{
					string arg = (betterData.IsVerifiedBetterUser || this._player.IsLocalPlayer()) ? "✓ " : "";
					sbTag.AppendFormat("<color=#0dff00>{1}{0}</color>+++", this._cachedTranslations.BetterUser, arg);
				}
				StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, sbTag);
				appendInterpolatedStringHandler.AppendLiteral("<color=#b554ff>ID: ");
				appendInterpolatedStringHandler.AppendFormatted<byte>(this._player.PlayerId);
				appendInterpolatedStringHandler.AppendLiteral("</color>+++");
				sbTag.Append(ref appendInterpolatedStringHandler);
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000D340 File Offset: 0x0000B540
		[HideFromIl2Cpp]
		private void SetInGameInfo(StringBuilder sbTagTop)
		{
			bool flag = this._player.IsImpostorTeammate() || this._player.IsLocalPlayer() || (!PlayerControl.LocalPlayer.IsAlive() && !PlayerControl.LocalPlayer.Is((RoleTypes)3));
			if (flag)
			{
				string text = this._player.GetRoleName().ToColor(this._player.Data.Role.TeamColor);
				bool flag2 = !this._player.IsImpostorTeam() && this._player.myTasks.Count > 0;
				if (flag2)
				{
					int num = 0;
					foreach (NetworkedPlayerInfo.TaskInfo taskInfo in this._player.Data.Tasks)
					{
						bool complete = taskInfo.Complete;
						if (complete)
						{
							num++;
						}
					}
					string str = text;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
					defaultInterpolatedStringHandler.AppendLiteral(" <color=#cbcbcb>(");
					defaultInterpolatedStringHandler.AppendFormatted<int>(num);
					defaultInterpolatedStringHandler.AppendLiteral("/");
					defaultInterpolatedStringHandler.AppendFormatted<int>(this._player.Data.Tasks.Count);
					defaultInterpolatedStringHandler.AppendLiteral(")</color>");
					text = str + defaultInterpolatedStringHandler.ToStringAndClear();
				}
				sbTagTop.Append(text + "+++");
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000D4A0 File Offset: 0x0000B6A0
		private void UpdatePlayerHighlight()
		{
			this.SetPlayerOutline(new StringBuilder(32));
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000D4B4 File Offset: 0x0000B6B4
		private void UpdateColorBlindTextPosition()
		{
			TextMeshPro colorBlindText = this._player.cosmetics.colorBlindText;
			bool flag = !colorBlindText.enabled;
			if (!flag)
			{
				bool flag2 = !this._player.onLadder && !this._player.MyPhysics.Animations.IsPlayingAnyLadderAnimation();
				if (flag2)
				{
					colorBlindText.transform.localPosition = new Vector3(0f, -1.3f, 0.4999f);
				}
				else
				{
					colorBlindText.transform.localPosition = new Vector3(0f, -1.5f, 0.4999f);
				}
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000D554 File Offset: 0x0000B754
		private void _TryKick()
		{
			bool flag = GameState.IsHost && BetterGameSettings.InvalidFriendCode.GetBool();
			if (flag)
			{
				string setReasonInfo = string.Format(Translator.GetString("AntiCheat.KickMessage", null, false, true, false), Translator.GetString("AntiCheat.ByAntiCheat", null, false, true, false), Translator.GetString("AntiCheat.Reason.InvalidFriendCode", null, false, true, false));
				this._player.Kick(true, setReasonInfo, true, false, false);
			}
		}

		// Token: 0x040000D2 RID: 210
		protected PlayerControl _player;

		// Token: 0x040000D3 RID: 211
		protected TextMeshPro _nameText;

		// Token: 0x040000D4 RID: 212
		protected TextMeshPro _topText;

		// Token: 0x040000D5 RID: 213
		protected TextMeshPro _bottomText;

		// Token: 0x040000D6 RID: 214
		protected TextMeshPro _infoText;

		// Token: 0x040000D7 RID: 215
		private StringBuilder _sbTag = new StringBuilder(64);

		// Token: 0x040000D8 RID: 216
		private StringBuilder _sbTagTop = new StringBuilder(64);

		// Token: 0x040000D9 RID: 217
		private StringBuilder _sbTagBottom = new StringBuilder(64);

		// Token: 0x040000DA RID: 218
		private string _lastTopText = "";

		// Token: 0x040000DB RID: 219
		private string _lastBottomText = "";

		// Token: 0x040000DC RID: 220
		private string _lastInfoText = "";

		// Token: 0x040000DD RID: 221
		private int _lastUpdateFrame;

		// Token: 0x040000DE RID: 222
		private static readonly Dictionary<string, Color32> _cachedColors = new Dictionary<string, Color32>
		{
			{
				"#00f583",
				Utils.HexToColor32("#00f583")
			},
			{
				"#4f0000",
				Utils.HexToColor32("#4f0000")
			},
			{
				"#fc0000",
				Utils.HexToColor32("#fc0000")
			},
			{
				"#8731e7",
				Utils.HexToColor32("#8731e7")
			}
		};

		// Token: 0x040000DF RID: 223
		private static readonly Regex _friendCodePattern = new Regex("^[a-zA-Z0-9#]+$", RegexOptions.Compiled);

		// Token: 0x040000E0 RID: 224
		private static readonly Regex _hashtagPattern = new Regex("^#[0-9]{4}$", RegexOptions.Compiled);

		// Token: 0x040000E1 RID: 225
		private PlayerInfoDisplay.CachedTranslations _cachedTranslations = new PlayerInfoDisplay.CachedTranslations();

		// Token: 0x02000138 RID: 312
		
		private class CachedTranslations
		{
			// Token: 0x0400022D RID: 557
			internal readonly string Loading = Translator.GetString("Player.Loading", null, false, true, false);

			// Token: 0x0400022E RID: 558
			internal readonly string PlatformHidden = Translator.GetString("Player.PlatformHidden", null, false, true, false);

			// Token: 0x0400022F RID: 559
			internal readonly string BetterUser = Translator.GetString("Player.BetterUser", null, false, true, false);

			// Token: 0x04000230 RID: 560
			internal readonly string NoFriendCode = Translator.GetString("Player.NoFriendCode", null, false, true, false);

			// Token: 0x04000231 RID: 561
			internal readonly string SickoUser = Translator.GetString("Player.SickoUser", null, false, true, false);

			// Token: 0x04000232 RID: 562
			internal readonly string AUMUser = Translator.GetString("Player.AUMUser", null, false, true, false);

			// Token: 0x04000233 RID: 563
			internal readonly string KNUser = Translator.GetString("Player.KNUser", null, false, true, false);

			// Token: 0x04000234 RID: 564
			internal readonly string KnownCheater = Translator.GetString("Player.KnownCheater", null, false, true, false);
		}
	}
}
