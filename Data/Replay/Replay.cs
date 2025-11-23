using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BetterAmongUs.Data.Replay.Events;
using UnityEngine;

namespace BetterAmongUs.Data.Replay
{
	// Token: 0x020000D0 RID: 208
	
	
	[Serializable]
	internal class Replay
	{
		// Token: 0x060004CE RID: 1230 RVA: 0x0001DB3F File Offset: 0x0001BD3F
		public void Load()
		{
			AmongUsClient.Instance.TutorialMapId = this.MapId;
			UnityEngine.Object.FindFirstObjectByType<FreeplayPopover>().hostGameButton.OnClick();
			this.CreatePlayers();
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0001DB6A File Offset: 0x0001BD6A
		private void CreatePlayers()
		{
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001DB6D File Offset: 0x0001BD6D
		public void UpdateMovement(float timeStamp)
		{
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001DB70 File Offset: 0x0001BD70
		public void UpdateEvents(float timeStamp)
		{
		}

		// Token: 0x0400017A RID: 378
		public int MapId;

		// Token: 0x0400017B RID: 379
		public List<PlayerReplayData> PlayerData = new List<PlayerReplayData>();

		// Token: 0x0400017C RID: 380
		public Dictionary<float, List<IReplayEvent>> Events = new Dictionary<float, List<IReplayEvent>>();
	}
}
