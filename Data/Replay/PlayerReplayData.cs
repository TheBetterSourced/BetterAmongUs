using System;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using UnityEngine;

namespace BetterAmongUs.Data.Replay
{
	// Token: 0x020000CF RID: 207
	[Serializable]
	internal class PlayerReplayData
	{
		// Token: 0x04000175 RID: 373
		public int PlayerId;

		// Token: 0x04000176 RID: 374
		
		public string PlayerName = "";

		// Token: 0x04000177 RID: 375
		public RoleTypes Role;

		// Token: 0x04000178 RID: 376
		public ValueTuple<float, Vector2>[] MovementDataBuffer = Array.Empty<ValueTuple<float, Vector2>>();

		// Token: 0x04000179 RID: 377
		public ValueTuple<int, string, string, string, string> CosmeticData;
	}
}
