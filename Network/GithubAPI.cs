using System;
using System.Runtime.CompilerServices;
using BepInEx.Unity.IL2CPP.Utils;
using BetterAmongUs.Network.Loaders;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;
using UnityEngine.Networking;

namespace BetterAmongUs.Network
{
	// Token: 0x0200003D RID: 61
	
	
	internal class GithubAPI : MonoBehaviour
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00009C34 File Offset: 0x00007E34
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00009C3B File Offset: 0x00007E3B
		internal static GithubAPI Instance { get; private set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00009C43 File Offset: 0x00007E43
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00009C4A File Offset: 0x00007E4A
		internal static bool HasConnectedAPI { get; private set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00009C52 File Offset: 0x00007E52
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00009C59 File Offset: 0x00007E59
		internal static bool Finished { get; private set; }

		// Token: 0x060000CA RID: 202 RVA: 0x00009C64 File Offset: 0x00007E64
		internal static void Connect()
		{
			bool flag = GithubAPI.hasTryConnect;
			if (!flag)
			{
				GithubAPI.hasTryConnect = true;
				GameObject gameObject = new GameObject("GithubAPI(BAU)");
				gameObject.hideFlags = (HideFlags)61;
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				GithubAPI.Instance = gameObject.AddComponent<GithubAPI>();
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00009CAB File Offset: 0x00007EAB
		internal void Start()
		{
			this.ConnectToAPI();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00009CB8 File Offset: 0x00007EB8
		[HideFromIl2Cpp]
		private void ConnectToAPI()
		{
			this.ConnectToAPIUsers();
			NewsLoader newsLoader = base.gameObject.AddComponent<NewsLoader>();
			MonoBehaviourExtensions.StartCoroutine(this, newsLoader.CoFetchNewsData());
			UpdateLoader updateLoader = base.gameObject.AddComponent<UpdateLoader>();
			MonoBehaviourExtensions.StartCoroutine(this, updateLoader.CoFetchUpdateData());
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00009CFF File Offset: 0x00007EFF
		[HideFromIl2Cpp]
		private void ConnectToAPIUsers()
		{
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00009D04 File Offset: 0x00007F04
		internal static void SetConnectedAPI(UnityWebRequest www, bool hasErrored)
		{
			bool flag = www.result == UnityEngine.Networking.UnityWebRequest.Result.ConnectionError || www.result == UnityEngine.Networking.UnityWebRequest.Result.ProtocolError || hasErrored;
			if (flag)
			{
				GithubAPI.HasConnectedAPI = false;
			}
			else
			{
				GithubAPI.HasConnectedAPI = true;
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00009D40 File Offset: 0x00007F40
		internal static bool IsInternetAvailable()
		{
			NetworkReachability internetReachability = Application.internetReachability;
			bool flag = false;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				UnityWebRequest unityWebRequest = null;
				bool flag2;
				try
				{
					unityWebRequest = UnityWebRequest.Get("https://clients3.google.com/generate_204");
					unityWebRequest.SendWebRequest();
					while (!unityWebRequest.isDone)
					{
					}
					flag2 = (unityWebRequest.result == UnityEngine.Networking.UnityWebRequest.Result.Success && unityWebRequest.responseCode == 204L);
				}
				catch
				{
					flag2 = false;
				}
				finally
				{
					bool flag3 = unityWebRequest != null;
					if (flag3)
					{
						unityWebRequest.Dispose();
					}
				}
				result = flag2;
			}
			return result;
		}

		// Token: 0x04000077 RID: 119
		private static bool hasTryConnect;
	}
}
