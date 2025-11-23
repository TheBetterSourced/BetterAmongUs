using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using BetterAmongUs.Helpers;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace BetterAmongUs.Modules
{
	// Token: 0x0200005C RID: 92
	
	
	internal static class Translator
	{
		// Token: 0x06000206 RID: 518 RVA: 0x0001010A File Offset: 0x0000E30A
		internal static void Init()
		{
			Logger.Log("Loading language files...", "Translator", true, System.ConsoleColor.White, false);
			Translator.LoadLanguages();
			Logger.Log("Language files loaded successfully", "Translator", true, System.ConsoleColor.White, false);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0001013C File Offset: 0x0000E33C
		private static void LoadLanguages()
		{
			try
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				string[] jsonResourceNames = Translator.GetJsonResourceNames(executingAssembly);
				Translator.TranslateMaps = new Dictionary<string, Dictionary<int, string>>();
				bool flag = jsonResourceNames.Length == 0;
				if (flag)
				{
					Logger.Error("JSON translation files do not exist.", "Translator", false, true);
				}
				else
				{
					foreach (string resourceName in jsonResourceNames)
					{
						Translator.LoadLanguageFile(executingAssembly, resourceName);
					}
					Translator.TranslateIdLookup = Translator.TranslateIdLookup.OrderBy(delegate(KeyValuePair<string, int> kvp)
					{
						KeyValuePair<string, int> keyValuePair = kvp;
						return keyValuePair.Value;
					}).ToDictionary((KeyValuePair<string, int> kvp) => kvp.Key, (KeyValuePair<string, int> kvp) => kvp.Value);
				}
			}
			catch (System.Exception value)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Error loading languages: ");
				defaultInterpolatedStringHandler.AppendFormatted<System.Exception>(value);
				Logger.Error(defaultInterpolatedStringHandler.ToStringAndClear(), "Translator", false, true);
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0001026C File Offset: 0x0000E46C
		private static string[] GetJsonResourceNames(Assembly assembly)
		{
			return (from resourceName in assembly.GetManifestResourceNames()
			where resourceName.StartsWith("BetterAmongUs.Resources.Lang") && resourceName.EndsWith(".json")
			select resourceName).ToArray<string>();
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000102B0 File Offset: 0x0000E4B0
		private static void LoadLanguageFile(Assembly assembly, string resourceName)
		{
			try
			{
				using (Stream manifestResourceStream = assembly.GetManifestResourceStream(resourceName))
				{
					bool flag = manifestResourceStream != null;
					if (flag)
					{
						using (StreamReader streamReader = new StreamReader(manifestResourceStream))
						{
							Dictionary<string, string> dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(streamReader.ReadToEnd(), (JsonSerializerOptions)null);
							bool flag2 = dictionary == null;
							if (flag2)
							{
								Logger.Error("Failed to deserialize JSON from " + resourceName, "Translator", false, true);
							}
							else
							{
								string s;
								int num = 0;
								bool flag3 = dictionary.TryGetValue("LanguageID", out s) && int.TryParse(s, out num);
								if (flag3)
								{
									dictionary.Remove("LanguageID");
									int num2 = "BetterAmongUs.Resources.Lang".Length + 1;
									string key = resourceName.Substring(num2, resourceName.Length - 5 - num2);
									Translator.TranslateIdLookup[key] = (int)(SupportedLangs)num;
									Translator.MergeTranslations(Translator.TranslateMaps, num, dictionary);
								}
								else
								{
									Logger.Error("Invalid JSON format in " + resourceName + ": Missing or invalid 'LanguageID' field.", "Translator", false, true);
								}
							}
						}
					}
				}
			}
			catch (System.Exception value)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 2);
				defaultInterpolatedStringHandler.AppendLiteral("Error loading language file ");
				defaultInterpolatedStringHandler.AppendFormatted(resourceName);
				defaultInterpolatedStringHandler.AppendLiteral(": ");
				defaultInterpolatedStringHandler.AppendFormatted<System.Exception>(value);
				Logger.Error(defaultInterpolatedStringHandler.ToStringAndClear(), "Translator", false, true);
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00010460 File Offset: 0x0000E660
		private static void MergeTranslations(Dictionary<string, Dictionary<int, string>> translationMaps, int languageId, Dictionary<string, string> translations)
		{
			foreach (KeyValuePair<string, string> keyValuePair in translations)
			{
				string text;
				string text2;
				keyValuePair.Deconstruct(out text, out text2);
				string key = text;
				string text3 = text2;
				bool flag = !translationMaps.ContainsKey(key);
				if (flag)
				{
					translationMaps[key] = new Dictionary<int, string>();
				}
				string value = text3.Replace("\\n", "\n").Replace("\\r", "\r");
				translationMaps[key][languageId] = value;
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00010514 File Offset: 0x0000E714
		internal static int GetLanguageIdByName(string name)
		{
			int num;
			bool flag = Translator.TranslateIdLookup.TryGetValue(name, out num);
			int result;
			if (flag)
			{
				result = num;
			}
			else
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00010540 File Offset: 0x0000E740
		internal static string GetString(string key, Dictionary<string, string> replacements = null, bool useConsoleLanguage = false, bool showInvalid = true, bool useVanilla = false)
		{
			string result;
			if (useVanilla)
			{
				result = Translator.GetVanillaString(key, showInvalid);
			}
			else
			{
				SupportedLangs targetLanguageId = Translator.GetTargetLanguageId(useConsoleLanguage);
				result = Translator.ApplyReplacements(Translator.GetString(key, targetLanguageId, showInvalid), replacements);
			}
			return result;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00010578 File Offset: 0x0000E778
		internal static string GetString(string key, SupportedLangs languageId, bool showInvalid = true)
		{
			string text = showInvalid ? ("<INVALID:" + key + ">") : key;
			string result;
			try
			{
				Dictionary<int, string> languageMap;
				bool flag = Translator.TranslateMaps.TryGetValue(key, out languageMap);
				if (flag)
				{
					string translationFromMap = Translator.GetTranslationFromMap(key, languageId, languageMap, showInvalid);
					bool flag2 = translationFromMap != null;
					if (flag2)
					{
						return translationFromMap;
					}
				}
				result = Translator.GetVanillaStringFallback(key, text);
			}
			catch (System.Exception value)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
				defaultInterpolatedStringHandler.AppendLiteral("Error retrieving string [");
				defaultInterpolatedStringHandler.AppendFormatted(key);
				defaultInterpolatedStringHandler.AppendLiteral("]: ");
				defaultInterpolatedStringHandler.AppendFormatted<System.Exception>(value);
				Logger.Error(defaultInterpolatedStringHandler.ToStringAndClear(), "Translator", false, true);
				result = text;
			}
			return result;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00010644 File Offset: 0x0000E844
		private static string GetTranslationFromMap(string key, SupportedLangs languageId, Dictionary<int, string> languageMap, bool showInvalid)
		{
			string text;
			bool flag = languageMap.TryGetValue((int)languageId, out text) && !string.IsNullOrEmpty(text);
			string result;
			if (flag)
			{
				bool flag2 = !Translator.IsChineseLanguage(languageId) && Translator.ContainsChineseCharacters(text);
				if (flag2)
				{
					string @string = Translator.GetString(key, (SupportedLangs)13, showInvalid);
					bool flag3 = text == @string;
					if (flag3)
					{
						return Translator.GetEnglishFallback(key);
					}
				}
				result = text;
			}
			else
			{
				result = Translator.GetString(key, 0, showInvalid);
			}
			return result;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x000106C0 File Offset: 0x0000E8C0
		private static string GetVanillaString(string key, bool showInvalid)
		{
			StringNames stringNames;
			bool flag = System.Enum.TryParse<StringNames>(key, out stringNames);
			string result;
			if (flag)
			{
				result = DestroyableSingleton<TranslationController>.Instance.GetString(stringNames, (Il2CppReferenceArray<Il2CppSystem.Object>)null);
			}
			else
			{
				bool flag2 = !showInvalid;
				if (flag2)
				{
					result = key;
				}
				else
				{
					result = "<INVALID:" + key + "> (vanillaStr)";
				}
			}
			return result;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00010714 File Offset: 0x0000E914
		private static string GetVanillaStringFallback(string key, string fallbackText)
		{
			StringNames[] array = EnumHelper.GetAllValues<StringNames>().Where(delegate(StringNames x)
			{
				StringNames stringNames = x;
				return stringNames.ToString() == key;
			}).ToArray<StringNames>();
			bool flag = array.Length == 0;
			string result;
			if (flag)
			{
				result = fallbackText;
			}
			else
			{
				result = Translator.GetString(array[0]);
			}
			return result;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00010768 File Offset: 0x0000E968
		internal static string GetString(StringNames stringName)
		{
			return DestroyableSingleton<TranslationController>.Instance.GetString(stringName, (Il2CppReferenceArray<Il2CppSystem.Object>)null);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0001078C File Offset: 0x0000E98C
		internal static SupportedLangs GetTargetLanguageId(bool useConsoleLanguage = false)
		{
			SupportedLangs result;
			if (useConsoleLanguage)
			{
				result = 0;
			}
			else
			{
				bool value = BAUPlugin.ForceOwnLanguage.Value;
				if (value)
				{
					result = Translator.GetUserSystemLanguage();
				}
				else
				{
					bool flag = !DestroyableSingleton<TranslationController>.InstanceExists;
					if (flag)
					{
						result = 0;
					}
					else
					{
						result = DestroyableSingleton<TranslationController>.Instance.currentLanguage.languageID;
					}
				}
			}
			return result;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x000107E0 File Offset: 0x0000E9E0
		internal static SupportedLangs GetUserSystemLanguage()
		{
			SupportedLangs result;
			try
			{
				string name = CultureInfo.CurrentUICulture.Name;
				bool flag = name != null;
				SupportedLangs supportedLangs;
				if (flag)
				{
					bool flag2 = name.StartsWith("zh_CHT");
					if (flag2)
					{
						supportedLangs = (SupportedLangs)14;
						goto IL_81;
					}
					bool flag3 = name.StartsWith("zh");
					if (flag3)
					{
						supportedLangs = (SupportedLangs)13;
						goto IL_81;
					}
					bool flag4 = name.StartsWith("ru");
					if (flag4)
					{
						supportedLangs = (SupportedLangs)5;
						goto IL_81;
					}
					bool flag5 = name.StartsWith("en");
					if (flag5)
					{
						supportedLangs = 0;
						goto IL_81;
					}
				}
				supportedLangs = DestroyableSingleton<TranslationController>.Instance.currentLanguage.languageID;
				IL_81:
				result = supportedLangs;
			}
			catch
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00010894 File Offset: 0x0000EA94
		private static string ApplyReplacements(string text, Dictionary<string, string> replacements)
		{
			bool flag = replacements == null;
			string result;
			if (flag)
			{
				result = text;
			}
			else
			{
				foreach (KeyValuePair<string, string> keyValuePair in replacements)
				{
					text = text.Replace(keyValuePair.Key, keyValuePair.Value);
				}
				result = text;
			}
			return result;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00010908 File Offset: 0x0000EB08
		private static string GetEnglishFallback(string key)
		{
			return Translator.GetString(key, 0, true);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00010924 File Offset: 0x0000EB24
		private static bool IsChineseLanguage(SupportedLangs languageId)
		{
			return (int)languageId - 13 <= 1;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00010940 File Offset: 0x0000EB40
		private static bool ContainsChineseCharacters(string text)
		{
			return Regex.IsMatch(text, "[\\u4e00-\\u9fa5]");
		}

		// Token: 0x040000F9 RID: 249
		internal static Dictionary<string, int> TranslateIdLookup = new Dictionary<string, int>();

		// Token: 0x040000FA RID: 250
		internal static Dictionary<string, Dictionary<int, string>> TranslateMaps = new Dictionary<string, Dictionary<int, string>>();

		// Token: 0x040000FB RID: 251
		private const string ResourcePath = "BetterAmongUs.Resources.Lang";
	}
}
