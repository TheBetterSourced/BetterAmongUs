using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Items.Attributes
{
	// Token: 0x020000BF RID: 191
	
	
	[AttributeUsage(AttributeTargets.Class)]
	internal abstract class StaticInstanceAttribute<T> : InstanceAttribute where T : class
	{
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x000198E8 File Offset: 0x00017AE8
		internal static IReadOnlyList<T> Instances
		{
			get
			{
				return StaticInstanceAttribute<T>._instances.AsReadOnly();
			}
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00019904 File Offset: 0x00017B04
		internal static J GetClassInstance<J>() where J : class
		{
			return StaticInstanceAttribute<T>._instances.FirstOrDefault((T instance) => instance.GetType() == typeof(J)) as J;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00019950 File Offset: 0x00017B50
		protected override void RegisterInstances()
		{
			foreach (Type type in from t in Assembly.GetExecutingAssembly().GetTypes()
			where t.GetCustomAttributes(base.GetType(), false).Any<object>()
			select t)
			{
				bool flag = typeof(T).IsAssignableFrom(type);
				if (flag)
				{
					ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
					bool flag2 = constructor != null;
					if (flag2)
					{
						T t2 = constructor.Invoke(null) as T;
						bool flag3 = t2 != null;
						if (flag3)
						{
							StaticInstanceAttribute<T>._instances.Add(t2);
						}
					}
				}
			}
		}

		// Token: 0x04000158 RID: 344
		private static readonly List<T> _instances = new List<T>();
	}
}
