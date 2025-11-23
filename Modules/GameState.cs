using System;
using System.Linq;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Mono;
using InnerNet;

namespace BetterAmongUs.Modules
{
	// Token: 0x02000056 RID: 86
	internal static class GameState
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000E80C File Offset: 0x0000CA0C
		internal static bool IsDev
		{
			get
			{
				return BAUPlugin.MyData.IsDev();
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x0000E828 File Offset: 0x0000CA28
		internal static bool InGame
		{
			get
			{
				return BAUPlugin.AllPlayerControls.Any<PlayerControl>();
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000E844 File Offset: 0x0000CA44
		internal static bool IsNormalGame
		{
			get
			{
				GameModes gameMode = GameOptionsManager.Instance.CurrentGameOptions.GameMode;
				return gameMode == (GameModes)1 || gameMode == (GameModes)3;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001BA RID: 442 RVA: 0x0000E874 File Offset: 0x0000CA74
		internal static bool IsHideNSeek
		{
			get
			{
				bool flag = GameOptionsManager.Instance != null;
				bool flag2 = flag;
				if (flag2)
				{
					GameModes gameMode = GameOptionsManager.Instance.CurrentGameOptions.GameMode;
					bool flag3 = gameMode == (GameModes)2 || gameMode == (GameModes)4;
					flag = flag3;
				}
				return flag;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000E8B8 File Offset: 0x0000CAB8
		internal static bool SkeldIsActive
		{
			get
			{
				return GameOptionsManager.Instance.CurrentGameOptions.MapId == 0;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001BC RID: 444 RVA: 0x0000E8DC File Offset: 0x0000CADC
		internal static bool MiraHQIsActive
		{
			get
			{
				return GameOptionsManager.Instance.CurrentGameOptions.MapId == 1;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000E900 File Offset: 0x0000CB00
		internal static bool PolusIsActive
		{
			get
			{
				return GameOptionsManager.Instance.CurrentGameOptions.MapId == 2;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001BE RID: 446 RVA: 0x0000E924 File Offset: 0x0000CB24
		internal static bool DleksIsActive
		{
			get
			{
				return GameOptionsManager.Instance.CurrentGameOptions.MapId == 3;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000E948 File Offset: 0x0000CB48
		internal static bool AirshipIsActive
		{
			get
			{
				return GameOptionsManager.Instance.CurrentGameOptions.MapId == 4;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000E96C File Offset: 0x0000CB6C
		internal static bool FungleIsActive
		{
			get
			{
				return GameOptionsManager.Instance.CurrentGameOptions.MapId == 5;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000E990 File Offset: 0x0000CB90
		internal static byte GetActiveMapId
		{
			get
			{
				return GameOptionsManager.Instance.CurrentGameOptions.MapId;
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000E9B4 File Offset: 0x0000CBB4
		internal static bool IsSystemActive(SystemTypes type)
		{
			ISystemType systemType = null;
			bool flag = GameState.IsHideNSeek || !ShipStatus.Instance.Systems.TryGetValue(type, out systemType);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				int getActiveMapId = (int)GameState.GetActiveMapId;
				bool flag2 = (int)type <= 8;
				if (flag2)
				{
					bool flag3 = type != (SystemTypes)3;
					if (flag3)
					{
						bool flag4 = type != (SystemTypes)7;
						if (flag4)
						{
							bool flag5 = type == (SystemTypes)8;
							if (flag5)
							{
								bool flag6 = getActiveMapId == 0 || getActiveMapId == 3;
								bool flag7 = flag6;
								if (flag7)
								{
									LifeSuppSystemType lifeSuppSystemType = systemType.Cast<LifeSuppSystemType>();
									return lifeSuppSystemType != null && lifeSuppSystemType.IsActive;
								}
							}
						}
						else
						{
							bool flag8 = getActiveMapId != 5;
							if (flag8)
							{
								SwitchSystem switchSystem = systemType.Cast<SwitchSystem>();
								return switchSystem != null && switchSystem.IsActive;
							}
						}
					}
					else
					{
						bool flag9 = getActiveMapId != 2;
						if (flag9)
						{
							ReactorSystemType reactorSystemType = systemType.Cast<ReactorSystemType>();
							return reactorSystemType != null && reactorSystemType.IsActive;
						}
					}
				}
				else
				{
					bool flag10 = (int)type <= 21;
					if (flag10)
					{
						bool flag11 = type != (SystemTypes)14;
						if (flag11)
						{
							bool flag12 = type == (SystemTypes)21;
							if (flag12)
							{
								bool flag13 = getActiveMapId == 2;
								if (flag13)
								{
									ReactorSystemType reactorSystemType2 = systemType.Cast<ReactorSystemType>();
									return reactorSystemType2 != null && reactorSystemType2.IsActive;
								}
							}
						}
						else
						{
							bool flag14 = getActiveMapId == 1 || getActiveMapId == 5;
							bool flag15 = flag14;
							if (flag15)
							{
								HqHudSystemType hqHudSystemType = systemType.Cast<HqHudSystemType>();
								return hqHudSystemType != null && hqHudSystemType.IsActive;
							}
							HudOverrideSystemType hudOverrideSystemType = systemType.Cast<HudOverrideSystemType>();
							return hudOverrideSystemType != null && hudOverrideSystemType.IsActive;
						}
					}
					else
					{
						bool flag16 = type != (SystemTypes)57;
						if (flag16)
						{
							bool flag17 = type == (SystemTypes)58;
							if (flag17)
							{
								bool flag18 = getActiveMapId == 4;
								if (flag18)
								{
									HeliSabotageSystem heliSabotageSystem = systemType.Cast<HeliSabotageSystem>();
									return heliSabotageSystem != null && heliSabotageSystem.IsActive;
								}
							}
						}
						else
						{
							bool flag19 = getActiveMapId == 5;
							if (flag19)
							{
								MushroomMixupSabotageSystem mushroomMixupSabotageSystem = systemType.Cast<MushroomMixupSabotageSystem>();
								return mushroomMixupSabotageSystem != null && mushroomMixupSabotageSystem.IsActive;
							}
						}
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000EBDC File Offset: 0x0000CDDC
		internal static bool IsCriticalSabotageActive()
		{
			SystemTypes[] source = new SystemTypes[]
			{
				(SystemTypes)7,
				(SystemTypes)1,
				(SystemTypes)14,
				(SystemTypes)3
			};
			Func<SystemTypes, bool> predicate = new Func<SystemTypes, bool>(GameState.IsSystemActive);
			return source.Any(predicate);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000EC2C File Offset: 0x0000CE2C
		internal static bool IsNoneCriticalSabotageActive()
		{
			SystemTypes[] array = new SystemTypes[4];
			array[0] = (SystemTypes)7;
			array[1] = (SystemTypes)1;
			array[2] = (SystemTypes)14;
			array[3] = (SystemTypes)3;
			Func<SystemTypes, bool> predicate = new Func<SystemTypes, bool>(GameState.IsSystemActive);
			return array.Any(predicate);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000EC7C File Offset: 0x0000CE7C
		internal static bool IsAnySabotageActive()
		{
			SystemTypes[] array = new SystemTypes[4];
			array[0] = (SystemTypes)7;
			array[1] = (SystemTypes)1;
			array[2] = (SystemTypes)14;
			array[3] = (SystemTypes)3;
			Func<SystemTypes, bool> predicate = new Func<SystemTypes, bool>(GameState.IsSystemActive);
			return array.Any(predicate);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000ECCC File Offset: 0x0000CECC
		internal static bool IsInGame
		{
			get
			{
				return GameState.InGame;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000ECE4 File Offset: 0x0000CEE4
		internal static bool IsLobby
		{
			get
			{
				AmongUsClient instance = AmongUsClient.Instance;
				return instance != null && instance.GameState == (InnerNetClient.GameStates)1;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000ED14 File Offset: 0x0000CF14
		internal static bool IsInIntro
		{
			get
			{
				return IntroCutscene.Instance != null;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000ED34 File Offset: 0x0000CF34
		internal static bool IsInGamePlay
		{
			get
			{
				return (GameState.InGame && GameState.IsShip && !GameState.IsLobby && !GameState.IsInIntro) || GameState.IsFreePlay;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000ED6C File Offset: 0x0000CF6C
		internal static bool IsEnded
		{
			get
			{
				AmongUsClient instance = AmongUsClient.Instance;
				return instance != null && instance.GameState == (InnerNetClient.GameStates)3;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000ED9C File Offset: 0x0000CF9C
		internal static bool IsNotJoined
		{
			get
			{
				AmongUsClient instance = AmongUsClient.Instance;
				return instance != null && instance.GameState == 0;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000EDCC File Offset: 0x0000CFCC
		internal static bool IsOnlineGame
		{
			get
			{
				AmongUsClient instance = AmongUsClient.Instance;
				return instance != null && instance.NetworkMode == (NetworkModes)1;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000EDFC File Offset: 0x0000CFFC
		internal static bool IsVanillaServer
		{
			get
			{
				bool flag = !GameState.IsOnlineGame;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					string name = DestroyableSingleton<ServerManager>.Instance.CurrentRegion.Name;
					result = (name == "North America" || name == "Europe" || name == "Asia");
				}
				return result;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001CE RID: 462 RVA: 0x0000EE58 File Offset: 0x0000D058
		internal static bool IsLocalGame
		{
			get
			{
				AmongUsClient instance = AmongUsClient.Instance;
				return instance != null && instance.NetworkMode == 0;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000EE88 File Offset: 0x0000D088
		internal static bool IsFreePlay
		{
			get
			{
				AmongUsClient instance = AmongUsClient.Instance;
				return instance != null && instance.NetworkMode == (NetworkModes)2;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000EEB8 File Offset: 0x0000D0B8
		internal static bool IsInTask
		{
			get
			{
				return GameState.InGame && MeetingHud.Instance == null;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000EEE0 File Offset: 0x0000D0E0
		internal static bool IsMeeting
		{
			get
			{
				return GameState.InGame && MeetingHud.Instance != null;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000EF08 File Offset: 0x0000D108
		internal static bool IsVoting
		{
			get
			{
				bool flag = GameState.IsMeeting;
				bool flag2 = flag;
				if (flag2)
				{
					MeetingHud instance = MeetingHud.Instance;
					MeetingHud.VoteStates? voteStates = (instance != null) ? new MeetingHud.VoteStates?(instance.state) : null;
					bool flag3 = voteStates != null;
					bool flag5;
					if (flag3)
					{
						MeetingHud.VoteStates valueOrDefault = voteStates.GetValueOrDefault();
						bool flag4 = (int)valueOrDefault - 2 <= 1;
						if (flag4)
						{
							flag5 = true;
							goto IL_65;
						}
					}
					flag5 = false;
					IL_65:
					flag = flag5;
				}
				return flag;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000EF88 File Offset: 0x0000D188
		internal static bool IsProceeding
		{
			get
			{
				bool isMeeting = GameState.IsMeeting;
				bool result;
				if (isMeeting)
				{
					MeetingHud instance = MeetingHud.Instance;
					result = (((instance != null) ? new MeetingHud.VoteStates?(instance.state) : null).GetValueOrDefault() == (MeetingHud.VoteStates)5);
				}
				else
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000EFD8 File Offset: 0x0000D1D8
		internal static bool IsExilling
		{
			get
			{
				return ExileController.Instance != null && (!GameState.AirshipIsActive || !(Minigame.Instance != null) || !Minigame.Instance.isActiveAndEnabled);
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000F020 File Offset: 0x0000D220
		internal static bool IsCountDown
		{
			get
			{
				return DestroyableSingleton<GameStartManager>.InstanceExists && DestroyableSingleton<GameStartManager>.Instance.startState == (GameStartManager.StartingStates)1;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000F04C File Offset: 0x0000D24C
		internal static bool IsShip
		{
			get
			{
				return ShipStatus.Instance != null;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000F06C File Offset: 0x0000D26C
		internal static bool IsHost
		{
			get
			{
				return AmongUsClient.Instance != null && AmongUsClient.Instance.AmHost;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000F098 File Offset: 0x0000D298
		internal static bool IsPrivateOnlyLobby
		{
			get
			{
				return (BAUPlugin.PrivateOnlyLobby.Value || AmongUsClient.Instance.AmLocalHost) && GameState.IsHost;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000F0CC File Offset: 0x0000D2CC
		internal static bool IsBetterHostLobby
		{
			get
			{
				bool flag = !PlayerControl.LocalPlayer.IsHost();
				bool result;
				if (flag)
				{
					result = BAUPlugin.AllPlayerControls.Any((PlayerControl pc) => pc.IsHost() && pc.BetterData().IsBetterUser && pc.BetterData().IsVerifiedBetterUser);
				}
				else
				{
					result = true;
				}
				return result;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0000F120 File Offset: 0x0000D320
		internal static bool IsCanMove
		{
			get
			{
				PlayerControl localPlayer = PlayerControl.LocalPlayer;
				return ((localPlayer != null) ? new bool?(localPlayer.CanMove) : null).GetValueOrDefault();
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000F160 File Offset: 0x0000D360
		internal static bool IsDead
		{
			get
			{
				PlayerControl localPlayer = PlayerControl.LocalPlayer;
				bool flag = localPlayer == null;
				bool? flag2;
				if (flag)
				{
					flag2 = null;
				}
				else
				{
					NetworkedPlayerInfo data = localPlayer.Data;
					flag2 = ((data != null) ? new bool?(data.IsDead) : null);
				}
				return flag2.GetValueOrDefault();
			}
		}

	}
}
