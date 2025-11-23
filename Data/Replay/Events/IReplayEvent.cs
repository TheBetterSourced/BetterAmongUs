using System;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Data.Replay.Events
{
	// Token: 0x020000D3 RID: 211
	
	public interface IReplayEvent< T> : IReplayEvent
	{
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004DD RID: 1245
		// (set) Token: 0x060004DE RID: 1246
		T EventData { get; set; }
	}
}
