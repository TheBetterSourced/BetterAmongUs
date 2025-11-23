using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using BetterAmongUs.Helpers;
using BetterAmongUs.Modules;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BetterAmongUs.Items.OptionItems
{
	// Token: 0x020000B2 RID: 178
	
	
	internal abstract class OptionItem
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00017130 File Offset: 0x00015330
		internal static int MaskLayer
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00017144 File Offset: 0x00015344
		internal virtual bool CanLoad
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00017158 File Offset: 0x00015358
		internal virtual bool IsOption
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0001716C File Offset: 0x0001536C
		internal string Name
		{
			get
			{
				bool flag = this.Translation == null;
				string result;
				if (flag)
				{
					result = "None";
				}
				else
				{
					result = Translator.GetString(this.Translation, null, false, false, false);
				}
				return result;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600038D RID: 909 RVA: 0x000171A4 File Offset: 0x000153A4
		internal int Id
		{
			get
			{
				return this._id.GetValueOrDefault(-1);
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600038E RID: 910 RVA: 0x000171C5 File Offset: 0x000153C5
		// (set) Token: 0x0600038F RID: 911 RVA: 0x000171CD File Offset: 0x000153CD
		protected int? _id { get; set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000390 RID: 912 RVA: 0x000171D6 File Offset: 0x000153D6
		// (set) Token: 0x06000391 RID: 913 RVA: 0x000171DE File Offset: 0x000153DE
		protected string Translation { get; set; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000392 RID: 914 RVA: 0x000171E7 File Offset: 0x000153E7
		// (set) Token: 0x06000393 RID: 915 RVA: 0x000171EF File Offset: 0x000153EF
		internal OptionTab Tab { get; set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000394 RID: 916 RVA: 0x000171F8 File Offset: 0x000153F8
		// (set) Token: 0x06000395 RID: 917 RVA: 0x00017200 File Offset: 0x00015400
		internal OptionBehaviour Option { get; set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00017209 File Offset: 0x00015409
		// (set) Token: 0x06000397 RID: 919 RVA: 0x00017211 File Offset: 0x00015411
		internal GameObject Obj { get; set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000398 RID: 920 RVA: 0x0001721A File Offset: 0x0001541A
		// (set) Token: 0x06000399 RID: 921 RVA: 0x00017222 File Offset: 0x00015422
		internal OptionItem Parent { get; set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0001722C File Offset: 0x0001542C
		internal bool IsParent
		{
			get
			{
				return this.Children.Count > 0;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0001724C File Offset: 0x0001544C
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00017254 File Offset: 0x00015454
		internal List<OptionItem> Children { get; set; } = new List<OptionItem>();

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00017260 File Offset: 0x00015460
		internal virtual bool Show
		{
			get
			{
				return this.ShowCondition();
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00017280 File Offset: 0x00015480
		internal virtual bool ShowChildren
		{
			get
			{
				return this.Show;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00017298 File Offset: 0x00015498
		internal bool Hide
		{
			get
			{
				bool show = this.Show;
				bool result;
				if (show)
				{
					result = this.GetParents().Any((OptionItem opt) => !opt.ShowChildren);
				}
				else
				{
					result = true;
				}
				return result;
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x000172E4 File Offset: 0x000154E4
		internal static OptionItem GetOptionById(int id)
		{
			return OptionItem.AllTBROptions.FirstOrDefault(delegate(OptionItem opt)
			{
				int? id2 = opt._id;
				int id3 = id;
				return id2.GetValueOrDefault() == id3 & id2 != null;
			});
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00017319 File Offset: 0x00015519
		internal virtual void UpdateVisuals(bool updateTabVisuals = true)
		{
		}

		// Token: 0x060003A2 RID: 930
		internal abstract string ValueAsString();

		// Token: 0x060003A3 RID: 931 RVA: 0x0001731C File Offset: 0x0001551C
		internal virtual void TryLoad(bool forceLoad = false)
		{
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0001731F File Offset: 0x0001551F
		internal virtual void SetToDefault()
		{
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00017324 File Offset: 0x00015524
		protected void SetupAUOption(OptionBehaviour optionBehaviour)
		{
			OptionBehaviour option = this.Option;
			bool flag = option != null;
			if (flag)
			{
				option.SetClickMask(this.Tab.AUTab.ButtonClickMask);
			}
			SpriteRenderer[] array = optionBehaviour.GetComponentsInChildren<SpriteRenderer>(true);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].material.SetInt(PlayerMaterial.MaskLayer, OptionItem.MaskLayer);
			}
			foreach (TextMeshPro textMeshPro in optionBehaviour.GetComponentsInChildren<TextMeshPro>(true))
			{
				textMeshPro.fontMaterial.SetFloat("_StencilComp", 3f);
				textMeshPro.fontMaterial.SetFloat("_Stencil", (float)OptionItem.MaskLayer);
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0001740C File Offset: 0x0001560C
		internal void PopNotification(string custom = "")
		{
			bool flag = this._id == null;
			if (!flag)
			{
				string value = (custom == string.Empty) ? this.ValueAsString() : custom;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(99, 3);
				defaultInterpolatedStringHandler.AppendLiteral("<font=\"Barlow-Black SDF\" material=\"Barlow-Black Outline\">");
				defaultInterpolatedStringHandler.AppendFormatted(this.GetParentPath());
				defaultInterpolatedStringHandler.AppendLiteral(" ");
				defaultInterpolatedStringHandler.AppendLiteral("<color=#868686><size=85%>");
				defaultInterpolatedStringHandler.AppendFormatted(Translator.GetString("BetterSetting.SetTo", null, false, true, false));
				defaultInterpolatedStringHandler.AppendLiteral("</size></color> ");
				defaultInterpolatedStringHandler.AppendFormatted(value);
				string text = defaultInterpolatedStringHandler.ToStringAndClear();
				Utils.SettingsChangeNotifier(this.Id, text, false);
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x000174D0 File Offset: 0x000156D0
		internal string GetParentPath()
		{
			List<string> list = new List<string>(1)
			{
				this.Name ?? "???"
			};
			OptionItem optionItem = this;
			while (optionItem.Parent != null)
			{
				list.Add(optionItem.Parent.Name);
				optionItem = optionItem.Parent;
			}
			return Utils.RemoveSizeHtmlText(string.Join("<b><color=#868686>/</color></b>", list.AsEnumerable<string>().Reverse<string>()));
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00017548 File Offset: 0x00015748
		internal OptionItem GetLastParent()
		{
			return this.GetParents().LastOrDefault<OptionItem>();
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00017565 File Offset: 0x00015765
		internal IEnumerable<OptionItem> GetParents()
		{
			yield break;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00017578 File Offset: 0x00015778
		internal int GetChildIndex()
		{
			int num = 0;
			OptionItem optionItem = this;
			while (optionItem.Parent != null)
			{
				num++;
				optionItem = optionItem.Parent;
			}
			return num;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x000175AC File Offset: 0x000157AC
		internal string FormatOptionsToTextTree(float size = 50f, bool showForPercentOption = true)
		{
			OptionItem.Closure1 closure = default(OptionItem.Closure1);
			closure.showForPercentOption = showForPercentOption;
			closure.treeNodes = new List<OptionItem.TreeNode>();
			OptionItem.Closure1 closure2 = closure;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			appendInterpolatedStringHandler.AppendLiteral("<size=");
			appendInterpolatedStringHandler.AppendFormatted<float>(size);
			appendInterpolatedStringHandler.AppendLiteral("%>");
			stringBuilder3.Append(ref appendInterpolatedStringHandler);
			string value = "▶";
			string text = "━";
			string text2 = "┣";
			string text3 = "┗";
			string str = "┃";
			OptionItem._CollectTreeData(this, 0, true, null, ref closure2);
			bool flag = closure2.treeNodes.Count == 1;
			for (int i = 0; i < closure2.treeNodes.Count; i++)
			{
				OptionItem.TreeNode treeNode = closure2.treeNodes[i];
				StringBuilder stringBuilder4 = new StringBuilder();
				bool flag2 = treeNode.Depth > 0;
				if (flag2)
				{
					OptionItem.TreeNode parentNode = treeNode.ParentNode;
					bool flag3 = parentNode != null && !parentNode.IsLastChild;
					stringBuilder4.Append(flag3 ? (str + " ") : "     ");
				}
				bool flag4 = flag;
				string value2;
				if (flag4)
				{
					value2 = text;
				}
				else
				{
					value2 = ((i == 0) ? "┏" : (treeNode.IsLastChild ? text3 : text2));
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(1, 5, stringBuilder2);
				appendInterpolatedStringHandler.AppendFormatted<StringBuilder>(stringBuilder4);
				appendInterpolatedStringHandler.AppendFormatted(value2);
				appendInterpolatedStringHandler.AppendFormatted(text);
				appendInterpolatedStringHandler.AppendFormatted(value);
				appendInterpolatedStringHandler.AppendLiteral(" ");
				appendInterpolatedStringHandler.AppendFormatted(treeNode.Text);
				stringBuilder5.AppendLine(ref appendInterpolatedStringHandler);
			}
			stringBuilder.Append("</size>");
			return stringBuilder.ToString();
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00017788 File Offset: 0x00015988
		internal static string FormatOptionsToTextTrees(OptionItem[] optionItems, float size = 50f, bool showForPercentOption = true)
		{
			OptionItem.Closure2 closure = new OptionItem.Closure2
			{
				showForPercentOption = showForPercentOption,
				treeNodes = new List<OptionItem.TreeNode>()
			};
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			appendInterpolatedStringHandler.AppendLiteral("<size=");
			appendInterpolatedStringHandler.AppendFormatted<float>(size);
			appendInterpolatedStringHandler.AppendLiteral("%>");
			stringBuilder3.Append(ref appendInterpolatedStringHandler);
			string value = "▶";
			string text = "━";
			string text2 = "┣";
			string text3 = "┗";
			string str = "┃";
			string text4 = "┏";
			for (int i = 0; i < optionItems.Length; i++)
			{
				bool flag = optionItems[i] != null;
				if (flag)
				{
					OptionItem._CollectTreeData2(optionItems[i], 0, i == optionItems.Length - 1, null, ref closure);
				}
			}
			bool flag2 = optionItems.Length == 1 && closure.treeNodes.Count == 1;
			for (int j = 0; j < closure.treeNodes.Count; j++)
			{
				OptionItem.TreeNode treeNode = closure.treeNodes[j];
				StringBuilder stringBuilder4 = new StringBuilder();
				bool flag3 = treeNode.Depth > 0;
				if (flag3)
				{
					OptionItem.TreeNode parentNode = treeNode.ParentNode;
					bool flag4 = parentNode != null && !parentNode.IsLastChild;
					stringBuilder4.Append(flag4 ? (str + " ") : "  ");
				}
				bool flag5 = flag2;
				string value2;
				if (flag5)
				{
					value2 = text;
				}
				else
				{
					bool flag6 = treeNode.Depth == 0;
					if (flag6)
					{
						value2 = ((j == 0) ? text4 : (treeNode.IsLastChild ? text3 : text2));
					}
					else
					{
						value2 = (treeNode.IsLastChild ? text3 : text2);
					}
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(1, 5, stringBuilder2);
				appendInterpolatedStringHandler.AppendFormatted<StringBuilder>(stringBuilder4);
				appendInterpolatedStringHandler.AppendFormatted(value2);
				appendInterpolatedStringHandler.AppendFormatted(text);
				appendInterpolatedStringHandler.AppendFormatted(value);
				appendInterpolatedStringHandler.AppendLiteral(" ");
				appendInterpolatedStringHandler.AppendFormatted(treeNode.Text);
				stringBuilder5.AppendLine(ref appendInterpolatedStringHandler);
			}
			stringBuilder.Append("</size>");
			return stringBuilder.ToString();
		}

		// Token: 0x060003AD RID: 941 RVA: 0x000179C8 File Offset: 0x00015BC8
		internal void CreateDescriptionButton(string text)
		{
			bool flag = this.Option == null;
			if (!flag)
			{
				NumberOption numberOption = UnityEngine.Object.Instantiate<NumberOption>(this.Tab.AUTab.numberOptionOrigin, Vector3.zero, Quaternion.identity, this.Tab.AUTab.settingsContainer);
				this.SetupAUOption(numberOption);
				GameOptionButton gameOptionButton = UnityEngine.Object.Instantiate<GameOptionButton>(numberOption.PlusBtn, this.Option.transform);
				numberOption.DestroyObj();
				gameOptionButton.transform.position = gameOptionButton.transform.position - new Vector3(4.75f, 0f, 0f);
				gameOptionButton.transform.GetComponentInChildren<TextMeshPro>(true).gameObject.DestroyObj();
				gameOptionButton.ReceiveMouseOut();
				gameOptionButton.interactableHoveredColor = Color.gray;
				gameOptionButton.interactableClickColor = Color.white;
				gameOptionButton.buttonSprite.sprite = Utils.LoadSprite("BetterAmongUs.Resources.Images.QuestionMark.png", 50f);
				gameOptionButton.OnClick = new Button.ButtonClickedEvent();
				gameOptionButton.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
				{
					GameSettingMenu instance = GameSettingMenu.Instance;
					bool flag2 = instance != null;
					if (flag2)
					{
						instance.MenuDescriptionText.text = text;
					}
				});
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00017AF9 File Offset: 0x00015CF9
		internal virtual bool GetBool()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00017B01 File Offset: 0x00015D01
		internal virtual float GetFloat()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00017B09 File Offset: 0x00015D09
		internal virtual int GetInt()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00017B11 File Offset: 0x00015D11
		internal virtual int GetStringValue()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00017B19 File Offset: 0x00015D19
		internal virtual bool Is(bool @bool)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00017B21 File Offset: 0x00015D21
		internal virtual bool Is(float @float)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00017B29 File Offset: 0x00015D29
		internal virtual bool Is(int @int)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00017B31 File Offset: 0x00015D31
		internal virtual bool Is(string @string)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00017B3C File Offset: 0x00015D3C
		internal static void _CollectTreeData(OptionItem option, int depth, bool isLastChild, OptionItem.TreeNode parent, ref OptionItem.Closure1 A_4)
		{
			OptionItem.TreeNode treeNode = new OptionItem.TreeNode
			{
				ParentNode = parent,
				Text = Utils.RemoveSizeHtmlText(option.Name) + ": " + option.ValueAsString(),
				Depth = depth,
				IsLastChild = isLastChild
			};
			A_4.treeNodes.Add(treeNode);
			bool flag = (option.IsParent && option.ShowChildren) || (option.TryCast<OptionPercentItem>() & A_4.showForPercentOption);
			if (flag)
			{
				for (int i = 0; i < option.Children.Count; i++)
				{
					OptionItem._CollectTreeData(option.Children[i], depth + option.GetChildIndex(), i == option.Children.Count - 1, treeNode, ref A_4);
				}
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00017C08 File Offset: 0x00015E08
		[CompilerGenerated]
		internal static void _CollectTreeData2(OptionItem option, int depth, bool isLastChild, OptionItem.TreeNode parent, ref OptionItem.Closure2 A_4)
		{
			OptionItem.TreeNode treeNode = new OptionItem.TreeNode
			{
				ParentNode = parent,
				Text = Utils.RemoveSizeHtmlText(option.Name) + ": " + option.ValueAsString(),
				Depth = depth,
				IsLastChild = isLastChild
			};
			A_4.treeNodes.Add(treeNode);
			bool flag = (option.IsParent && option.ShowChildren) || (option.TryCast<OptionPercentItem>() & A_4.showForPercentOption);
			if (flag)
			{
				for (int i = 0; i < option.Children.Count; i++)
				{
					OptionItem._CollectTreeData2(option.Children[i], depth + option.GetChildIndex(), i == option.Children.Count - 1, treeNode, ref A_4);
				}
			}
		}

		// Token: 0x0400013B RID: 315
		internal static List<OptionItem> AllTBROptions = new List<OptionItem>();

		// Token: 0x0400013C RID: 316
		internal static List<OptionItem> AllTBROptionsTemp = new List<OptionItem>();

		// Token: 0x0400013D RID: 317
		internal const string InfiniteIcon = "<b>∞</b>";

		// Token: 0x0400013E RID: 318
		internal Func<bool> ShowCondition = () => true;

		// Token: 0x0200015E RID: 350
		
		[CompilerGenerated]
		internal struct Closure1
		{
			// Token: 0x04000297 RID: 663
			public bool showForPercentOption;

			// Token: 0x04000298 RID: 664
			
			public List<OptionItem.TreeNode> treeNodes;
		}

		// Token: 0x0200015F RID: 351
		
		internal struct Closure2
		{
			// Token: 0x04000299 RID: 665
			public bool showForPercentOption;

			// Token: 0x0400029A RID: 666
			
			public List<OptionItem.TreeNode> treeNodes;
		}

		// Token: 0x02000160 RID: 352
		
		internal class TreeNode
		{
			// Token: 0x17000188 RID: 392
			// (get) Token: 0x06000717 RID: 1815 RVA: 0x00025245 File Offset: 0x00023445
			// (set) Token: 0x06000718 RID: 1816 RVA: 0x0002524D File Offset: 0x0002344D
			internal OptionItem.TreeNode ParentNode { get; set; }

			// Token: 0x17000189 RID: 393
			// (get) Token: 0x06000719 RID: 1817 RVA: 0x00025256 File Offset: 0x00023456
			// (set) Token: 0x0600071A RID: 1818 RVA: 0x0002525E File Offset: 0x0002345E
			internal string Text { get; set; }

			// Token: 0x1700018A RID: 394
			// (get) Token: 0x0600071B RID: 1819 RVA: 0x00025267 File Offset: 0x00023467
			// (set) Token: 0x0600071C RID: 1820 RVA: 0x0002526F File Offset: 0x0002346F
			internal int Depth { get; set; }

			// Token: 0x1700018B RID: 395
			// (get) Token: 0x0600071D RID: 1821 RVA: 0x00025278 File Offset: 0x00023478
			// (set) Token: 0x0600071E RID: 1822 RVA: 0x00025280 File Offset: 0x00023480
			internal bool IsLastChild { get; set; }
		}
	}
}
