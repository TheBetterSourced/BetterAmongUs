using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace BetterAmongUs.Modules
{
	// Token: 0x0200005B RID: 91
	
	
	internal static class TextFileHandler
	{
		// Token: 0x060001F7 RID: 503 RVA: 0x0000FA10 File Offset: 0x0000DC10
		internal static bool CompareStringFilters(string filePath, string[] strings)
		{
			foreach (string filter in TextFileHandler.ReadContents(filePath))
			{
				foreach (string text in strings)
				{
					bool flag = TextFileHandler.CheckFilterString(filter, text);
					if (flag)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000FA90 File Offset: 0x0000DC90
		internal static bool CompareStringMatch(string filePath, string[] strings)
		{
			HashSet<string> hashSet = new HashSet<string>(from s in strings
			select s.ToLower().Trim(), StringComparer.OrdinalIgnoreCase);
			foreach (string text in TextFileHandler.ReadContents(filePath))
			{
				string item = text.ToLower().Trim();
				bool flag = hashSet.Contains(item);
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000FB34 File Offset: 0x0000DD34
		private static IEnumerable<string> ReadContents(string filePath)
		{
			bool flag = File.Exists(filePath);
			IEnumerable<string> result;
			if (flag)
			{
				result = (from line in File.ReadLines(filePath)
				where !string.IsNullOrWhiteSpace(line) && !line.StartsWith("//")
				select line).SelectMany((string line) => from s in line.Split(',', StringSplitOptions.RemoveEmptyEntries)
				select s.Trim());
			}
			else
			{
				result = Array.Empty<string>();
			}
			return result;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000FBA8 File Offset: 0x0000DDA8
		private static bool CheckFilterString(string filter, string text)
		{
			bool flag = filter.StartsWith("**") && filter.EndsWith("**");
			string text2;
			if (flag)
			{
				text2 = Regex.Escape(filter.Trim('*'));
			}
			else
			{
				bool flag2 = filter.StartsWith("**");
				if (flag2)
				{
					text2 = Regex.Escape(filter.TrimStart('*')) + "$";
				}
				else
				{
					bool flag3 = filter.EndsWith("**");
					if (flag3)
					{
						text2 = "^" + Regex.Escape(filter.TrimEnd('*'));
					}
					else
					{
						text2 = "^" + Regex.Escape(filter) + "$";
					}
				}
			}
			string pattern = text2;
			return Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000FC68 File Offset: 0x0000DE68
		internal static Dictionary<string, string> ParseYaml(string input)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string[] array = input.Split(new char[]
			{
				'\n',
				'\r'
			}, StringSplitOptions.RemoveEmptyEntries);
			string text = null;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text2 in array)
			{
				bool flag = !string.IsNullOrEmpty(text2.Trim());
				if (flag)
				{
					int num = text2.IndexOf(':');
					bool flag2 = num > -1 && TextFileHandler.IsKeyValueLine(text2, num);
					if (flag2)
					{
						bool flag3 = text != null && stringBuilder.Length > 0;
						if (flag3)
						{
							dictionary[text] = stringBuilder.ToString().Trim();
							stringBuilder.Clear();
						}
						string text3 = text2.Substring(0, num).Trim();
						bool flag4 = text3.StartsWith('^');
						string text4;
						if (flag4)
						{
							text4 = text3;
							text3 = text4.Substring(1, text4.Length - 1).Trim();
						}
						text4 = text2;
						int num2 = num + 1;
						string value = text4.Substring(num2, text4.Length - num2).Trim();
						text = text3;
						bool flag5 = !string.IsNullOrEmpty(value);
						if (flag5)
						{
							stringBuilder.Append(value);
						}
					}
					else
					{
						bool flag6 = text != null;
						if (flag6)
						{
							bool flag7 = stringBuilder.Length > 0;
							if (flag7)
							{
								stringBuilder.Append('\n');
							}
							stringBuilder.Append(text2.Trim());
						}
					}
				}
			}
			bool flag8 = text != null && stringBuilder.Length > 0;
			if (flag8)
			{
				dictionary[text] = stringBuilder.ToString().Trim();
			}
			return dictionary;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000FE1C File Offset: 0x0000E01C
		private static bool IsKeyValueLine(string line, int separatorIndex)
		{
			string text = line.Substring(0, separatorIndex).Trim();
			return text.StartsWith('^') && !text.Contains(' ') && !text.Contains('#') && !text.Contains('*') && !text.Contains('[') && !text.Contains('`');
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000FE7C File Offset: 0x0000E07C
		internal static string FormatToRichText(string text)
		{
			bool flag = string.IsNullOrEmpty(text);
			string result;
			if (flag)
			{
				result = text;
			}
			else
			{
				text = TextFileHandler.ProcessHeaders(text);
				text = TextFileHandler.ProcessBlockQuotes(text);
				text = TextFileHandler.ProcessHorizontalRules(text);
				text = TextFileHandler.ProcessBoldAndItalic(text);
				text = TextFileHandler.ProcessStrikethrough(text);
				text = TextFileHandler.ProcessLinks(text);
				text = TextFileHandler.ProcessInlineCode(text);
				text = TextFileHandler.ProcessLineBreaks(text);
				result = text;
			}
			return result;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000FEE0 File Offset: 0x0000E0E0
		private static string ProcessHeaders(string text)
		{
			foreach (KeyValuePair<int, int> keyValuePair in new Dictionary<int, int>
			{
				{
					1,
					200
				},
				{
					2,
					180
				},
				{
					3,
					160
				},
				{
					4,
					140
				},
				{
					5,
					120
				},
				{
					6,
					110
				}
			})
			{
				string pattern = "^(#{1," + keyValuePair.Key.ToString() + "})\\s+(.+?)(?=\\n|$)";
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 1);
				defaultInterpolatedStringHandler.AppendLiteral("<size=");
				defaultInterpolatedStringHandler.AppendFormatted<int>(keyValuePair.Value);
				defaultInterpolatedStringHandler.AppendLiteral("%><b>$2</b></size>\n");
				string replacement = defaultInterpolatedStringHandler.ToStringAndClear();
				text = Regex.Replace(text, pattern, replacement, RegexOptions.Multiline);
			}
			return text;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000FFE8 File Offset: 0x0000E1E8
		private static string ProcessBlockQuotes(string text)
		{
			return Regex.Replace(text, "^>\\s+(.+?)(?=\\n|$)", "<color=#888888><i>│ $1</i></color>", RegexOptions.Multiline);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0001000C File Offset: 0x0000E20C
		private static string ProcessHorizontalRules(string text)
		{
			return Regex.Replace(text, "^\\s*([-*_]){3,}\\s*$", "───────────────────────────", RegexOptions.Multiline);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00010030 File Offset: 0x0000E230
		private static string ProcessBoldAndItalic(string text)
		{
			text = Regex.Replace(text, "(\\*\\*|__)(?![*\\s])(.*?)(?<![*\\s])\\1", "<b>$2</b>");
			text = Regex.Replace(text, "(\\*|_)(?![*\\s])(.*?)(?<![*\\s])\\1", "<i>$2</i>");
			text = Regex.Replace(text, "(\\*\\*\\*|___)(?![*\\s])(.*?)(?<![*\\s])\\1", "<b><i>$2</i></b>");
			return text;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0001007C File Offset: 0x0000E27C
		private static string ProcessStrikethrough(string text)
		{
			return Regex.Replace(text, "~~(.+?)~~", "<s>$1</s>");
		}

		// Token: 0x06000203 RID: 515 RVA: 0x000100A0 File Offset: 0x0000E2A0
		private static string ProcessLinks(string text)
		{
			return Regex.Replace(text, "\\[([^\\]]+)\\]\\(([^)]+)\\)", "<link=\"$2\"> <b>$1</b></link> ");
		}

		// Token: 0x06000204 RID: 516 RVA: 0x000100C4 File Offset: 0x0000E2C4
		private static string ProcessInlineCode(string text)
		{
			return Regex.Replace(text, "`([^`]+)`", "<color=#FF8C00><size=85%>$1</size></color>");
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000100E8 File Offset: 0x0000E2E8
		private static string ProcessLineBreaks(string text)
		{
			return Regex.Replace(text, "\\n\\s*\\n", "\n\n");
		}
	}
}
