using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace BetterAmongUs.Data.Replay.Events
{
	// Token: 0x020000D4 RID: 212
	
	public interface IReplayEvent
	{
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004DF RID: 1247
		[JsonIgnore]
		string Id { get; }

		// Token: 0x060004E0 RID: 1248
		void Play();
	}
}
