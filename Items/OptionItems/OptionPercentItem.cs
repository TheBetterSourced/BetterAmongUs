using System;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Items.OptionItems
{
	// Token: 0x020000B3 RID: 179
	
	
	internal class OptionPercentItem : OptionFloatItem
	{
		// Token: 0x060003BA RID: 954 RVA: 0x00017D24 File Offset: 0x00015F24
		internal static OptionPercentItem Create(int id, OptionTab tab, string tranStr, float defaultValue, OptionItem parent = null)
		{
			OptionPercentItem optionPercentItem = OptionItem.GetOptionById(id) as OptionPercentItem;
			bool flag = optionPercentItem != null;
			OptionPercentItem result;
			if (flag)
			{
				optionPercentItem.CreateBehavior();
				result = optionPercentItem;
			}
			else
			{
				OptionPercentItem optionPercentItem2 = new OptionPercentItem();
				OptionItem.AllTBROptions.Add(optionPercentItem2);
				optionPercentItem2._id = new int?(id);
				optionPercentItem2.Tab = tab;
				optionPercentItem2.Translation = tranStr;
				optionPercentItem2.Increment = 5f;
				optionPercentItem2.Range = new FloatRange(0f, 100f);
				optionPercentItem2.DefaultValue = defaultValue;
				optionPercentItem2.Fixs = new ValueTuple<string, string>("", "");
				bool flag2 = parent != null;
				if (flag2)
				{
					optionPercentItem2.Parent = parent;
					parent.Children.Add(optionPercentItem2);
				}
				optionPercentItem2.CreateBehavior();
				result = optionPercentItem2;
			}
			return result;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00017DF4 File Offset: 0x00015FF4
		internal override string ValueAsString()
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
			defaultInterpolatedStringHandler.AppendLiteral("<color=");
			defaultInterpolatedStringHandler.AppendFormatted(this.GetColor(base.Value));
			defaultInterpolatedStringHandler.AppendLiteral(">");
			defaultInterpolatedStringHandler.AppendFormatted<float>(base.Value);
			defaultInterpolatedStringHandler.AppendLiteral("%</color>");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00017E60 File Offset: 0x00016060
		internal string GetColor(float num)
		{
			bool flag = num <= 0f;
			string result;
			if (flag)
			{
				result = "#ff0600";
			}
			else
			{
				bool flag2 = num <= 25f;
				if (flag2)
				{
					result = "#ff9d00";
				}
				else
				{
					bool flag3 = num <= 50f;
					if (flag3)
					{
						result = "#fff900";
					}
					else
					{
						result = "#80ff00";
					}
				}
			}
			return result;
		}
	}
}
