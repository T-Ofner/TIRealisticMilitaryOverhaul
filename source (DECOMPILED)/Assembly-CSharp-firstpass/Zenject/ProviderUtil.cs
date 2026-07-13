using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000F8 RID: 248
	public static class ProviderUtil
	{
		// Token: 0x060005E4 RID: 1508 RVA: 0x0000F512 File Offset: 0x0000D712
		public static Type GetTypeToInstantiate(Type contractType, Type concreteType)
		{
			if (concreteType.IsOpenGenericType())
			{
				return concreteType.MakeGenericType(contractType.GetGenericArguments());
			}
			Assert.DerivesFromOrEqual(concreteType, contractType);
			return concreteType;
		}
	}
}
