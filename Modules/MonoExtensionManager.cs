using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BepInEx.Unity.IL2CPP.Utils;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace BetterAmongUs.Modules
{
	// Token: 0x0200005A RID: 90
	
	
	internal static class MonoExtensionManager
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x0000F630 File Offset: 0x0000D830
		internal static T Get<T>(MonoBehaviour mono) where T : class, IMonoExtension
		{
			bool flag = mono == null;
			T result;
			if (flag)
			{
				result = default(T);
			}
			else
			{
				System.Collections.Generic.List<MonoExtensionManager.ExtensionPair> list;
				bool flag2 = MonoExtensionManager._extensionsByBaseType.TryGetValue(mono.GetType(), out list);
				if (flag2)
				{
					foreach (MonoExtensionManager.ExtensionPair extensionPair in list)
					{
						bool flag3 = extensionPair.Base == mono;
						if (flag3)
						{
							T t = extensionPair.Extension as T;
							bool flag4 = t != null;
							if (flag4)
							{
								return t;
							}
						}
					}
				}
				result = default(T);
			}
			return result;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000F6DD File Offset: 0x0000D8DD
		internal static void RunWhenNotNull<T>(MonoBehaviour mono, System.Func<T> getExtension, Action<T> callback) where T : class, IMonoExtension
		{
			MonoBehaviourExtensions.StartCoroutine(mono, MonoExtensionManager.CoWaitForExtension<T>(getExtension, callback));
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000F6EE File Offset: 0x0000D8EE
		private static IEnumerator CoWaitForExtension<T>(System.Func<T> getExtension, Action<T> callback) where T : class, IMonoExtension
		{
			yield break;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000F704 File Offset: 0x0000D904
		internal static void CleanAll()
		{
			foreach (System.Collections.Generic.KeyValuePair<Type, System.Collections.Generic.List<MonoExtensionManager.ExtensionPair>> keyValuePair in MonoExtensionManager._extensionsByBaseType.ToArray<System.Collections.Generic.KeyValuePair<Type, System.Collections.Generic.List<MonoExtensionManager.ExtensionPair>>>())
			{
				System.Collections.Generic.List<MonoExtensionManager.ExtensionPair> value = keyValuePair.Value;
				for (int j = value.Count - 1; j >= 0; j--)
				{
					bool flag = value[j].Base == null || value[j].Extension == null;
					if (flag)
					{
						value.RemoveAt(j);
					}
				}
				bool flag2 = value.Count == 0;
				if (flag2)
				{
					MonoExtensionManager._extensionsByBaseType.Remove(keyValuePair.Key);
				}
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000F7C4 File Offset: 0x0000D9C4
		internal static bool RegisterExtension(this IMonoExtension extension)
		{
			Type type = extension.GetType().GetInterfaces().FirstOrDefault((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMonoExtension<>));
			bool flag = type == null;
			bool result;
			if (flag)
			{
				MonoBehaviour monoBehaviour = extension as MonoBehaviour;
				bool flag2 = monoBehaviour != null;
				if (flag2)
				{
					UnityEngine.Object.Destroy(monoBehaviour);
				}
				result = false;
			}
			else
			{
				Type type2 = type.GetGenericArguments()[0];
				bool flag3 = !type2.IsAssignableTo(typeof(MonoBehaviour));
				if (flag3)
				{
					MonoBehaviour monoBehaviour2 = extension as MonoBehaviour;
					bool flag4 = monoBehaviour2 != null;
					if (flag4)
					{
						UnityEngine.Object.Destroy(monoBehaviour2);
					}
					result = false;
				}
				else
				{
					MonoBehaviour monoBehaviour3 = extension as MonoBehaviour;
					bool flag5 = monoBehaviour3 == null;
					if (flag5)
					{
						result = false;
					}
					else
					{
						MonoBehaviour monoBehaviour4 = monoBehaviour3.GetComponentInChildren(Il2CppType.From(type2), true) as MonoBehaviour;
						bool flag6 = monoBehaviour4 == null;
						if (flag6)
						{
							UnityEngine.Object.Destroy(monoBehaviour3);
							result = false;
						}
						else
						{
							bool flag7 = monoBehaviour3.GetComponentsInChildren(Il2CppType.From(extension.GetType()), true).Length > 1;
							if (flag7)
							{
								UnityEngine.Object.Destroy(monoBehaviour3);
								result = false;
							}
							else
							{
								System.Collections.Generic.List<MonoExtensionManager.ExtensionPair> list;
								bool flag8 = !MonoExtensionManager._extensionsByBaseType.TryGetValue(type2, out list);
								if (flag8)
								{
									list = new System.Collections.Generic.List<MonoExtensionManager.ExtensionPair>();
									MonoExtensionManager._extensionsByBaseType[type2] = list;
								}
								list.Add(new MonoExtensionManager.ExtensionPair
								{
									Base = monoBehaviour4,
									Extension = extension
								});
								extension.BaseMono = monoBehaviour4;
								result = true;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000F95C File Offset: 0x0000DB5C
		internal static void UnregisterExtension(this IMonoExtension extension)
		{
			bool flag = extension.BaseMono == null;
			if (!flag)
			{
				System.Collections.Generic.List<MonoExtensionManager.ExtensionPair> list;
				bool flag2 = MonoExtensionManager._extensionsByBaseType.TryGetValue(extension.BaseMono.GetType(), out list);
				if (flag2)
				{
					for (int i = list.Count - 1; i >= 0; i--)
					{
						bool flag3 = list[i].Extension == extension;
						if (flag3)
						{
							list.RemoveAt(i);
							break;
						}
					}
					bool flag4 = list.Count == 0;
					if (flag4)
					{
						MonoExtensionManager._extensionsByBaseType.Remove(extension.BaseMono.GetType());
					}
				}
			}
		}

		// Token: 0x040000F8 RID: 248
		private static readonly System.Collections.Generic.Dictionary<Type, System.Collections.Generic.List<MonoExtensionManager.ExtensionPair>> _extensionsByBaseType = new System.Collections.Generic.Dictionary<Type, System.Collections.Generic.List<MonoExtensionManager.ExtensionPair>>();

		// Token: 0x02000142 RID: 322
		
		private struct ExtensionPair
		{
			// Token: 0x0400024A RID: 586
			internal MonoBehaviour Base;

			// Token: 0x0400024B RID: 587
			internal IMonoExtension Extension;
		}
	}
}
