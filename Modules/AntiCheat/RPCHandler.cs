using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Mono;
using BetterAmongUs.Network;
using Hazel;
using InnerNet;
using UnityEngine;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000083 RID: 131
	
	
	internal abstract class RPCHandler
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0001323C File Offset: 0x0001143C
		internal InnerNetClient innerNetClient
		{
			get
			{
				return AmongUsClient.Instance;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00013254 File Offset: 0x00011454
		internal virtual byte CallId
		{
			get
			{
				return byte.MaxValue;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0001326C File Offset: 0x0001146C
		internal virtual byte GameDataTag
		{
			get
			{
				return byte.MaxValue;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600028C RID: 652 RVA: 0x00013283 File Offset: 0x00011483
		// (set) Token: 0x0600028D RID: 653 RVA: 0x0001328B File Offset: 0x0001148B
		internal virtual bool LocalHandling { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00013294 File Offset: 0x00011494
		protected static bool CancelAsHost
		{
			get
			{
				return !GameState.IsHost;
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x000132B0 File Offset: 0x000114B0
		internal static bool CheckRange(Vector2 pos1, Vector2 pos2, float range)
		{
			return Vector2.Distance(pos1, pos2) <= range;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x000132CF File Offset: 0x000114CF
		internal virtual void Handle(PlayerControl sender, MessageReader reader)
		{
		}

		// Token: 0x06000291 RID: 657 RVA: 0x000132D2 File Offset: 0x000114D2
		internal virtual void HandleGameData(MessageReader reader)
		{
		}

		// Token: 0x06000292 RID: 658 RVA: 0x000132D5 File Offset: 0x000114D5
		internal virtual void HandleCheatRpcCheck(PlayerControl sender, MessageReader reader)
		{
		}

		// Token: 0x06000293 RID: 659 RVA: 0x000132D8 File Offset: 0x000114D8
		internal virtual bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			return true;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x000132EB File Offset: 0x000114EB
		internal virtual void HandleAntiCheat(PlayerControl sender, MessageReader reader)
		{
		}

		// Token: 0x06000295 RID: 661 RVA: 0x000132F0 File Offset: 0x000114F0
		internal virtual bool BetterHandle(PlayerControl sender, MessageReader reader)
		{
			return true;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00013304 File Offset: 0x00011504
		internal static bool HandleRPC(byte calledId, PlayerControl sender, MessageReader reader, HandlerFlag handlerFlag)
		{
			RPCHandler.catchedSender = sender;
			RPCHandler.catchedHandlerFlag = handlerFlag;
			bool flag = false;
			RPCHandler[] array = RPCHandler.allHandlers;
			int i = 0;
			while (i < array.Length)
			{
				RPCHandler rpchandler = array[i];
				bool flag2 = calledId == rpchandler.CallId && handlerFlag != HandlerFlag.HandleGameDataTag;
				if (flag2)
				{
					try
					{
						bool flag3 = handlerFlag == HandlerFlag.Handle;
						if (flag3)
						{
							rpchandler.Handle(sender, MessageReader.Get(reader));
						}
						else
						{
							bool flag4 = handlerFlag == HandlerFlag.AntiCheatCancel;
							if (flag4)
							{
								flag = !rpchandler.HandleAntiCheatCancel(sender, MessageReader.Get(reader));
							}
							else
							{
								bool flag5 = handlerFlag == HandlerFlag.AntiCheat;
								if (flag5)
								{
									rpchandler.HandleAntiCheat(sender, MessageReader.Get(reader));
								}
								else
								{
									bool flag6 = handlerFlag == HandlerFlag.CheatRpcCheck;
									if (flag6)
									{
										rpchandler.HandleCheatRpcCheck(sender, MessageReader.Get(reader));
									}
									else
									{
										bool flag7 = handlerFlag == HandlerFlag.BetterHost;
										if (flag7)
										{
											flag = !rpchandler.BetterHandle(sender, MessageReader.Get(reader));
										}
									}
								}
							}
						}
						bool flag8 = !flag;
						if (flag8)
						{
							break;
						}
						goto IL_E4;
					}
					catch
					{
						goto IL_E4;
					}
					goto IL_E2;
				}
				goto IL_E2;
				IL_E4:
				i++;
				continue;
				IL_E2:
				bool flag9 = calledId == rpchandler.GameDataTag && handlerFlag == HandlerFlag.HandleGameDataTag;
				if (flag9)
				{
					try
					{
						rpchandler.HandleGameData(MessageReader.Get(reader));
					}
					catch (System.Exception ex)
					{
						Logger.Error(ex, "Error", false, true);
					}
					goto IL_E4;
				}
				goto IL_E4;
			}
			return !flag;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00013474 File Offset: 0x00011674
		internal void LogRpcInfo(string info, PlayerControl player = null)
		{
			string text;
			bool flag = (text = Enum.GetName<RpcCalls>((RpcCalls)this.CallId)) == null && (text = Enum.GetName<CustomRPC>((CustomRPC)this.CallId)) == null;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (flag)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Unregistered(");
				defaultInterpolatedStringHandler.AppendFormatted<byte>(this.CallId);
				defaultInterpolatedStringHandler.AppendLiteral(")");
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string text2 = text;
			text2 = "[" + Enum.GetName<HandlerFlag>(RPCHandler.catchedHandlerFlag) + "] > " + text2;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
			PlayerControl playerControl = RPCHandler.catchedSender;
			bool flag2 = playerControl == null;
			string text3;
			if (flag2)
			{
				text3 = null;
			}
			else
			{
				ExtendedPlayerInfo extendedPlayerInfo = playerControl.BetterData();
				text3 = ((extendedPlayerInfo != null) ? extendedPlayerInfo.RealName : null);
			}
			string value;
			bool flag3 = (value = text3) == null;
			if (flag3)
			{
				ExtendedPlayerInfo extendedPlayerInfo2 = player.BetterData();
				value = (((extendedPlayerInfo2 != null) ? extendedPlayerInfo2.RealName : null) ?? string.Empty);
			}
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(": ");
			defaultInterpolatedStringHandler.AppendFormatted(info);
			Logger.LogCheat(defaultInterpolatedStringHandler.ToStringAndClear(), "AntiCheat", false, true);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x000135C8 File Offset: 0x000117C8
		internal string GetFormatActionText()
		{
			string text;
			bool flag = (text = Enum.GetName<RpcCalls>((RpcCalls)this.CallId)) == null && (text = Enum.GetName<CustomRPC>((CustomRPC)this.CallId)) == null;
			if (flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Unregistered(");
				defaultInterpolatedStringHandler.AppendFormatted<byte>(this.CallId);
				defaultInterpolatedStringHandler.AppendLiteral(")");
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string arg = text;
			return string.Format(Translator.GetString("AntiCheat.InvalidActionRPC", null, false, true, false), arg);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00013654 File Offset: 0x00011854
		internal string GetFormatSetText()
		{
			string text;
			bool flag = (text = Enum.GetName<RpcCalls>((RpcCalls)this.CallId)) == null && (text = Enum.GetName<CustomRPC>((CustomRPC)this.CallId)) == null;
			if (flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Unregistered(");
				defaultInterpolatedStringHandler.AppendFormatted<byte>(this.CallId);
				defaultInterpolatedStringHandler.AppendLiteral(")");
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string arg = text;
			return string.Format(Translator.GetString("AntiCheat.InvalidSetRPC", null, false, true, false), arg);
		}

		// Token: 0x04000105 RID: 261
		internal static readonly RPCHandler[] allHandlers = StaticInstanceAttribute<RPCHandler>.Instances.ToArray<RPCHandler>();

		// Token: 0x04000106 RID: 262
		protected static PlayerControl catchedSender;

		// Token: 0x04000107 RID: 263
		protected static HandlerFlag catchedHandlerFlag = HandlerFlag.Handle;
	}
}
