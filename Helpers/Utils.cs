using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using AmongUs.Data;
using BetterAmongUs.Modules;
using Il2CppSystem.Collections.Generic;
using InnerNet;
using UnityEngine;
using UnityEngine.Networking;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000CC RID: 204
	
	
	internal static class Utils
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x0001C288 File Offset: 0x0001A488
		internal static string Size(this string str, float size)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
			defaultInterpolatedStringHandler.AppendLiteral("<size=");
			defaultInterpolatedStringHandler.AppendFormatted<float>(size);
			defaultInterpolatedStringHandler.AppendLiteral("%>");
			defaultInterpolatedStringHandler.AppendFormatted(str);
			defaultInterpolatedStringHandler.AppendLiteral("</size>");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001C2E4 File Offset: 0x0001A4E4
		internal static string RemoveSizeHtmlText(string text)
		{
			text = Regex.Replace(text, "<size=[^>]*>", "", RegexOptions.IgnoreCase);
			text = Regex.Replace(text, "</size>", "", RegexOptions.IgnoreCase);
			text = Regex.Replace(text, "{[^}]*}", "");
			text = text.Replace("\n", " ").Replace("\r", " ").Trim();
			return text;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001C358 File Offset: 0x0001A558
		internal static string FormatInfo(StringBuilder source)
		{
			bool flag = source.Length == 0;
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in source.ToString().Split(new string[]
				{
					"+++"
				}, StringSplitOptions.None))
				{
					bool flag2 = !string.IsNullOrEmpty(Utils.RemoveHtmlText(text));
					if (flag2)
					{
						stringBuilder.Append(text).Append(" - ");
					}
				}
				result = stringBuilder.ToString().TrimEnd(" - ".ToCharArray());
			}
			return result;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001C3FC File Offset: 0x0001A5FC
		internal static string RemoveHtmlText(string text)
		{
			text = Regex.Replace(text, "<[^>]*>", "");
			text = Regex.Replace(text, "{[^}]*}", "");
			text = text.Replace("\n", " ").Replace("\r", " ");
			text = text.Trim();
			return text;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0001C45C File Offset: 0x0001A65C
		internal static bool IsHtmlText(string text)
		{
			return Regex.IsMatch(text, "<[^>]*>") || Regex.IsMatch(text, "{[^}]*}") || text.Contains("\n") || text.Contains("\r");
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0001C4A4 File Offset: 0x0001A6A4
		internal static bool IsInternetAvailable()
		{
			NetworkReachability internetReachability = Application.internetReachability;
			bool flag = false;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				UnityWebRequest unityWebRequest = null;
				bool flag2;
				try
				{
					unityWebRequest = UnityWebRequest.Get("http://clients3.google.com/generate_204");
					unityWebRequest.SendWebRequest();
					while (!unityWebRequest.isDone)
					{
					}
					flag2 = (unityWebRequest.result == UnityEngine.Networking.UnityWebRequest.Result.Success && unityWebRequest.responseCode == 204L);
				}
				catch
				{
					flag2 = false;
				}
				finally
				{
					bool flag3 = unityWebRequest != null;
					if (flag3)
					{
						unityWebRequest.Dispose();
					}
				}
				result = flag2;
			}
			return result;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001C548 File Offset: 0x0001A748
		internal static ClientData ClientFromClientId(int clientId)
		{
			return AmongUsClient.Instance.allClients.FirstOrDefaultIl2Cpp((ClientData cd) => cd.Id == clientId);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001C584 File Offset: 0x0001A784
		internal static NetworkedPlayerInfo PlayerDataFromPlayerId(int playerId)
		{
			return GameData.Instance.AllPlayers.FirstOrDefaultIl2Cpp((NetworkedPlayerInfo data) => (int)data.PlayerId == playerId);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001C5C0 File Offset: 0x0001A7C0
		internal static NetworkedPlayerInfo PlayerDataFromClientId(int clientId)
		{
			return GameData.Instance.AllPlayers.FirstOrDefaultIl2Cpp((NetworkedPlayerInfo data) => data.ClientId == clientId);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0001C5FC File Offset: 0x0001A7FC
		internal static NetworkedPlayerInfo PlayerDataFromFriendCode(string friendCode)
		{
			return GameData.Instance.AllPlayers.FirstOrDefaultIl2Cpp((NetworkedPlayerInfo data) => data.FriendCode == friendCode);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001C638 File Offset: 0x0001A838
		internal static PlayerControl PlayerFromPlayerId(int playerId)
		{
			return BAUPlugin.AllPlayerControls.FirstOrDefault((PlayerControl player) => (int)player.PlayerId == playerId);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001C670 File Offset: 0x0001A870
		internal static PlayerControl PlayerFromClientId(int clientId)
		{
			return BAUPlugin.AllPlayerControls.FirstOrDefault((PlayerControl player) => player.GetClientId() == clientId);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0001C6A8 File Offset: 0x0001A8A8
		internal static PlayerControl PlayerFromNetId(uint netId)
		{
			return BAUPlugin.AllPlayerControls.FirstOrDefault((PlayerControl player) => player.NetId == netId);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0001C6E0 File Offset: 0x0001A8E0
		internal static void AddChatPrivate(string text, string overrideName = "", bool setRight = false)
		{
			bool flag = !GameState.IsInGame;
			if (!flag)
			{
				HudManager instance = DestroyableSingleton<HudManager>.Instance;
				ChatController chatController = (instance != null) ? instance.Chat : null;
				bool flag2 = chatController == null;
				if (!flag2)
				{
					PlayerControl localPlayer = PlayerControl.LocalPlayer;
					NetworkedPlayerInfo networkedPlayerInfo = (localPlayer != null) ? localPlayer.Data : null;
					bool flag3 = networkedPlayerInfo == null;
					if (!flag3)
					{
						ChatBubble pooledBubble = chatController.GetPooledBubble();
						string text2 = "<color=#ffffff><b>(<color=#00ff44>" + Translator.GetString("SystemMessage", null, false, true, false) + "</color>)</b><size=0%>IsCommand</size>";
						bool flag4 = !string.IsNullOrEmpty(overrideName);
						if (flag4)
						{
							text2 = overrideName + "<size=0%>IsCommand</size>";
						}
						try
						{
							pooledBubble.transform.SetParent(chatController.scroller.Inner);
							pooledBubble.transform.localScale = Vector3.one;
							pooledBubble.SetCosmetics(networkedPlayerInfo);
							pooledBubble.gameObject.transform.Find("PoolablePlayer").gameObject.SetActive(false);
							pooledBubble.ColorBlindName.gameObject.SetActive(false);
							bool flag5 = !setRight;
							if (flag5)
							{
								pooledBubble.SetLeft();
								pooledBubble.gameObject.transform.Find("NameText (TMP)").transform.localPosition += new Vector3(-0.7f, 0f);
								pooledBubble.gameObject.transform.Find("ChatText (TMP)").transform.localPosition += new Vector3(-0.7f, 0f);
							}
							else
							{
								pooledBubble.SetRight();
							}
							chatController.SetChatBubbleName(pooledBubble, networkedPlayerInfo, false, false, PlayerNameColor.Get(networkedPlayerInfo), null);
							pooledBubble.SetText(text);
							pooledBubble.AlignChildren();
							chatController.AlignAllBubbles();
							pooledBubble.NameText.text = text2;
							bool flag6 = !chatController.IsOpenOrOpening && chatController.notificationRoutine == null;
							if (flag6)
							{
								chatController.notificationRoutine = chatController.StartCoroutine(chatController.BounceDot());
							}
							SoundManager.Instance.PlaySound(chatController.messageSound, false, 1f, null).pitch = 0.5f + (float)networkedPlayerInfo.PlayerId / 15f;
						}
						catch
						{
						}
					}
				}
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0001C960 File Offset: 0x0001AB60
		internal static bool SystemTypeIsSabotage(SystemTypes type)
		{
			bool flag = (int)type <= 8;
			if (flag)
			{
				bool flag2 = type != (SystemTypes)3 && (int)type - 7 > 1;
				if (flag2)
				{
					goto IL_43;
				}
			}
			else
			{
				bool flag3 = type != (SystemTypes)14 && type != (SystemTypes)21 && (int)type - 57 > 1;
				if (flag3)
				{
					goto IL_43;
				}
			}
			return true;
			IL_43:
			return false;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001C9B8 File Offset: 0x0001ABB8
		internal static bool SystemTypeIsSabotage(int typeNum)
		{
			return Utils.SystemTypeIsSabotage((int)((byte)typeNum));
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0001C9D4 File Offset: 0x0001ABD4
		internal static string GetHashPuid(PlayerControl player)
		{
			bool flag = player != null;
			if (flag)
			{
				NetworkedPlayerInfo data = player.Data;
				bool flag2 = ((data != null) ? data.Puid : null) != null;
				if (flag2)
				{
					return player.Data.Puid.GetHashStr();
				}
			}
			return "";
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0001CA2C File Offset: 0x0001AC2C
		internal static string GetHashStr(this string str)
		{
			bool flag = string.IsNullOrEmpty(str);
			string result;
			if (flag)
			{
				result = "";
			}
			else
			{
				string text3;
				using (SHA256 sha = SHA256.Create())
				{
					string text = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(str))).Replace("-", "").ToLower();
					string str2 = text.Substring(0, 5);
					string text2 = text;
					int length = text2.Length;
					int num = length - 4;
					text3 = str2 + text2.Substring(num, length - num);
				}
				result = text3;
			}
			return result;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0001CAD8 File Offset: 0x0001ACD8
		internal static ushort GetHashUInt16(string input)
		{
			bool flag = string.IsNullOrEmpty(input);
			ushort result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				result = (ushort)((int)BitConverter.ToUInt16(SHA256.HashData(Encoding.UTF8.GetBytes(input)), 0) % 65536);
			}
			return result;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0001CB18 File Offset: 0x0001AD18
		internal static string GetTeamHexColor(RoleTeamTypes team)
		{
			bool flag = team != (RoleTeamTypes)1;
			string result;
			if (flag)
			{
				result = "#8cffff";
			}
			else
			{
				result = "#f00202";
			}
			return result;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001CB44 File Offset: 0x0001AD44
		internal static string Color32ToHex(Color32 color)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 4);
			defaultInterpolatedStringHandler.AppendLiteral("#");
			defaultInterpolatedStringHandler.AppendFormatted<byte>(color.r, "X2");
			defaultInterpolatedStringHandler.AppendFormatted<byte>(color.g, "X2");
			defaultInterpolatedStringHandler.AppendFormatted<byte>(color.b, "X2");
			defaultInterpolatedStringHandler.AppendFormatted<int>(255, "X2");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001CBC0 File Offset: 0x0001ADC0
		internal static Color HexToColor32(string hex)
		{
			bool flag = hex.StartsWith("#");
			if (flag)
			{
				string text = hex;
				hex = text.Substring(1, text.Length - 1);
			}
			byte b = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
			byte b2 = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
			byte b3 = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
			return new Color32(b, b2, b3, byte.MaxValue);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001CC48 File Offset: 0x0001AE48
		
		internal static Color LerpColor( Color[] colors, ValueTuple<float, float> lerpRange, float t, bool reverse = false)
		{
			float num = Mathf.InverseLerp(lerpRange.Item1, lerpRange.Item2, t);
			bool flag = colors.Length == 1;
			Color result;
			if (flag)
			{
				result = colors[0];
			}
			else
			{
				if (reverse)
				{
					Array.Reverse<Color>(colors);
				}
				bool flag2 = num <= 0f;
				if (flag2)
				{
					result = colors[0];
				}
				else
				{
					bool flag3 = num >= 1f;
					if (flag3)
					{
						result = colors[colors.Length - 1];
					}
					else
					{
						float num2 = 1f / (float)(colors.Length - 1);
						int num3 = (int)(num / num2);
						float num4 = (num - (float)num3 * num2) / num2;
						result = Color.Lerp(colors[num3], colors[num3 + 1], num4);
					}
				}
			}
			return result;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001CD0C File Offset: 0x0001AF0C
		internal static void DisconnectAccountFromOnline(bool apiError = false)
		{
			bool isInGame = GameState.IsInGame;
			if (isInGame)
			{
				AmongUsClient.Instance.ExitGame(0);
			}
			DataManager.Player.Account.LoginStatus = 0;
			DataManager.Player.Save();
			if (apiError)
			{
				Utils.ShowPopUp(Translator.GetString("DataBaseConnect.InitFailure", null, false, true, false), true);
			}
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0001CD6C File Offset: 0x0001AF6C
		internal static void SettingsChangeNotifier(int id, string text, bool playSound = true)
		{
			NotificationPopper notifier = DestroyableSingleton<HudManager>.Instance.Notifier;
			bool flag = notifier.lastMessageKey == id && notifier.activeMessages.Count > 0;
			if (flag)
			{
				Il2CppSystem.Collections.Generic.List<LobbyNotificationMessage> activeMessages = notifier.activeMessages;
				activeMessages[activeMessages.Count - 1].UpdateMessage(text);
			}
			else
			{
				notifier.lastMessageKey = id;
				LobbyNotificationMessage newMessage = UnityEngine.Object.Instantiate<LobbyNotificationMessage>(notifier.notificationMessageOrigin, Vector3.zero, Quaternion.identity, notifier.transform);
				newMessage.transform.localPosition = new Vector3(0f, 0f, -2f);
				newMessage.SetUp(text, notifier.settingsChangeSprite, notifier.settingsChangeColor, (Action)delegate()
				{
					notifier.OnMessageDestroy(newMessage);
				});
				notifier.ShiftMessages();
				notifier.AddMessageToQueue(newMessage);
			}
			if (playSound)
			{
				SoundManager.Instance.PlaySoundImmediate(notifier.settingsChangeSound, false, 1f, 1f, null);
			}
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0001CEEC File Offset: 0x0001B0EC
		internal static void DisconnectSelf(string reason, bool showReason = true)
		{
			AmongUsClient.Instance.ExitGame(0);
			Action action2 = null;
			new LateTask(delegate()
			{
				SceneChanger.ChangeScene("MainMenu");
				bool showReason2 = showReason;
				if (showReason2)
				{
					Action action;
					bool flag = (action = action2) == null;
					if (flag)
					{
						action = (action2 = delegate()
						{
							string value = "<color=#ebbd34>----------------------------------------------------------------------------------------------</color>";
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 3);
							defaultInterpolatedStringHandler.AppendFormatted(value);
							defaultInterpolatedStringHandler.AppendLiteral("\n\n\n<size=150%>");
							defaultInterpolatedStringHandler.AppendFormatted(reason);
							defaultInterpolatedStringHandler.AppendLiteral("</size>\n\n\n");
							defaultInterpolatedStringHandler.AppendFormatted(value);
							Utils.ShowPopUp(defaultInterpolatedStringHandler.ToStringAndClear(), false);
						});
					}
					new LateTask(action, 0.1f, "DisconnectSelf 2", true);
				}
			}, 0.2f, "DisconnectSelf 1", true);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0001CF3E File Offset: 0x0001B13E
		internal static void ShowPopUp(string text, bool enableWordWrapping = false)
		{
			DestroyableSingleton<DisconnectPopup>.Instance.gameObject.SetActive(true);
			DestroyableSingleton<DisconnectPopup>.Instance._textArea.enableWordWrapping = enableWordWrapping;
			DestroyableSingleton<DisconnectPopup>.Instance._textArea.text = text;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001CF74 File Offset: 0x0001B174
		internal static Sprite LoadSprite(string path, float pixelsPerUnit = 1f)
		{
			Sprite result;
			try
			{
				string key = path + pixelsPerUnit.ToString();
				Sprite sprite;
				bool flag = Utils.CachedSprites.TryGetValue(key, out sprite);
				if (flag)
				{
					result = sprite;
				}
				else
				{
					Texture2D texture2D = Utils.LoadTextureFromResources(path);
					bool flag2 = texture2D == null;
					if (flag2)
					{
						result = null;
					}
					else
					{
						sprite = Sprite.Create(texture2D, new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), new Vector2(0.5f, 0.5f), pixelsPerUnit);
						sprite.hideFlags |= (HideFlags)61;
						result = (Utils.CachedSprites[key] = sprite);
					}
				}
			}
			catch (System.Exception ex)
			{
				Logger.Error(ex, "Error", false, true);
				result = null;
			}
			return result;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0001D054 File Offset: 0x0001B254
		internal static Texture2D LoadTextureFromResources(string path)
		{
			Texture2D result;
			try
			{
				Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(path);
				bool flag = manifestResourceStream == null;
				if (flag)
				{
					result = null;
				}
				else
				{
					Texture2D texture2D = new Texture2D(1, 1, TextureFormat.RGBA32, false);
					using (MemoryStream memoryStream = new MemoryStream())
					{
						manifestResourceStream.CopyTo(memoryStream);
						bool flag2 = !ImageConversion.LoadImage(texture2D, memoryStream.ToArray(), false);
						if (flag2)
						{
							return null;
						}
					}
					result = texture2D;
				}
			}
			catch (System.Exception ex)
			{
				Logger.Error(ex, "Error", false, true);
				result = null;
			}
			return result;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001D10C File Offset: 0x0001B30C
		internal static string GetPlatformName(PlayerControl player, bool useTag = false)
		{
			bool flag = player == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				ClientData client = player.GetClient();
				flag2 = (((client != null) ? client.PlatformData : null) != null);
			}
			bool flag3 = !flag2;
			string result;
			if (flag3)
			{
				result = string.Empty;
			}
			else
			{
				result = Utils.GetPlatformName(player.GetClient().PlatformData.Platform, useTag);
			}
			return result;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001D174 File Offset: 0x0001B374
		internal static string GetPlatformName(Platforms platform, bool useTag = false)
		{
			ValueTuple<string, string> valueTuple;
			switch (platform)
			{
			case (Platforms)0:
				valueTuple = new ValueTuple<string, string>("None", "");
				break;
			case (Platforms)1:
				valueTuple = new ValueTuple<string, string>("Epic Games", "PC");
				break;
			case (Platforms)2:
				valueTuple = new ValueTuple<string, string>("Steam", "PC");
				break;
			case (Platforms)3:
				valueTuple = new ValueTuple<string, string>("Mac OS", "PC");
				break;
			case (Platforms)4:
				valueTuple = new ValueTuple<string, string>("Microsoft Store", "PC");
				break;
			case (Platforms)5:
				valueTuple = new ValueTuple<string, string>("Itch.io", "PC");
				break;
			case (Platforms)6:
				valueTuple = new ValueTuple<string, string>("IPhone", "Mobile");
				break;
			case (Platforms)7:
				valueTuple = new ValueTuple<string, string>("Android", "Mobile");
				break;
			case (Platforms)8:
				valueTuple = new ValueTuple<string, string>("Switch", "Console");
				break;
			case (Platforms)9:
				valueTuple = new ValueTuple<string, string>("Xbox", "Console");
				break;
			case (Platforms)10:
				valueTuple = new ValueTuple<string, string>("Playstation", "Console");
				break;
			default:
				valueTuple = new ValueTuple<string, string>(string.Empty, string.Empty);
				break;
			}
			ValueTuple<string, string> valueTuple2 = valueTuple;
			string item = valueTuple2.Item1;
			string item2 = valueTuple2.Item2;
			bool flag = string.IsNullOrEmpty(item);
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				bool flag2 = !useTag || string.IsNullOrEmpty(item2);
				if (flag2)
				{
					result = item;
				}
				else
				{
					result = item2 + ": " + item;
				}
			}
			return result;
		}

		// Token: 0x04000162 RID: 354
		internal static System.Collections.Generic.Dictionary<string, Sprite> CachedSprites = new System.Collections.Generic.Dictionary<string, Sprite>();
	}
}
