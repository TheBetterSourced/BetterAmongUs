using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using BetterAmongUs.Data.Replay.Events;

namespace BetterAmongUs.Data.Replay
{
	// Token: 0x020000D1 RID: 209
	public class ReplayEventConverter : JsonConverter<IReplayEvent>
	{
		// Token: 0x060004D3 RID: 1235 RVA: 0x0001DB94 File Offset: 0x0001BD94
		public override IReplayEvent Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			IReplayEvent result;
			using (JsonDocument jsonDocument = JsonDocument.ParseValue(ref reader))
			{
				JsonElement rootElement = jsonDocument.RootElement;
				string @string = rootElement.GetProperty("Id").GetString();
				Type returnType;
				bool flag = !ReplayEventConverter._eventTypes.TryGetValue(@string, out returnType);
				if (flag)
				{
					throw new JsonException("Unknown event type: " + @string);
				}
				result = (IReplayEvent)JsonSerializer.Deserialize(rootElement.GetRawText(), returnType, options);
			}
			return result;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001DC2C File Offset: 0x0001BE2C
		public override void Write(Utf8JsonWriter writer, IReplayEvent value, JsonSerializerOptions options)
		{
			JsonSerializer.Serialize<object>(writer, value, options);
		}

		// Token: 0x0400017D RID: 381
		private static readonly Dictionary<string, Type> _eventTypes = Assembly.GetExecutingAssembly().GetTypes().Where(delegate(Type t)
		{
			bool flag = t.IsClass && !t.IsAbstract;
			bool result;
			if (flag)
			{
				result = t.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IReplayEvent<>));
			}
			else
			{
				result = false;
			}
			return result;
		}).ToDictionary((Type t) => ((IReplayEvent)System.Activator.CreateInstance(t)).Id);
	}
}
