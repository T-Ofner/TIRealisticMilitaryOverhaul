using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000E6 RID: 230
	public static class IProviderExtensions
	{
		// Token: 0x060005A6 RID: 1446 RVA: 0x0000F070 File Offset: 0x0000D270
		public static IEnumerator<List<object>> GetAllInstancesWithInjectSplit(this IProvider creator, InjectContext context)
		{
			return creator.GetAllInstancesWithInjectSplit(context, new List<TypeValuePair>());
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0000F07E File Offset: 0x0000D27E
		public static List<object> GetAllInstances(this IProvider creator, InjectContext context)
		{
			return creator.GetAllInstances(context, new List<TypeValuePair>());
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0000F08C File Offset: 0x0000D28C
		public static List<object> GetAllInstances(this IProvider creator, InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsNotNull(context);
			IEnumerator<List<object>> allInstancesWithInjectSplit = creator.GetAllInstancesWithInjectSplit(context, args);
			bool flag = allInstancesWithInjectSplit.MoveNext();
			List<object> list = allInstancesWithInjectSplit.Current;
			Assert.IsNotNull(list, "Null value returned from creator '{0}'", creator.GetType());
			while (flag)
			{
				flag = allInstancesWithInjectSplit.MoveNext();
			}
			return list;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0000F0D4 File Offset: 0x0000D2D4
		public static object TryGetInstance(this IProvider creator, InjectContext context)
		{
			return creator.TryGetInstance(context, new List<TypeValuePair>());
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0000F0E4 File Offset: 0x0000D2E4
		public static object TryGetInstance(this IProvider creator, InjectContext context, List<TypeValuePair> args)
		{
			List<object> allInstances = creator.GetAllInstances(context, args);
			if (allInstances.IsEmpty<object>())
			{
				return null;
			}
			Assert.That(allInstances.Count == 1, "Provider returned multiple instances when one or zero was expected");
			return allInstances[0];
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0000F11E File Offset: 0x0000D31E
		public static object GetInstance(this IProvider creator, InjectContext context)
		{
			return creator.GetInstance(context, new List<TypeValuePair>());
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0000F12C File Offset: 0x0000D32C
		public static object GetInstance(this IProvider creator, InjectContext context, List<TypeValuePair> args)
		{
			List<object> allInstances = creator.GetAllInstances(context, args);
			Assert.That(!allInstances.IsEmpty<object>(), "Provider returned zero instances when one was expected when looking up type '{0}'", context.MemberType);
			Assert.That(allInstances.Count == 1, "Provider returned multiple instances when only one was expected when looking up type '{0}'", context.MemberType);
			return allInstances[0];
		}
	}
}
