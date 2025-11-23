using System;
using System.Runtime.CompilerServices;
using System.Text;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Modules;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Patches.Managers
{
	// Token: 0x0200000D RID: 13
	
	
	[HarmonyPatch(typeof(FindGameMoreInfoPopup))]
	internal static class FindGameMoreInfoPopupPatch
	{
		// Token: 0x0600004C RID: 76 RVA: 0x0000393C File Offset: 0x00001B3C
		[HarmonyPatch("SetupInfo")]
		[HarmonyPostfix]
		private static void SetupInfo_Postfix(FindGameMoreInfoPopup __instance)
		{
			FindGameMoreInfoPopupPatch._findGameMoreInfoPopup = __instance;
			bool flag = FindGameMoreInfoPopupPatch._textBox == null;
			if (flag)
			{
				FindGameMoreInfoPopupPatch._textBox = UnityEngine.Object.Instantiate<InfoTextBox>(DestroyableSingleton<AccountManager>.Instance.genericInfoDisplayBox, __instance.transform);
				FindGameMoreInfoPopupPatch._textBox.enabled = false;
				FindGameMoreInfoPopupPatch._textBox.name = "SettingsInfo";
				FindGameMoreInfoPopupPatch._textBox.gameObject.SetActive(true);
				FindGameMoreInfoPopupPatch._textBox.SetOneButton();
				FindGameMoreInfoPopupPatch._textBox.button1.gameObject.SetActive(false);
				FindGameMoreInfoPopupPatch._textBox.bodyText.fontSizeMin = 1.35f;
				FindGameMoreInfoPopupPatch._textBox.bodyText.transform.localPosition = new Vector3(0f, 0.923f, 0f);
				FindGameMoreInfoPopupPatch._textBox.background.transform.localScale = new Vector3(0.4f, 1f, 1f);
				FindGameMoreInfoPopupPatch._textBox.transform.Find("Fill").gameObject.SetActive(false);
				TransitionOpen component = FindGameMoreInfoPopupPatch._textBox.transform.GetComponent<TransitionOpen>();
				bool flag2 = component != null;
				if (flag2)
				{
					component.DestroyMono();
				}
				FindGameMoreInfoPopupPatch._textBox.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
				AspectPosition aspectPosition = FindGameMoreInfoPopupPatch._textBox.gameObject.AddComponent<AspectPosition>();
				aspectPosition.Alignment = (AspectPosition.EdgeAlignments)6;
				aspectPosition.DistanceFromEdge = new Vector3(0.9f, 1.3f, -10f);
				aspectPosition.AdjustPosition();
			}
			FindGameMoreInfoPopupPatch.ShowAll();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003ADC File Offset: 0x00001CDC
		private static void ShowAll()
		{
			bool flag = FindGameMoreInfoPopupPatch._findGameMoreInfoPopup == null;
			if (!flag)
			{
				FindGameMoreInfoPopupPatch._sb.Clear();
				IGameOptions options = FindGameMoreInfoPopupPatch._findGameMoreInfoPopup.gameListing.Options;
				GameModes gameMode = options.GameMode;
				bool flag2 = gameMode == (GameModes)1 || gameMode == (GameModes)3;
				bool flag3 = flag2;
				if (flag3)
				{
					StringNames optName = (StringNames)133;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
					defaultInterpolatedStringHandler.AppendFormatted<int>(options.NumImpostors);
					FindGameMoreInfoPopupPatch.FormatOption(optName, defaultInterpolatedStringHandler.ToStringAndClear());
					float value;
					bool flag4 = options.TryGetFloat((FloatOptionNames)1, out value);
					if (flag4)
					{
						StringNames optName2 = (StringNames)140;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler.AppendFormatted<float>(value);
						defaultInterpolatedStringHandler.AppendLiteral("s");
						FindGameMoreInfoPopupPatch.FormatOption(optName2, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					float value2;
					bool flag5 = options.TryGetFloat((FloatOptionNames)3, out value2);
					if (flag5)
					{
						StringNames optName3 = (StringNames)139;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler.AppendFormatted<float>(value2);
						defaultInterpolatedStringHandler.AppendLiteral("x");
						FindGameMoreInfoPopupPatch.FormatOption(optName3, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					int value3;
					bool flag6 = options.TryGetInt((Int32OptionNames)2, out value3);
					if (flag6)
					{
						FindGameMoreInfoPopupPatch.FormatOption((StringNames)141, FindGameMoreInfoPopupPatch.GetKillDistance(value3));
					}
					FindGameMoreInfoPopupPatch.AddBreak();
					float value4;
					bool flag7 = options.TryGetFloat((FloatOptionNames)2, out value4);
					if (flag7)
					{
						StringNames optName4 = (StringNames)137;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler.AppendFormatted<float>(value4);
						defaultInterpolatedStringHandler.AppendLiteral("x");
						FindGameMoreInfoPopupPatch.FormatOption(optName4, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					float value5;
					bool flag8 = options.TryGetFloat((FloatOptionNames)4, out value5);
					if (flag8)
					{
						StringNames optName5 = (StringNames)138;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler.AppendFormatted<float>(value5);
						defaultInterpolatedStringHandler.AppendLiteral("x");
						FindGameMoreInfoPopupPatch.FormatOption(optName5, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					FindGameMoreInfoPopupPatch.AddBreak();
					int value6;
					bool flag9 = options.TryGetInt((Int32OptionNames)3, out value6);
					if (flag9)
					{
						StringNames optName6 = (StringNames)134;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
						defaultInterpolatedStringHandler.AppendFormatted<int>(value6);
						FindGameMoreInfoPopupPatch.FormatOption(optName6, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					int value7;
					bool flag10 = options.TryGetInt((Int32OptionNames)4, out value7);
					if (flag10)
					{
						StringNames optName7 = (StringNames)162;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler.AppendFormatted<int>(value7);
						defaultInterpolatedStringHandler.AppendLiteral("s");
						FindGameMoreInfoPopupPatch.FormatOption(optName7, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					int value8;
					bool flag11 = options.TryGetInt((Int32OptionNames)5, out value8);
					if (flag11)
					{
						StringNames optName8 = (StringNames)135;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler.AppendFormatted<int>(value8);
						defaultInterpolatedStringHandler.AppendLiteral("s");
						FindGameMoreInfoPopupPatch.FormatOption(optName8, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					int value9;
					bool flag12 = options.TryGetInt((Int32OptionNames)6, out value9);
					if (flag12)
					{
						StringNames optName9 = (StringNames)136;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler.AppendFormatted<int>(value9);
						defaultInterpolatedStringHandler.AppendLiteral("s");
						FindGameMoreInfoPopupPatch.FormatOption(optName9, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					bool @bool;
					bool flag13 = options.TryGetBool((BoolOptionNames)4, out @bool);
					if (flag13)
					{
						FindGameMoreInfoPopupPatch.FormatOption((StringNames)275, FindGameMoreInfoPopupPatch.FormatBool(@bool));
					}
					bool bool2;
					bool flag14 = options.TryGetBool((BoolOptionNames)3, out bool2);
					if (flag14)
					{
						FindGameMoreInfoPopupPatch.FormatOption((StringNames)272, FindGameMoreInfoPopupPatch.FormatBool(bool2));
					}
					FindGameMoreInfoPopupPatch.AddBreak();
					int value10;
					bool flag15 = options.TryGetInt((Int32OptionNames)13, out value10);
					if (flag15)
					{
						FindGameMoreInfoPopupPatch.FormatOption((StringNames)276, FindGameMoreInfoPopupPatch.GetTaskBarMode(value10));
					}
					int value11;
					bool flag16 = options.TryGetInt((Int32OptionNames)10, out value11);
					if (flag16)
					{
						StringNames optName10 = (StringNames)142;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
						defaultInterpolatedStringHandler.AppendFormatted<int>(value11);
						FindGameMoreInfoPopupPatch.FormatOption(optName10, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					int value12;
					bool flag17 = options.TryGetInt((Int32OptionNames)12, out value12);
					if (flag17)
					{
						StringNames optName11 = (StringNames)143;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
						defaultInterpolatedStringHandler.AppendFormatted<int>(value12);
						FindGameMoreInfoPopupPatch.FormatOption(optName11, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					int value13;
					bool flag18 = options.TryGetInt((Int32OptionNames)11, out value13);
					if (flag18)
					{
						StringNames optName12 = (StringNames)144;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
						defaultInterpolatedStringHandler.AppendFormatted<int>(value13);
						FindGameMoreInfoPopupPatch.FormatOption(optName12, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					bool bool3;
					bool flag19 = options.TryGetBool((BoolOptionNames)1, out bool3);
					if (flag19)
					{
						FindGameMoreInfoPopupPatch.FormatOption((StringNames)273, FindGameMoreInfoPopupPatch.FormatBool(bool3));
					}
				}
				else
				{
					gameMode = options.GameMode;
					flag2 = (gameMode == (GameModes)2 || gameMode == (GameModes)4);
					bool flag20 = flag2;
					if (flag20)
					{
						float value14;
						bool flag21 = options.TryGetFloat((FloatOptionNames)2, out value14);
						if (flag21)
						{
							StringNames optName13 = (StringNames)137;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
							defaultInterpolatedStringHandler2.AppendFormatted<float>(value14);
							defaultInterpolatedStringHandler2.AppendLiteral("x");
							FindGameMoreInfoPopupPatch.FormatOption(optName13, defaultInterpolatedStringHandler2.ToStringAndClear());
						}
						float value15;
						bool flag22 = options.TryGetFloat((FloatOptionNames)102, out value15);
						if (flag22)
						{
							StringNames optName14 = (StringNames)2703;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 1);
							defaultInterpolatedStringHandler3.AppendFormatted<float>(value15);
							defaultInterpolatedStringHandler3.AppendLiteral("s");
							FindGameMoreInfoPopupPatch.FormatOption(optName14, defaultInterpolatedStringHandler3.ToStringAndClear());
						}
						float value16;
						bool flag23 = options.TryGetFloat((FloatOptionNames)4, out value16);
						if (flag23)
						{
							StringNames optName15 = (StringNames)138;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(1, 1);
							defaultInterpolatedStringHandler4.AppendFormatted<float>(value16);
							defaultInterpolatedStringHandler4.AppendLiteral("x");
							FindGameMoreInfoPopupPatch.FormatOption(optName15, defaultInterpolatedStringHandler4.ToStringAndClear());
						}
						int value17;
						bool flag24 = options.TryGetInt((Int32OptionNames)101, out value17);
						if (flag24)
						{
							StringNames optName16 = (StringNames)2700;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(0, 1);
							defaultInterpolatedStringHandler5.AppendFormatted<int>(value17);
							FindGameMoreInfoPopupPatch.FormatOption(optName16, defaultInterpolatedStringHandler5.ToStringAndClear());
						}
						bool bool4;
						bool flag25 = options.TryGetBool((BoolOptionNames)6, out bool4);
						if (flag25)
						{
							FindGameMoreInfoPopupPatch.FormatOption((StringNames)2716, FindGameMoreInfoPopupPatch.FormatBool(bool4));
						}
						float value18;
						bool flag26 = options.TryGetFloat((FloatOptionNames)100, out value18);
						if (flag26)
						{
							StringNames optName17 = (StringNames)2701;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(1, 1);
							defaultInterpolatedStringHandler6.AppendFormatted<float>(value18);
							defaultInterpolatedStringHandler6.AppendLiteral("s");
							FindGameMoreInfoPopupPatch.FormatOption(optName17, defaultInterpolatedStringHandler6.ToStringAndClear());
						}
						float value19;
						bool flag27 = options.TryGetFloat((FloatOptionNames)105, out value19);
						if (flag27)
						{
							StringNames optName18 = (StringNames)2706;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(1, 1);
							defaultInterpolatedStringHandler7.AppendFormatted<float>(value19);
							defaultInterpolatedStringHandler7.AppendLiteral("x");
							FindGameMoreInfoPopupPatch.FormatOption(optName18, defaultInterpolatedStringHandler7.ToStringAndClear());
						}
						bool bool5;
						bool flag28 = options.TryGetBool((BoolOptionNames)10, out bool5);
						if (flag28)
						{
							FindGameMoreInfoPopupPatch.FormatOption((StringNames)2727, FindGameMoreInfoPopupPatch.FormatBool(bool5));
						}
						FindGameMoreInfoPopupPatch.AddBreak();
						float value20;
						bool flag29 = options.TryGetFloat((FloatOptionNames)106, out value20);
						if (flag29)
						{
							StringNames optName19 = (StringNames)2707;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(1, 1);
							defaultInterpolatedStringHandler8.AppendFormatted<float>(value20);
							defaultInterpolatedStringHandler8.AppendLiteral("x");
							FindGameMoreInfoPopupPatch.FormatOption(optName19, defaultInterpolatedStringHandler8.ToStringAndClear());
						}
						float value21;
						bool flag30 = options.TryGetFloat((FloatOptionNames)3, out value21);
						if (flag30)
						{
							StringNames optName20 = (StringNames)139;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler9 = new DefaultInterpolatedStringHandler(1, 1);
							defaultInterpolatedStringHandler9.AppendFormatted<float>(value21);
							defaultInterpolatedStringHandler9.AppendLiteral("x");
							FindGameMoreInfoPopupPatch.FormatOption(optName20, defaultInterpolatedStringHandler9.ToStringAndClear());
						}
						FindGameMoreInfoPopupPatch.AddBreak();
						float value22;
						bool flag31 = options.TryGetFloat((FloatOptionNames)101, out value22);
						if (flag31)
						{
							StringNames optName21 = (StringNames)2717;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler10 = new DefaultInterpolatedStringHandler(1, 1);
							defaultInterpolatedStringHandler10.AppendFormatted<float>(value22);
							defaultInterpolatedStringHandler10.AppendLiteral("s");
							FindGameMoreInfoPopupPatch.FormatOption(optName21, defaultInterpolatedStringHandler10.ToStringAndClear());
						}
						bool bool6 = false;
						bool flag32 = options.TryGetBool((BoolOptionNames)9, out bool6);
						if (flag32)
						{
							FindGameMoreInfoPopupPatch.FormatOption((StringNames)2723, FindGameMoreInfoPopupPatch.FormatBool(bool6));
						}
						float value23 = 0f;
						bool flag33 = options.TryGetFloat((FloatOptionNames)103, out value23);
						if (flag33)
						{
							StringNames optName22 = (StringNames)2719;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler11 = new DefaultInterpolatedStringHandler(1, 1);
							defaultInterpolatedStringHandler11.AppendFormatted<float>(value23);
							defaultInterpolatedStringHandler11.AppendLiteral("x");
							FindGameMoreInfoPopupPatch.FormatOption(optName22, defaultInterpolatedStringHandler11.ToStringAndClear());
						}
						float value24 = 0f;
						bool flag34 = options.TryGetFloat((FloatOptionNames)104, out value24);
						if (flag34)
						{
							StringNames optName23 = (StringNames)2724;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler12 = new DefaultInterpolatedStringHandler(1, 1);
							defaultInterpolatedStringHandler12.AppendFormatted<float>(value24);
							defaultInterpolatedStringHandler12.AppendLiteral("s");
							FindGameMoreInfoPopupPatch.FormatOption(optName23, defaultInterpolatedStringHandler12.ToStringAndClear());
						}
						bool bool7 = false;
						bool flag35 = options.TryGetBool((BoolOptionNames)8, out bool7);
						if (flag35)
						{
							FindGameMoreInfoPopupPatch.FormatOption((StringNames)2721, FindGameMoreInfoPopupPatch.FormatBool(bool7));
						}
						FindGameMoreInfoPopupPatch.AddBreak();
						int value25 = 0;
						bool flag36 = options.TryGetInt((Int32OptionNames)10, out value25);
						if (flag36)
						{
							StringNames optName24 = (StringNames)142;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler13 = new DefaultInterpolatedStringHandler(0, 1);
							defaultInterpolatedStringHandler13.AppendFormatted<int>(value25);
							FindGameMoreInfoPopupPatch.FormatOption(optName24, defaultInterpolatedStringHandler13.ToStringAndClear());
						}
						int value26 = 0;
						bool flag37 = options.TryGetInt((Int32OptionNames)12, out value26);
						if (flag37)
						{
							StringNames optName25 = (StringNames)143;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler14 = new DefaultInterpolatedStringHandler(0, 1);
							defaultInterpolatedStringHandler14.AppendFormatted<int>(value26);
							FindGameMoreInfoPopupPatch.FormatOption(optName25, defaultInterpolatedStringHandler14.ToStringAndClear());
						}
						int value27 = 0;
						bool flag38 = options.TryGetInt((Int32OptionNames)11, out value27);
						if (flag38)
						{
							StringNames optName26 = (StringNames)144;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler15 = new DefaultInterpolatedStringHandler(0, 1);
							defaultInterpolatedStringHandler15.AppendFormatted<int>(value27);
							FindGameMoreInfoPopupPatch.FormatOption(optName26, defaultInterpolatedStringHandler15.ToStringAndClear());
						}
					}
				}
				bool flag39 = FindGameMoreInfoPopupPatch._textBox != null;
				if (flag39)
				{
					FindGameMoreInfoPopupPatch._textBox.SetText(FindGameMoreInfoPopupPatch._sb.ToString());
				}
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000043AC File Offset: 0x000025AC
		private static void FormatOption(StringNames optName, string value)
		{
			StringBuilder sb = FindGameMoreInfoPopupPatch._sb;
			StringBuilder stringBuilder = sb;
			StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(36, 2, sb);
			appendInterpolatedStringHandler.AppendFormatted(Translator.GetString(optName));
			appendInterpolatedStringHandler.AppendLiteral("<#989898>:</color> <#CFCF00>");
			appendInterpolatedStringHandler.AppendFormatted(value);
			appendInterpolatedStringHandler.AppendLiteral("</color>");
			stringBuilder.AppendLine(ref appendInterpolatedStringHandler);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00004407 File Offset: 0x00002607
		private static void AddBreak()
		{
			FindGameMoreInfoPopupPatch._sb.AppendLine("<#999999>----------------------</color>");
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000441C File Offset: 0x0000261C
		private static string FormatBool(bool @bool)
		{
			bool flag = !@bool;
			string result;
			if (flag)
			{
				result = "<#FF000A>Off</color>";
			}
			else
			{
				result = "<#19FF00>On</color>";
			}
			return result;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00004444 File Offset: 0x00002644
		private static string GetKillDistance(int value)
		{
			string result;
			switch (value)
			{
			case 0:
				result = Translator.GetString("204", null, false, true, false);
				break;
			case 1:
				result = Translator.GetString("205", null, false, true, false);
				break;
			case 2:
				result = Translator.GetString("206", null, false, true, false);
				break;
			default:
				result = string.Empty;
				break;
			}
			return result;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000044A8 File Offset: 0x000026A8
		private static string GetTaskBarMode(int value)
		{
			string result;
			switch (value)
			{
			case 0:
				result = Translator.GetString("277", null, false, true, false);
				break;
			case 1:
				result = Translator.GetString("278", null, false, true, false);
				break;
			case 2:
				result = Translator.GetString("279", null, false, true, false);
				break;
			default:
				result = string.Empty;
				break;
			}
			return result;
		}

		// Token: 0x04000026 RID: 38
		private static InfoTextBox _textBox;

		// Token: 0x04000027 RID: 39
		private static FindGameMoreInfoPopup _findGameMoreInfoPopup;

		// Token: 0x04000028 RID: 40
		private static readonly StringBuilder _sb = new StringBuilder();
	}
}
