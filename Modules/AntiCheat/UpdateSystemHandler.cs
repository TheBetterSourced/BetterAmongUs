using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using Hazel;
using Il2CppSystem;
using UnityEngine;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x020000A1 RID: 161
	
	
	[RegisterRPCHandler]
	internal sealed class UpdateSystemHandler : RPCHandler
	{
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00014434 File Offset: 0x00012634
		internal override byte CallId
		{
			get
			{
				return 35;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00014448 File Offset: 0x00012648
		private static SabotageSystemType SabotageSystem
		{
			get
			{
				return ShipStatus.Instance.Systems[(SystemTypes)17].Cast<SabotageSystemType>();
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00014470 File Offset: 0x00012670
		internal UpdateSystemHandler()
		{
			System.Collections.Generic.Dictionary<uint, System.Func<PlayerControl, ISystemType, MessageReader, byte, bool>> dictionary = new System.Collections.Generic.Dictionary<uint, System.Func<PlayerControl, ISystemType, MessageReader, byte, bool>>();
			dictionary.Add(17U, (PlayerControl sender, ISystemType system, MessageReader reader, byte count) => UpdateSystemHandler.HandleSabotageSystem(sender, system.Cast<SabotageSystemType>(), reader));
			dictionary.Add(37U, (PlayerControl sender, ISystemType system, MessageReader reader, byte count) => UpdateSystemHandler.HandleVentilationSystem(sender, system.Cast<VentilationSystem>(), count));
			dictionary.Add(7U, (PlayerControl sender, ISystemType system, MessageReader reader, byte count) => UpdateSystemHandler.HandleSwitchSystem(sender, system.Cast<SwitchSystem>(), count));
			dictionary.Add(14U, (PlayerControl sender, ISystemType system, MessageReader reader, byte count) => UpdateSystemHandler.HandleCommsSystem(sender, system, count));
			dictionary.Add(57U, (PlayerControl sender, ISystemType system, MessageReader reader, byte count) => UpdateSystemHandler.HandleMushroomMixupSabotageSystem(sender, system.Cast<MushroomMixupSabotageSystem>(), count));
			dictionary.Add(16U, (PlayerControl sender, ISystemType system, MessageReader reader, byte count) => UpdateSystemHandler.HandleDoorsSystem(sender, system.Cast<DoorsSystemType>(), count));
			dictionary.Add(3U, (PlayerControl sender, ISystemType system, MessageReader reader, byte count) => UpdateSystemHandler.HandleReactorSystem(sender, system.Cast<ReactorSystemType>(), count));
			dictionary.Add(21U, (PlayerControl sender, ISystemType system, MessageReader reader, byte count) => UpdateSystemHandler.HandleReactorSystem(sender, system.Cast<ReactorSystemType>(), count));
			dictionary.Add(58U, (PlayerControl sender, ISystemType system, MessageReader reader, byte count) => UpdateSystemHandler.HandleHeliSabotageSystem(sender, system.Cast<HeliSabotageSystem>(), count));
			dictionary.Add(8U, (PlayerControl sender, ISystemType system, MessageReader reader, byte count) => UpdateSystemHandler.HandleLifeSuppSystem(sender, system.Cast<LifeSuppSystemType>(), count));
			this.systemHandlers = dictionary;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00014620 File Offset: 0x00012820
		internal static bool CheckConsoleDistance< T>(PlayerControl player, float distance = 2f) where T : PlayerTask, new()
		{
			bool flag = player == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				Vector2 customPosition = player.GetCustomPosition();
				foreach (Vector2 vector in System.Activator.CreateInstance<T>().FindConsolesPos())
				{
					bool flag2 = Vector2.Distance(vector, customPosition) < distance;
					if (flag2)
					{
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0001468C File Offset: 0x0001288C
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			bool flag = GameState.IsHost && sender.IsHost();
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				MessageReader arg = MessageReader.Get(reader);
				byte arg2 = reader.ReadByte();
				ISystemType arg3;
				bool flag2 = ShipStatus.Instance.Systems.TryGetValue(this.CatchedSystemType, out arg3);
				if (flag2)
				{
					uint catchedSystemType = (uint)(int)this.CatchedSystemType;
					System.Func<PlayerControl, ISystemType, MessageReader, byte, bool> func;
					bool flag3 = this.systemHandlers.TryGetValue(catchedSystemType, out func);
					if (flag3)
					{
						return func(sender, arg3, arg, arg2);
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00014718 File Offset: 0x00012918
		private static bool HandleSabotageSystem(PlayerControl sender, SabotageSystemType sabotageSystem, MessageReader reader)
		{
			reader.ReadByte();
			return sender.IsImpostorTeam() && sabotageSystem.Timer <= 0f;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0001474C File Offset: 0x0001294C
		private static bool HandleVentilationSystem(PlayerControl sender, VentilationSystem ventilationSystem, byte count)
		{
			return true;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00014760 File Offset: 0x00012960
		private static bool HandleSwitchSystem(PlayerControl sender, SwitchSystem switchSystem, byte count)
		{
			return count != 128 && switchSystem.IsActive && UpdateSystemHandler.CheckConsoleDistance<ElectricTask>(sender, 2f);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00014790 File Offset: 0x00012990
		private static bool HandleCommsSystem(PlayerControl sender, ISystemType system, byte count)
		{
			bool flag = system == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				try
				{
					HqHudSystemType hqHudSystem = system.Cast<HqHudSystemType>();
					return UpdateSystemHandler.HandleHqHudSystem(sender, hqHudSystem, count);
				}
				catch
				{
				}
				try
				{
					HudOverrideSystemType hudOverrideSystem = system.Cast<HudOverrideSystemType>();
					return UpdateSystemHandler.HandleHudOverrideSystem(sender, hudOverrideSystem, count);
				}
				catch
				{
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00014800 File Offset: 0x00012A00
		private static bool HandleHqHudSystem(PlayerControl sender, HqHudSystemType hqHudSystem, byte count)
		{
			return (count & 128) <= 0 && hqHudSystem.IsActive && UpdateSystemHandler.CheckConsoleDistance<HqHudOverrideTask>(sender, 2f);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00014834 File Offset: 0x00012A34
		private static bool HandleHudOverrideSystem(PlayerControl sender, HudOverrideSystemType hudOverrideSystem, byte count)
		{
			return count != 128 && hudOverrideSystem.IsActive && UpdateSystemHandler.CheckConsoleDistance<HudOverrideTask>(sender, 2f);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00014864 File Offset: 0x00012A64
		private static bool HandleMushroomMixupSabotageSystem(PlayerControl sender, MushroomMixupSabotageSystem mushroomMixupSabotage, byte count)
		{
			return count != 1 && !mushroomMixupSabotage.IsActive;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00014888 File Offset: 0x00012A88
		private static bool HandleDoorsSystem(PlayerControl sender, DoorsSystemType doorsSystem, byte count)
		{
			return count != 128;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x000148A8 File Offset: 0x00012AA8
		private static bool HandleReactorSystem(PlayerControl sender, ReactorSystemType reactorSystem, byte count)
		{
			bool flag = count == 128 || count == 16;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = !reactorSystem.IsActive;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = Extensions.HasAnyBit((int)count, 64);
					if (flag3)
					{
						foreach (Il2CppSystem.Tuple<byte, byte> tuple in reactorSystem.UserConsolePairs)
						{
							bool flag4 = tuple.Item1 == sender.PlayerId;
							if (flag4)
							{
								return false;
							}
						}
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00014934 File Offset: 0x00012B34
		private static bool HandleHeliSabotageSystem(PlayerControl sender, HeliSabotageSystem heliSabotageSystem, byte count)
		{
			return count != 128 && heliSabotageSystem.IsActive && UpdateSystemHandler.CheckConsoleDistance<HeliCharlesTask>(sender, 2f);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00014964 File Offset: 0x00012B64
		private static bool HandleLifeSuppSystem(PlayerControl sender, LifeSuppSystemType lifeSuppSystem, byte count)
		{
			return count != 128 && lifeSuppSystem.IsActive;
		}

		// Token: 0x04000108 RID: 264
		internal SystemTypes CatchedSystemType;

		// Token: 0x04000109 RID: 265
		private readonly System.Collections.Generic.Dictionary<uint, System.Func<PlayerControl, ISystemType, MessageReader, byte, bool>> systemHandlers;
	}
}
