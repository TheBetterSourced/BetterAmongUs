using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx.Unity.IL2CPP.Utils;
using BetterAmongUs.Network.Configs;
using BetterAmongUs.Network.Loaders;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BetterAmongUs.Network
{
	// Token: 0x02000041 RID: 65
	
	
	internal class UpdateManager : MonoBehaviour
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000DB RID: 219 RVA: 0x0000A13C File Offset: 0x0000833C
		// (set) Token: 0x060000DC RID: 220 RVA: 0x0000A143 File Offset: 0x00008343
		internal static UpdateManager Instance { get; private set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000DD RID: 221 RVA: 0x0000A14B File Offset: 0x0000834B
		// (set) Token: 0x060000DE RID: 222 RVA: 0x0000A152 File Offset: 0x00008352
		internal static bool WaitForRestart { get; private set; }

		// Token: 0x060000DF RID: 223 RVA: 0x0000A15C File Offset: 0x0000835C
		internal static void Init()
		{
			GameObject gameObject = new GameObject("UpdateManager(BAU)");
			gameObject.hideFlags = (HideFlags)61;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			UpdateManager.Instance = gameObject.AddComponent<UpdateManager>();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000A194 File Offset: 0x00008394
		internal void OnMainMenu()
		{
			DoNotPressButton doNotPress = UnityEngine.Object.FindObjectOfType<DoNotPressButton>(true);
			bool flag = doNotPress != null;
			if (flag)
			{
				GameObject gameObject = doNotPress.gameObject;
				UpdateData updateInfo = UpdateLoader.UpdateInfo;
				gameObject.SetActive(updateInfo != null && updateInfo.IsNewUpdate() && !UpdateManager.WaitForRestart);
				DoNotPressButton doNotPress3 = doNotPress;
				Transform transform = doNotPress.transform.Find("ButtonPressed");
				bool flag2 = transform == null;
				SpriteRenderer pressedSprite;
				if (flag2)
				{
					pressedSprite = null;
				}
				else
				{
					GameObject gameObject2 = transform.gameObject;
					pressedSprite = ((gameObject2 != null) ? gameObject2.GetComponent<SpriteRenderer>() : null);
				}
				doNotPress3.pressedSprite = pressedSprite;
				DoNotPressButton doNotPress2 = doNotPress;
				Transform transform2 = doNotPress.transform.Find("ButtonUnpressed");
				bool flag3 = transform2 == null;
				SpriteRenderer unpressedSprite;
				if (flag3)
				{
					unpressedSprite = null;
				}
				else
				{
					GameObject gameObject3 = transform2.gameObject;
					unpressedSprite = ((gameObject3 != null) ? gameObject3.GetComponent<SpriteRenderer>() : null);
				}
				doNotPress2.unpressedSprite = unpressedSprite;
				doNotPress.pressedSprite.enabled = false;
				doNotPress.pressedSprite.color = new Color(0.15f, 0.8f, 0.4f);
				doNotPress.unpressedSprite.color = new Color(0.15f, 0.8f, 0.4f);
				PassiveButton component = doNotPress.GetComponent<PassiveButton>();
				bool flag4 = component != null;
				if (flag4)
				{
					component.OnClick = new Button.ButtonClickedEvent();
					component.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
					{
						bool flag5 = this.AmUpdateing || UpdateManager.WaitForRestart;
						if (!flag5)
						{
							MonoBehaviourExtensions.StartCoroutine(this, this.CoPressDownload(doNotPress));
						}
					});
				}
				GameObject gameObject4 = new GameObject("Update(TMP)");
				gameObject4.transform.SetParent(doNotPress.transform, false);
				gameObject4.transform.localPosition = new Vector3(-0.1018f, -0.1883f, 0f);
				TextMeshPro textMeshPro = gameObject4.AddComponent<TextMeshPro>();
				textMeshPro.color = Color.black;
				textMeshPro.fontSize = 1.5f;
				textMeshPro.alignment = (TextAlignmentOptions)514;
				textMeshPro.horizontalAlignment = (HorizontalAlignmentOptions)2;
				textMeshPro.SetText("Update", true);
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000A3F0 File Offset: 0x000085F0
		private void Start()
		{
			string path = Assembly.GetExecutingAssembly().Location + ".old";
			bool flag = File.Exists(path);
			if (flag)
			{
				File.Delete(path);
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000A426 File Offset: 0x00008626
		private IEnumerator CoPressDownload(DoNotPressButton button)
		{
			yield break;
		}

		// Token: 0x0400007E RID: 126
		private bool AmUpdateing;

		// Token: 0x0400007F RID: 127
		private GameObject mainMenu;

		// Token: 0x04000080 RID: 128
		private GameObject ambience;
	}
}
