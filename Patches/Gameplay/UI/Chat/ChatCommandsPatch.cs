using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Commands;
using BetterAmongUs.Helpers;
using BetterAmongUs.Modules;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Patches.Gameplay.UI.Chat
{
	// Token: 0x02000025 RID: 37
	
	
	[HarmonyPatch(typeof(ChatController))]
	internal static class ChatCommandsPatch
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00006ECC File Offset: 0x000050CC
		internal static string CommandPrefix
		{
			get
			{
				return BAUPlugin.CommandPrefix.Value;
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00006EE8 File Offset: 0x000050E8
		private static void HandleCommand()
		{
			bool flag = ChatCommandsPatch.closestCommand != null && ChatCommandsPatch.isTypedOut;
			if (flag)
			{
				ChatCommandsPatch.closestCommand.Run();
			}
			else
			{
				Utils.AddChatPrivate("<color=#f50000><size=150%><b>Invalid Command!</b></size></color>", "", false);
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00006F28 File Offset: 0x00005128
		[HarmonyPatch("SendChat")]
		[HarmonyPrefix]
		private static bool SendChat_Prefix(ChatController __instance)
		{
			bool flag = !ChatCommandsPatch._enabled;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = 3f - __instance.timeSinceLastMessage > 0f;
				string text = __instance.freeChatField.textArea.text;
				bool flag3 = text.StartsWith(ChatCommandsPatch.CommandPrefix) && !flag2;
				if (flag3)
				{
					ChatCommandsPatch.HandleCommand();
					bool flag4 = ChatPatch.ChatHistory.Count != 0;
					if (flag4)
					{
						List<string> chatHistory = ChatPatch.ChatHistory;
						bool flag5 = !(chatHistory[chatHistory.Count - 1] != text);
						if (flag5)
						{
							goto IL_A8;
						}
					}
					ChatPatch.ChatHistory.Add(text);
					IL_A8:
					ChatPatch.CurrentHistorySelection = ChatPatch.ChatHistory.Count;
					BaseCommand baseCommand = ChatCommandsPatch.closestCommand;
					bool flag6 = baseCommand != null && baseCommand.SetChatTimer;
					if (flag6)
					{
						__instance.timeSinceLastMessage = 0f;
					}
					__instance.freeChatField.Clear();
					__instance.quickChatMenu.Clear();
					__instance.quickChatField.Clear();
					result = false;
				}
				else
				{
					bool flag7 = GameState.IsInGame && !GameState.IsLobby && !GameState.IsFreePlay && !GameState.IsMeeting && !GameState.IsExilling && PlayerControl.LocalPlayer.IsAlive();
					if (flag7)
					{
						result = false;
					}
					else
					{
						bool flag8 = ChatPatch.ChatHistory.Count != 0;
						if (flag8)
						{
							List<string> chatHistory2 = ChatPatch.ChatHistory;
							bool flag9 = !(chatHistory2[chatHistory2.Count - 1] != text);
							if (flag9)
							{
								goto IL_191;
							}
						}
						ChatPatch.ChatHistory.Add(text);
						IL_191:
						ChatPatch.CurrentHistorySelection = ChatPatch.ChatHistory.Count;
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000070DC File Offset: 0x000052DC
		[HarmonyPatch("Toggle")]
		[HarmonyPostfix]
		private static void Awake_Postfix(ChatController __instance)
		{
			bool flag = ChatCommandsPatch.commandText == null;
			if (flag)
			{
				TextMeshPro outputText = __instance.freeChatField.textArea.outputText;
				ChatCommandsPatch.commandText = UnityEngine.Object.Instantiate<TextMeshPro>(outputText, outputText.transform.parent.transform);
				ChatCommandsPatch.commandText.transform.SetSiblingIndex(outputText.transform.GetSiblingIndex() + 1);
				GameObjectExtensions.DestroyChildren(ChatCommandsPatch.commandText.transform);
				ChatCommandsPatch.commandText.name = "CommandArea";
				ChatCommandsPatch.commandText.GetComponent<TextMeshPro>().color = new Color(1f, 1f, 1f, 0.5f);
			}
			bool flag2 = ChatCommandsPatch.commandInfo == null;
			if (flag2)
			{
				TextMeshPro outputText2 = __instance.freeChatField.textArea.outputText;
				ChatCommandsPatch.commandInfo = UnityEngine.Object.Instantiate<TextMeshPro>(outputText2, outputText2.transform.parent.transform);
				ChatCommandsPatch.commandInfo.transform.SetSiblingIndex(outputText2.transform.GetSiblingIndex() + 1);
				GameObjectExtensions.DestroyChildren(ChatCommandsPatch.commandInfo.transform);
				ChatCommandsPatch.commandInfo.transform.localPosition = new Vector3(ChatCommandsPatch.commandInfo.transform.localPosition.x, 0.45f);
				ChatCommandsPatch.commandInfo.name = "CommandInfoText";
				ChatCommandsPatch.commandInfo.GetComponent<TextMeshPro>().color = Color.yellow;
				ChatCommandsPatch.commandInfo.GetComponent<TextMeshPro>().outlineColor = new Color(0f, 0f, 0f, 1f);
				ChatCommandsPatch.commandInfo.GetComponent<TextMeshPro>().outlineWidth = 0.2f;
				ChatCommandsPatch.commandInfo.GetComponent<TextMeshPro>().characterWidthAdjustment = 1.5f;
				ChatCommandsPatch.commandInfo.GetComponent<TextMeshPro>().enableWordWrapping = false;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000072BC File Offset: 0x000054BC
		[HarmonyPatch("Update")]
		[HarmonyPostfix]
		private static void Update_Postfix(ChatController __instance)
		{
			bool flag = !ChatCommandsPatch._enabled;
			if (flag)
			{
				ChatCommandsPatch.ClearCommandDisplay();
			}
			else
			{
				string text = __instance.freeChatField.textArea.text;
				bool flag2 = ChatCommandsPatch.commandText == null || ChatCommandsPatch.commandInfo == null;
				if (!flag2)
				{
					bool flag3 = text.Length <= 0 || !text.StartsWith(ChatCommandsPatch.CommandPrefix);
					if (flag3)
					{
						ChatCommandsPatch.ClearCommandDisplay();
					}
					else
					{
						bool flag4 = text.Length <= 1;
						string text2;
						if (flag4)
						{
							text2 = string.Empty;
						}
						else
						{
							string text3 = text;
							text2 = text3.Substring(1, text3.Length - 1);
						}
						ChatCommandsPatch.typedCommand = text2;
						string[] array = ChatCommandsPatch.typedCommand.Split(' ', StringSplitOptions.None);
						ChatCommandsPatch.closestCommand = ChatCommandsPatch.GetClosestCommand(array[0]);
						bool flag5 = ChatCommandsPatch.closestCommand != null && (array[0].Equals(ChatCommandsPatch.closestCommand.Name, StringComparison.OrdinalIgnoreCase) || array.Length == 1) && ChatCommandsPatch.closestCommand.ShowSuggestion();
						if (flag5)
						{
							ChatCommandsPatch.HandleValidSuggestion(__instance, array);
						}
						else
						{
							ChatCommandsPatch.ClearCommandDisplay();
						}
					}
				}
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000073E0 File Offset: 0x000055E0
		private static void ClearCommandDisplay()
		{
			ChatCommandsPatch.isTypedOut = false;
			ChatCommandsPatch.commandText.GetComponent<TextMeshPro>().text = string.Empty;
			ChatCommandsPatch.commandInfo.GetComponent<TextMeshPro>().text = string.Empty;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00007414 File Offset: 0x00005614
		private static void HandleValidSuggestion(ChatController __instance, string[] typedParts)
		{
			ChatCommandsPatch.isTypedOut = true;
			string str = ChatCommandsPatch.GenerateSuggestion(typedParts);
			string text = ChatCommandsPatch.CommandPrefix + str;
			bool flag = Input.GetKey(KeyCode.Tab) && typedParts.Length >= 1;
			if (flag)
			{
				__instance.freeChatField.textArea.SetText(text, "");
			}
			ChatCommandsPatch.commandText.text = text;
			ChatCommandsPatch.commandInfo.text = ChatCommandsPatch.closestCommand.Description + ChatCommandsPatch.GenerateArgumentInfo();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00007498 File Offset: 0x00005698
		private static string GenerateSuggestion(string[] typedParts)
		{
			bool flag = typedParts.Length == 1;
			string result;
			if (flag)
			{
				result = ChatCommandsPatch.closestCommand.Name;
			}
			else
			{
				ChatCommandsPatch.UpdateCommandArguments(typedParts);
				int num = typedParts.Length - 2;
				bool flag2 = num >= 0 && num < ChatCommandsPatch.closestCommand.Arguments.Length;
				if (flag2)
				{
					BaseArgument baseArgument = ChatCommandsPatch.closestCommand.Arguments[num];
					string closestSuggestion = baseArgument.GetClosestSuggestion();
					string str = ChatCommandsPatch.typedCommand;
					string text = closestSuggestion;
					int num2 = Math.Min(baseArgument.Arg.Length, closestSuggestion.Length);
					result = str + text.Substring(num2, text.Length - num2);
				}
				else
				{
					result = string.Empty;
				}
			}
			return result;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000754C File Offset: 0x0000574C
		private static void UpdateCommandArguments(string[] typedParts)
		{
			int num = 1;
			while (num < typedParts.Length && num <= ChatCommandsPatch.closestCommand.Arguments.Length)
			{
				bool flag = ChatCommandsPatch.closestCommand.Arguments[num - 1] != null;
				if (flag)
				{
					ChatCommandsPatch.closestCommand.Arguments[num - 1].Arg = typedParts[num];
				}
				num++;
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000075B4 File Offset: 0x000057B4
		private static string GenerateArgumentInfo()
		{
			bool flag = ChatCommandsPatch.closestCommand.Arguments.Length == 0;
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				string str = string.Join(" ", from arg in ChatCommandsPatch.closestCommand.Arguments
				select arg.ArgInfo);
				result = " - <#a6a6a6>" + str + "</color>";
			}
			return result;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000762C File Offset: 0x0000582C
		internal static BaseCommand GetClosestCommand(string typedCommand)
		{
			BaseCommand baseCommand = BaseCommand.allCommands.FirstOrDefault(delegate(BaseCommand c)
			{
				bool flag9 = c.Type == CommandType.Normal;
				if (flag9)
				{
					IEnumerable<string> names = c.Names;
					Func<string, bool> predicate = (string name) => string.Equals(name, typedCommand, StringComparison.OrdinalIgnoreCase);
					bool flag10 = names.Any(predicate);
					if (flag10)
					{
						return c.ShowCommand();
					}
				}
				return false;
			});
			bool flag = baseCommand != null;
			BaseCommand result;
			if (flag)
			{
				result = baseCommand;
			}
			else
			{
				BaseCommand baseCommand2 = (from c in BaseCommand.allCommands
				orderby c.Name
				select c).FirstOrDefault(delegate(BaseCommand c)
				{
					bool flag9 = c.Type == CommandType.Normal;
					if (flag9)
					{
						IEnumerable<string> names = c.Names;
						Func<string, bool> predicate = (string name) => string.Equals(name, typedCommand, StringComparison.OrdinalIgnoreCase);
						bool flag10 = names.Any(predicate);
						if (flag10)
						{
							return c.ShowCommand();
						}
					}
					return false;
				});
				bool flag2 = baseCommand2 != null;
				if (flag2)
				{
					result = baseCommand2;
				}
				else
				{
					bool flag3 = BAUPlugin.MyData.IsSponsor();
					if (flag3)
					{
						BaseCommand baseCommand3 = BaseCommand.allCommands.FirstOrDefault(delegate(BaseCommand c)
						{
							bool flag9 = c.Type == CommandType.Sponsor;
							if (flag9)
							{
								IEnumerable<string> names = c.Names;
								Func<string, bool> predicate = (string name) => string.Equals(name, typedCommand, StringComparison.OrdinalIgnoreCase);
								bool flag10 = names.Any(predicate);
								if (flag10)
								{
									return c.ShowCommand();
								}
							}
							return false;
						});
						bool flag4 = baseCommand3 != null;
						if (flag4)
						{
							return baseCommand3;
						}
						BaseCommand baseCommand4 = (from c in BaseCommand.allCommands
						orderby c.Name
						select c).FirstOrDefault(delegate(BaseCommand c)
						{
							bool flag9 = c.Type == CommandType.Sponsor;
							if (flag9)
							{
								IEnumerable<string> names = c.Names;
								Func<string, bool> predicate = (string name) => string.Equals(name, typedCommand, StringComparison.OrdinalIgnoreCase);
								bool flag10 = names.Any(predicate);
								if (flag10)
								{
									return c.ShowCommand();
								}
							}
							return false;
						});
						bool flag5 = baseCommand4 != null;
						if (flag5)
						{
							return baseCommand4;
						}
					}
					bool flag6 = BAUPlugin.MyData.IsDev();
					if (flag6)
					{
						BaseCommand baseCommand5 = BaseCommand.allCommands.FirstOrDefault(delegate(BaseCommand c)
						{
							bool flag9 = c.Type == CommandType.Debug;
							if (flag9)
							{
								IEnumerable<string> names = c.Names;
								Func<string, bool> predicate = (string name) => string.Equals(name, typedCommand, StringComparison.OrdinalIgnoreCase);
								bool flag10 = names.Any(predicate);
								if (flag10)
								{
									return c.ShowCommand();
								}
							}
							return false;
						});
						bool flag7 = baseCommand5 != null;
						if (flag7)
						{
							return baseCommand5;
						}
						BaseCommand baseCommand6 = (from c in BaseCommand.allCommands
						orderby c.Name
						select c).FirstOrDefault(delegate(BaseCommand c)
						{
							bool flag9 = c.Type == CommandType.Debug;
							if (flag9)
							{
								IEnumerable<string> names = c.Names;
								Func<string, bool> predicate = (string name) => string.Equals(name, typedCommand, StringComparison.OrdinalIgnoreCase);
								bool flag10 = names.Any(predicate);
								if (flag10)
								{
									return c.ShowCommand();
								}
							}
							return false;
						});
						bool flag8 = baseCommand6 != null;
						if (flag8)
						{
							return baseCommand6;
						}
					}
					result = null;
				}
			}
			return result;
		}

		// Token: 0x04000048 RID: 72
		private static bool _enabled = true;

		// Token: 0x04000049 RID: 73
		private static TextMeshPro commandText;

		// Token: 0x0400004A RID: 74
		private static TextMeshPro commandInfo;

		// Token: 0x0400004B RID: 75
		private static bool isTypedOut;

		// Token: 0x0400004C RID: 76
		private static string typedCommand = "";

		// Token: 0x0400004D RID: 77
		private static BaseCommand closestCommand;
	}
}
