using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using AmongUs.InnerNet.GameDataMessages;
using Hazel;
using Il2CppSystem.Collections.Generic;
using InnerNet;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000C6 RID: 198
	
	
	internal static class InnerNetClientHelper
	{
		// Token: 0x06000447 RID: 1095 RVA: 0x0001A534 File Offset: 0x00018734
		internal static void BroadcastRpc(this BaseRpcMessage rpcMessage, bool reliable = true)
		{
			IGameDataMessage gameDataMessage;
			bool flag = rpcMessage.TryCast(out gameDataMessage);
			if (flag)
			{
				if (reliable)
				{
					AmongUsClient.Instance.reliableMessageQueue.Enqueue(gameDataMessage);
				}
				else
				{
					AmongUsClient.Instance.unreliableMessageQueue.Enqueue(gameDataMessage);
				}
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0001A57C File Offset: 0x0001877C
		internal static void BroadcastData(this BaseGameDataMessage rpcMessage)
		{
			IGameDataMessage gameDataMessage;
			bool flag = rpcMessage.TryCast(out gameDataMessage);
			if (flag)
			{
				AmongUsClient.Instance.reliableMessageQueue.Enqueue(gameDataMessage);
			}
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0001A5AC File Offset: 0x000187AC
		internal static void WriteBooleans(this MessageWriter writer, System.Collections.Generic.IEnumerable<bool> boolsEnumerable)
		{
			bool[] array = boolsEnumerable.ToArray<bool>();
			writer.Write(array.Length);
			byte b = 0;
			int num = 0;
			foreach (bool flag in array)
			{
				if (flag)
				{
					b |= (byte)(1 << num);
				}
				num++;
				bool flag2 = num == 8;
				if (flag2)
				{
					writer.Write(b);
					b = 0;
					num = 0;
				}
			}
			bool flag3 = num > 0;
			if (flag3)
			{
				writer.Write(b);
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0001A634 File Offset: 0x00018834
		internal static bool[] ReadBooleans(this MessageReader reader)
		{
			int num = reader.ReadInt32();
			bool[] array = new bool[num];
			int num2 = 0;
			byte b = 0;
			for (int i = 0; i < num; i++)
			{
				bool flag = num2 == 0;
				if (flag)
				{
					b = reader.ReadByte();
				}
				array[i] = (((int)b & 1 << num2) != 0);
				num2++;
				bool flag2 = num2 == 8;
				if (flag2)
				{
					num2 = 0;
				}
			}
			return array;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0001A6A8 File Offset: 0x000188A8
		internal static void WriteBytes(this MessageWriter writer, System.Collections.Generic.IEnumerable<byte> bytesEnumerable)
		{
			byte[] array = bytesEnumerable.ToArray<byte>();
			writer.Write(array.Length);
			writer.Write(array);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001A6D4 File Offset: 0x000188D4
		internal static byte[] ReadBytes(this MessageReader reader)
		{
			int num = reader.ReadInt32();
			return reader.ReadBytes(num).ToArray<byte>();
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0001A6FC File Offset: 0x000188FC
		internal static void WritePackedBytes(this MessageWriter writer, System.Collections.Generic.IEnumerable<byte> bytesEnumerable)
		{
			byte[] array = bytesEnumerable.ToArray<byte>();
			writer.Write((byte)array.Length);
			for (int i = 0; i < array.Length; i += 2)
			{
				bool flag = i + 1 < array.Length;
				byte b;
				if (flag)
				{
					b = (byte)((int)(array[i] & 15) << 4 | (int)(array[i + 1] & 15));
				}
				else
				{
					b = (byte)((array[i] & 15) << 4);
				}
				writer.Write(b);
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0001A76C File Offset: 0x0001896C
		internal static byte[] ReadPackedBytes(this MessageReader reader)
		{
			int num = (int)reader.ReadByte();
			System.Collections.Generic.List<byte> list = new System.Collections.Generic.List<byte>();
			for (int i = 0; i < (num + 1) / 2; i++)
			{
				byte b = reader.ReadByte();
				list.Add((byte)(b >> 4 & 15));
				bool flag = list.Count < num;
				if (flag)
				{
					list.Add((byte)(b & 15));
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0001A7E0 File Offset: 0x000189E0
		internal static void WritePacked(this MessageWriter writer, float value)
		{
			bool item = value < 0f;
			float num = Math.Abs(value);
			bool flag = num == (uint)num && num <= 4.2949673E+09f;
			int num2 = 0;
			int num3 = 1;
			bool flag2 = false;
			bool flag3 = !flag;
			if (flag3)
			{
				string text = num.ToString("G", CultureInfo.InvariantCulture);
				bool flag4 = text.Contains('.');
				if (flag4)
				{
					num2 = text.Split('.', StringSplitOptions.None)[1].Length;
					num3 = (int)Math.Pow(10.0, (double)num2);
				}
			}
			bool flag5 = !flag || num * (float)num3 > 4.2949673E+09f;
			if (flag5)
			{
				flag2 = true;
			}
			System.Collections.Generic.List<bool> boolsEnumerable = new System.Collections.Generic.List<bool>
			{
				item,
				flag,
				num2 > 0,
				flag2
			};
			writer.WriteBooleans(boolsEnumerable);
			writer.Write((byte)num2);
			bool flag6 = flag && !flag2;
			if (flag6)
			{
				writer.Write((uint)num);
			}
			else
			{
				bool flag7 = num2 <= 0 || flag2;
				if (flag7)
				{
					writer.Write(value);
				}
				else
				{
					bool flag8 = num * (float)num3 <= 4.2949673E+09f;
					if (flag8)
					{
						uint num4 = (uint)(num * (float)num3);
						writer.Write(num4);
					}
					else
					{
						writer.Write(value);
					}
				}
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001A934 File Offset: 0x00018B34
		internal static float ReadPackedSingle(this MessageReader reader)
		{
			bool[] array = reader.ReadBooleans();
			bool flag = array[0];
			bool flag2 = array[1];
			bool flag3 = array[2];
			bool flag4 = array[3];
			byte b = reader.ReadByte();
			bool flag5 = flag4;
			float result;
			if (flag5)
			{
				result = reader.ReadSingle();
			}
			else
			{
				bool flag6 = flag2;
				if (flag6)
				{
					uint num = reader.ReadUInt32();
					bool flag7 = !flag;
					if (flag7)
					{
						result = num;
					}
					else
					{
						result = (float)(-(float)((ulong)num));
					}
				}
				else
				{
					bool flag8 = flag3;
					if (flag8)
					{
						uint num2 = reader.ReadUInt32();
						float num3 = (float)Math.Pow(10.0, (double)b);
						bool flag9 = !flag;
						if (flag9)
						{
							result = num2 / num3;
						}
						else
						{
							result = -(num2 / num3);
						}
					}
					else
					{
						float num4 = reader.ReadSingle();
						bool flag10 = !flag;
						if (flag10)
						{
							result = num4;
						}
						else
						{
							result = -num4;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0001AA0D File Offset: 0x00018C0D
		internal static void WritePlayerId(this MessageWriter writer, PlayerControl player)
		{
			writer.Write((player != null) ? player.PlayerId : byte.MaxValue);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001AA30 File Offset: 0x00018C30
		internal static PlayerControl ReadPlayerId(this MessageReader reader)
		{
			return Utils.PlayerFromPlayerId((int)reader.ReadByte());
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0001AA4D File Offset: 0x00018C4D
		internal static void WritePlayerDataId(this MessageWriter writer, NetworkedPlayerInfo data)
		{
			writer.Write((data != null) ? data.PlayerId : byte.MaxValue);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0001AA70 File Offset: 0x00018C70
		internal static NetworkedPlayerInfo ReadPlayerDataId(this MessageReader reader)
		{
			return Utils.PlayerDataFromPlayerId((int)reader.ReadByte());
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0001AA8D File Offset: 0x00018C8D
		internal static void WriteDeadBodyId(this MessageWriter writer, DeadBody body)
		{
			writer.Write((body != null) ? body.ParentId : byte.MaxValue);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0001AAB0 File Offset: 0x00018CB0
		internal static DeadBody ReadDeadBodyId(this MessageReader reader)
		{
			return BAUPlugin.AllDeadBodys.FirstOrDefault((DeadBody deadbody) => deadbody.ParentId == reader.ReadByte());
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001AAE5 File Offset: 0x00018CE5
		internal static void WriteVentId(this MessageWriter writer, Vent vent)
		{
			writer.Write((vent != null) ? vent.Id : -1);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0001AB04 File Offset: 0x00018D04
		internal static Vent ReadVentId(this MessageReader reader)
		{
			return BAUPlugin.AllVents.FirstOrDefault((Vent vent) => vent.Id == reader.ReadInt32());
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0001AB3C File Offset: 0x00018D3C
		internal static MessageReader ToReader(this MessageWriter writer)
		{
			return MessageReader.Get(writer.ToByteArray(false));
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0001AB5C File Offset: 0x00018D5C
		internal static MessageReader[] ToReaders(this MessageWriter writer)
		{
			MessageReader messageReader = writer.ToReader();
			System.Collections.Generic.List<MessageReader> list = new System.Collections.Generic.List<MessageReader>();
			while (messageReader.Position < messageReader.Length)
			{
				list.Add(messageReader.ReadMessage());
			}
			return list.ToArray();
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0001ABA4 File Offset: 0x00018DA4
		internal static MessageReader[] ToReaders(this MessageReader reader)
		{
			System.Collections.Generic.List<MessageReader> list = new System.Collections.Generic.List<MessageReader>();
			while (reader.Position < reader.Length)
			{
				list.Add(reader.ReadMessage());
			}
			return list.ToArray();
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001ABE8 File Offset: 0x00018DE8
		internal static MessageReader[] ToReadersNewBuffer(this MessageReader reader)
		{
			System.Collections.Generic.List<MessageReader> list = new System.Collections.Generic.List<MessageReader>();
			while (reader.Position < reader.Length)
			{
				list.Add(reader.ReadMessageAsNewBuffer());
			}
			return list.ToArray();
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0001AC2C File Offset: 0x00018E2C
		internal static MessageWriter WriteReaders(this MessageWriter writer, System.Collections.Generic.IEnumerable<MessageReader> readers, bool clear = false)
		{
			if (clear)
			{
				writer.Clear(writer.SendOption);
			}
			foreach (MessageReader messageReader in readers)
			{
				writer.StartMessage(messageReader.Tag);
				writer.Write(messageReader.ReadBytes(messageReader.Length));
				writer.EndMessage();
			}
			return writer;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0001ACB4 File Offset: 0x00018EB4
		internal static MessageWriter Copy(this MessageWriter writer)
		{
			MessageWriter messageWriter = MessageWriter.Get(writer.SendOption);
			messageWriter.Write(writer.ToByteArray(false));
			return messageWriter;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0001ACE4 File Offset: 0x00018EE4
		internal static System.Collections.Generic.List<MessageWriter> StartRpcDesync(this InnerNetClient client, uint playerNetId, byte callId, SendOption option, int ignoreClientId = -1, Func<ClientData, bool> clientCheck = null)
		{
			System.Collections.Generic.List<MessageWriter> list = new System.Collections.Generic.List<MessageWriter>();
			bool flag = ignoreClientId < 0;
			if (flag)
			{
				list.Add(client.StartRpcImmediately(playerNetId, callId, option, -1));
			}
			else
			{
				Il2CppSystem.Collections.Generic.List<ClientData> allClients = AmongUsClient.Instance.allClients;
				Func<ClientData, bool> func = null;
				Func<ClientData, bool> predicate;
				bool flag2 = (predicate = func) == null;
				if (flag2)
				{
					predicate = ((ClientData c) => c.Id != ignoreClientId);
				}
				foreach (ClientData clientData in allClients.WhereIl2Cpp(predicate))
				{
					bool flag3 = clientCheck == null || clientCheck(clientData);
					if (flag3)
					{
						list.Add(client.StartRpcImmediately(playerNetId, callId, option, clientData.Id));
					}
				}
			}
			return list;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0001ADB8 File Offset: 0x00018FB8
		internal static void FinishRpcDesync(this InnerNetClient client, System.Collections.Generic.List<MessageWriter> messageWriters)
		{
			foreach (MessageWriter messageWriter in messageWriters)
			{
				messageWriter.EndMessage();
				messageWriter.EndMessage();
				client.SendOrDisconnect(messageWriter);
				messageWriter.Recycle();
			}
		}
	}
}
