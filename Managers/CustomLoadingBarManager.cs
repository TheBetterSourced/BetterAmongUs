using System;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Managers
{
	// Token: 0x020000A6 RID: 166
	
	
	internal class CustomLoadingBarManager
	{
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00015144 File Offset: 0x00013344
		internal static AmongUsLoadingBar LoadingBar
		{
			get
			{
				LoadingBarManager instance = DestroyableSingleton<LoadingBarManager>.Instance;
				bool flag = instance == null;
				AmongUsLoadingBar result;
				if (flag)
				{
					result = null;
				}
				else
				{
					result = instance.loadingBar;
				}
				return result;
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00015172 File Offset: 0x00013372
		internal static void ToggleLoadingBar(bool on)
		{
			DestroyableSingleton<LoadingBarManager>.Instance.loadingBar.gameObject.SetActive(on);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0001518C File Offset: 0x0001338C
		internal static void SetLoadingPercent(float percent, string loadText)
		{
			AmongUsLoadingBar loadingBar = DestroyableSingleton<LoadingBarManager>.Instance.loadingBar;
			loadingBar.SetLoadingPercent(percent, 0);
			loadingBar.loadingText.SetText(loadText, true);
		}
	}
}
