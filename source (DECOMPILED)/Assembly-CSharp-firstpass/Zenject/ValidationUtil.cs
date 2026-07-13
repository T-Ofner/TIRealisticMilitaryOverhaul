using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000173 RID: 371
	public static class ValidationUtil
	{
		// Token: 0x06000791 RID: 1937 RVA: 0x0001454C File Offset: 0x0001274C
		public static List<TypeValuePair> CreateDefaultArgs(params Type[] argTypes)
		{
			return argTypes.Select<Type, TypeValuePair>((Type x) => new TypeValuePair(x, x.GetDefaultValue())).ToList<TypeValuePair>();
		}
	}
}
