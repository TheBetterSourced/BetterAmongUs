using System;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Data;
using BetterAmongUs.Data.Json;
using BetterAmongUs.Modules;
using BetterAmongUs.Mono;
using BetterAmongUs.Network;
using BetterAmongUs.Patches.Gameplay.Player;
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using InnerNet;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000C9 RID: 201
	
	
	internal static class PlayerControlHelper
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x0001B28C File Offset: 0x0001948C
		internal static ClientData GetClient(this PlayerControl player)
		{
			AmongUsClient instance = AmongUsClient.Instance;
			bool flag = ((instance != null) ? instance.allClients : null) == null || player == null;
			ClientData result;
			if (flag)
			{
				result = null;
			}
			else
			{
				foreach (ClientData clientData in AmongUsClient.Instance.allClients)
				{
					bool flag2 = clientData == null;
					byte? b;
					if (flag2)
					{
						b = null;
					}
					else
					{
						PlayerControl character = clientData.Character;
						b = ((character != null) ? new byte?(character.PlayerId) : null);
					}
					byte? b2 = b;
					int? num = (b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null;
					int playerId = (int)player.PlayerId;
					bool flag3 = num.GetValueOrDefault() == playerId & num != null;
					if (flag3)
					{
						return clientData;
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001B390 File Offset: 0x00019590
		internal static int GetClientId(this PlayerControl player)
		{
			bool flag = player == null;
			int? num;
			if (flag)
			{
				num = null;
			}
			else
			{
				ClientData client = player.GetClient();
				num = ((client != null) ? new int?(client.Id) : null);
			}
			int? num2 = num;
			return num2.GetValueOrDefault(-1);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001B3EC File Offset: 0x000195EC
		internal static string GetPlayerNameAndColor(this PlayerControl player)
		{
			bool flag = ((player != null) ? player.Data : null) == null;
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				string text;
				try
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
					defaultInterpolatedStringHandler.AppendLiteral("<color=");
					defaultInterpolatedStringHandler.AppendFormatted(Utils.Color32ToHex(Palette.PlayerColors[player.Data.DefaultOutfit.ColorId]));
					defaultInterpolatedStringHandler.AppendLiteral(">");
					defaultInterpolatedStringHandler.AppendFormatted(player.Data.PlayerName);
					defaultInterpolatedStringHandler.AppendLiteral("</color>");
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				catch
				{
					text = player.Data.PlayerName;
				}
				result = text;
			}
			return result;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0001B4C0 File Offset: 0x000196C0
		internal static bool DataIsCollected(this PlayerControl player)
		{
			bool flag = player == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = player.isDummy || GameState.IsLocalGame;
				if (flag2)
				{
					result = true;
				}
				else
				{
					string @string = Translator.GetString("Player.Loading", null, false, true, false);
					CosmeticsLayer cosmetics = player.cosmetics;
					bool flag3 = cosmetics == null;
					string text;
					if (flag3)
					{
						text = null;
					}
					else
					{
						TextMeshPro nameText = cosmetics.nameText;
						text = ((nameText != null) ? nameText.text : null);
					}
					string text2 = text;
					result = (!(text2 == "???") && !(text2 == "Player") && !(text2 == @string) && !string.IsNullOrEmpty(text2) && !(player.Data == null) && player.CurrentOutfit != null && player.CurrentOutfit.ColorId != -1);
				}
			}
			return result;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0001B5A8 File Offset: 0x000197A8
		internal static void Kick(this PlayerControl player, bool ban = false, string setReasonInfo = "", bool AntiCheatBan = false, bool bypassDataCheck = false, bool forceBan = false)
		{
			bool flag = ban || forceBan;
			bool flag2 = !GameState.IsHost || player.IsLocalPlayer() || (!player.DataIsCollected() && !bypassDataCheck) || player.IsHost() || player.isDummy;
			if (!flag2)
			{
				if (AntiCheatBan)
				{
					bool flag3 = BetterGameSettings.WhenCheating.GetStringValue() == 0 && !forceBan;
					if (flag3)
					{
						return;
					}
					flag = ((flag && BetterGameSettings.WhenCheating.GetStringValue() == 2) || forceBan);
				}
				bool flag4 = setReasonInfo != "";
				if (flag4)
				{
					GameDataShowNotificationPatch.BetterShowNotification(player.Data, (DisconnectReasons)255, string.Format(setReasonInfo, flag ? Translator.GetString("AntiCheat.Ban", null, false, true, false).ToLower() : Translator.GetString("AntiCheat.Kick", null, false, true, false).ToLower()));
				}
				AmongUsClient.Instance.KickPlayer(player.GetClientId(), flag);
				player.BetterData().AntiCheatInfo.BannedByAntiCheat = AntiCheatBan;
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0001B6A8 File Offset: 0x000198A8
		internal static void SetOutline(this PlayerControl player, bool active, Color? color = null)
		{
			player.cosmetics.currentBodySprite.BodySprite.material.SetFloat("_Outline", active ? 1f : 0f);
			SpriteRenderer[] array = player.cosmetics.currentBodySprite.LongModeParts;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].material.SetFloat("_Outline", active ? 1f : 0f);
			}
			bool flag = color != null;
			if (flag)
			{
				player.cosmetics.currentBodySprite.BodySprite.material.SetColor("_OutlineColor", color.Value);
				array = player.cosmetics.currentBodySprite.LongModeParts;
				for (int j = 0; j < array.Length; j++)
				{
					array[j].material.SetColor("_OutlineColor", color.Value);
				}
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001B7B0 File Offset: 0x000199B0
		internal static void SetOutlineByHex(this PlayerControl player, bool active, string hexColor = "")
		{
			Color color = Utils.HexToColor32(hexColor);
			player.cosmetics.currentBodySprite.BodySprite.material.SetFloat("_Outline", active ? 1f : 0f);
			SpriteRenderer[] array = player.cosmetics.currentBodySprite.LongModeParts;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].material.SetFloat("_Outline", active ? 1f : 0f);
			}
			player.cosmetics.currentBodySprite.BodySprite.material.SetColor("_OutlineColor", color);
			array = player.cosmetics.currentBodySprite.LongModeParts;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].material.SetColor("_OutlineColor", color);
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001B8A8 File Offset: 0x00019AA8
		internal static void RpcExile(this PlayerControl player)
		{
			bool flag = player == null;
			if (!flag)
			{
				RPC.RpcExile(player);
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0001B8CC File Offset: 0x00019ACC
		internal static bool IsInRoomSelect(this PlayerControl player)
		{
			return !(player == null) && GameState.AirshipIsActive && Vector2.Distance(player.GetTruePosition(), new Vector2(-25f, 40f)) < 5f;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001B914 File Offset: 0x00019B14
		internal static bool IsLocalPlayer(this PlayerControl player)
		{
			return player != null && PlayerControl.LocalPlayer != null && player == PlayerControl.LocalPlayer;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0001B94C File Offset: 0x00019B4C
		internal static int GetPlayerVentId(this PlayerControl player)
		{
			bool flag = player == null;
			int result;
			if (flag)
			{
				result = -1;
			}
			else
			{
				ISystemType systemType;
				bool flag2 = ShipStatus.Instance.Systems.TryGetValue((SystemTypes)37, out systemType);
				if (flag2)
				{
					VentilationSystem ventilationSystem = systemType.TryCast<VentilationSystem>();
					bool flag3 = ventilationSystem != null;
					if (flag3)
					{
						byte result2;
						bool flag4 = !ventilationSystem.PlayersInsideVents.TryGetValue(player.PlayerId, out result2);
						if (flag4)
						{
							return -1;
						}
						return (int)result2;
					}
				}
				result = 0;
			}
			return result;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0001B9C4 File Offset: 0x00019BC4
		internal static Vector2 GetCustomPosition(this PlayerControl player)
		{
			return new Vector2(player.transform.position.x, player.transform.position.y);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0001B9FC File Offset: 0x00019BFC
		internal static bool IsDev(this PlayerControl player)
		{
			return player.BetterData().MyUserData.IsDev();
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0001BA20 File Offset: 0x00019C20
		internal static bool IsAlive(this PlayerControl player)
		{
			return ((player != null) ? player.Data : null) != null && !player.Data.IsDead;
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0001BA60 File Offset: 0x00019C60
		internal static bool IsInVent(this PlayerControl player)
		{
			bool flag = !(player != null);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = player.inVent || player.walkingToVent;
				if (flag2)
				{
					result = true;
				}
				else
				{
					PlayerPhysics myPhysics = player.MyPhysics;
					bool flag3 = myPhysics == null;
					if (flag3)
					{
						result = false;
					}
					else
					{
						PlayerAnimations animations = myPhysics.Animations;
						result = ((animations != null) ? new bool?(animations.IsPlayingEnterVentAnimation()) : null).GetValueOrDefault();
					}
				}
			}
			return result;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001BAEC File Offset: 0x00019CEC
		internal static string GetRoleName(this PlayerControl player)
		{
			bool flag = !player.IsAlive() && !player.IsGhostRole();
			string result;
			if (flag)
			{
				result = player.BetterData().RoleInfo.DeadDisplayRole.GetRoleName();
			}
			else
			{
				bool flag2 = ((player != null) ? player.Data : null) != null;
				if (flag2)
				{
					result = player.Data.RoleType.GetRoleName();
				}
				else
				{
					result = string.Empty;
				}
			}
			return result;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0001BB64 File Offset: 0x00019D64
		internal static bool IsInShapeshift(this PlayerControl player)
		{
			return player != null && (player.shapeshiftTargetPlayerId > -1 || player.shapeshifting) && !player.waitingForShapeshiftResponse;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0001BB9C File Offset: 0x00019D9C
		internal static bool IsInVanish(this PlayerControl player)
		{
			bool flag = player != null;
			if (flag)
			{
				PhantomRole phantomRole = player.Data.Role as PhantomRole;
				bool flag2 = phantomRole != null;
				if (flag2)
				{
					return phantomRole.fading;
				}
			}
			return false;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0001BBE4 File Offset: 0x00019DE4
		internal static string GetTeamHexColor(this PlayerControl player)
		{
			return player.Data.GetTeamHexColor();
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0001BC04 File Offset: 0x00019E04
		internal static string GetTeamHexColor(this NetworkedPlayerInfo data)
		{
			bool flag = data == null;
			string result;
			if (flag)
			{
				result = "#ffffff";
			}
			else
			{
				bool flag2 = data.IsImpostorTeam();
				if (flag2)
				{
					result = "#f00202";
				}
				else
				{
					result = "#8cffff";
				}
			}
			return result;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001BC44 File Offset: 0x00019E44
		internal static bool Is(this PlayerControl player, RoleTypes role)
		{
			bool flag = player == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				NetworkedPlayerInfo data = player.Data;
				RoleTypes? roleTypes = (data != null) ? new RoleTypes?(data.RoleType) : null;
				result = (roleTypes.GetValueOrDefault() == role & roleTypes != null);
			}
			return result;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0001BCA0 File Offset: 0x00019EA0
		internal static bool IsGhostRole(this PlayerControl player)
		{
			bool flag = player == null;
			RoleTypes? roleTypes;
			if (flag)
			{
				roleTypes = null;
			}
			else
			{
				NetworkedPlayerInfo data = player.Data;
				roleTypes = ((data != null) ? new RoleTypes?(data.RoleType) : null);
			}
			RoleTypes? roleTypes2 = roleTypes;
			RoleTypes roleTypes3 = (RoleTypes)4;
			return roleTypes2.GetValueOrDefault() == roleTypes3 & roleTypes2 != null;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0001BD0C File Offset: 0x00019F0C
		internal static bool IsImpostorTeam(this PlayerControl player)
		{
			bool flag = player == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				NetworkedPlayerInfo data = player.Data;
				result = ((data != null) ? new bool?(data.IsImpostorTeam()) : null).GetValueOrDefault();
			}
			return result;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0001BD5C File Offset: 0x00019F5C
		internal static bool IsImpostorTeam(this NetworkedPlayerInfo data)
		{
			RoleTypes? roleTypes = (data != null) ? new RoleTypes?(data.RoleType) : null;
			bool flag = roleTypes != null;
			if (flag)
			{
				RoleTypes valueOrDefault = roleTypes.GetValueOrDefault();
				bool flag2 = valueOrDefault != (RoleTypes)1;
				if (flag2)
				{
					switch (valueOrDefault)
					{
					case (RoleTypes)5:
					case (RoleTypes)7:
					case (RoleTypes)9:
						break;
					case (RoleTypes)6:
					case (RoleTypes)8:
						goto IL_86;
					default:
					{
						bool flag3 = valueOrDefault != (RoleTypes)18;
						if (flag3)
						{
							goto IL_86;
						}
						break;
					}
					}
				}
				return true;
			}
			IL_86:
			return false;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0001BDF8 File Offset: 0x00019FF8
		internal static bool IsImpostorTeammate(this PlayerControl player)
		{
			return player != null && PlayerControl.LocalPlayer != null && ((player.IsLocalPlayer() && PlayerControl.LocalPlayer.IsImpostorTeam()) || (PlayerControl.LocalPlayer.IsImpostorTeam() && player.IsImpostorTeam()));
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0001BE50 File Offset: 0x0001A050
		internal static bool IsCheater(this PlayerControl player)
		{
			BetterDataFile betterDataFile = BetterDataManager.BetterDataFile;
			return betterDataFile != null && betterDataFile.CheckPlayerData(player.Data);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001BE7C File Offset: 0x0001A07C
		internal static bool IsCheater(this NetworkedPlayerInfo data)
		{
			BetterDataFile betterDataFile = BetterDataManager.BetterDataFile;
			return betterDataFile != null && betterDataFile.CheckPlayerData(data);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001BEA4 File Offset: 0x0001A0A4
		internal static bool IsHost(this PlayerControl player)
		{
			bool flag = ((player != null) ? player.Data : null) != null;
			bool result;
			if (flag)
			{
				GameData instance = GameData.Instance;
				result = (((instance != null) ? instance.GetHost() : null) == player.Data);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0001BEFC File Offset: 0x0001A0FC
		internal static string GetHashPuid(this PlayerControl player)
		{
			return player.Data.GetHashPuid() ?? "";
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0001BF24 File Offset: 0x0001A124
		internal static string GetHashPuid(this NetworkedPlayerInfo data)
		{
			bool flag = data == null || data.Puid == null;
			string result;
			if (flag)
			{
				result = "";
			}
			else
			{
				result = data.Puid.GetHashStr();
			}
			return result;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0001BF64 File Offset: 0x0001A164
		internal static string GetHashFriendcode(this PlayerControl player)
		{
			return player.Data.GetHashFriendcode() ?? "";
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0001BF8C File Offset: 0x0001A18C
		internal static string GetHashFriendcode(this NetworkedPlayerInfo data)
		{
			bool flag = data == null || data.FriendCode == null;
			string result;
			if (flag)
			{
				result = "";
			}
			else
			{
				result = data.FriendCode.GetHashStr();
			}
			return result;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0001BFCC File Offset: 0x0001A1CC
		internal static void ReportPlayer(this PlayerControl player, ReportReasons reason = (ReportReasons)(-1))
		{
			bool flag = ((player != null) ? player.GetClient() : null) != null && !player.GetClient().HasBeenReported;
			if (flag)
			{
				AmongUsClient.Instance.ReportPlayer(player.GetClientId(), reason);
			}
		}
	}
}
