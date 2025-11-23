using System;
using System.Linq;
using System.Reflection;

namespace BetterAmongUs.Items.Attributes
{
	// Token: 0x020000BC RID: 188
	internal abstract class InstanceAttribute : Attribute
	{
		// Token: 0x0600041D RID: 1053 RVA: 0x00019854 File Offset: 0x00017A54
		internal static void RegisterAll()
		{
			Type[] array = (from t in Assembly.GetExecutingAssembly().GetTypes()
			where t.IsSubclassOf(typeof(InstanceAttribute)) && !t.IsAbstract && t.IsSealed
			select t).ToArray<Type>();
			for (int i = 0; i < array.Length; i++)
			{
				InstanceAttribute instanceAttribute = System.Activator.CreateInstance(array[i]) as InstanceAttribute;
				bool flag = instanceAttribute != null;
				if (flag)
				{
					instanceAttribute.RegisterInstances();
				}
			}
		}

		// Token: 0x0600041E RID: 1054
		protected abstract void RegisterInstances();
	}
}
