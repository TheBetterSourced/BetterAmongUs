using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000C7 RID: 199
	
	
	internal class LateTask
	{
		// Token: 0x06000461 RID: 1121 RVA: 0x0001AE24 File Offset: 0x00019024
		internal bool Run(float deltaTime)
		{
			this.timer -= deltaTime;
			bool flag = this.timer <= 0f;
			bool result;
			if (flag)
			{
				this.action();
				bool flag2 = this.shouldLog;
				if (flag2)
				{
					Logger.Log(this.name + " has finished", "LateTask", true, System.ConsoleColor.White, false);
				}
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0001AE95 File Offset: 0x00019095
		public LateTask(Action action, float time, string name = "No Name Task", bool shouldLog = true)
		{
			this.action = action;
			this.timer = time;
			this.name = name;
			this.shouldLog = shouldLog;
			LateTask.Tasks.Add(this);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0001AEC8 File Offset: 0x000190C8
		internal static void Update(float deltaTime)
		{
			List<LateTask> list = new List<LateTask>();
			foreach (LateTask lateTask in LateTask.Tasks.ToArray())
			{
				try
				{
					bool flag = lateTask.Run(deltaTime);
					if (flag)
					{
						list.Add(lateTask);
					}
				}
				catch (System.Exception ex)
				{
					list.Add(lateTask);
					Logger.Error(ex, "Error", false, true);
				}
			}
			list.ForEach(delegate(LateTask task)
			{
				LateTask.Tasks.Remove(task);
			});
		}

		// Token: 0x0400015C RID: 348
		internal string name;

		// Token: 0x0400015D RID: 349
		internal float timer;

		// Token: 0x0400015E RID: 350
		internal bool shouldLog;

		// Token: 0x0400015F RID: 351
		internal Action action;

		// Token: 0x04000160 RID: 352
		internal static List<LateTask> Tasks = new List<LateTask>();
	}
}
