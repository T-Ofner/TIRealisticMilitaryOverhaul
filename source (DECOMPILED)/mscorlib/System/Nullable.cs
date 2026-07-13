using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000223 RID: 547
	[ComVisible(true)]
	public static class Nullable
	{
		// Token: 0x060019E2 RID: 6626 RVA: 0x00060748 File Offset: 0x0005E948
		public static int Compare<T>(T? n1, T? n2) where T : struct
		{
			if (n1.has_value)
			{
				if (!n2.has_value)
				{
					return 1;
				}
				return Comparer<T>.Default.Compare(n1.value, n2.value);
			}
			else
			{
				if (!n2.has_value)
				{
					return 0;
				}
				return -1;
			}
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x0006077E File Offset: 0x0005E97E
		public static bool Equals<T>(T? n1, T? n2) where T : struct
		{
			return n1.has_value == n2.has_value && (!n1.has_value || EqualityComparer<T>.Default.Equals(n1.value, n2.value));
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x000607B0 File Offset: 0x0005E9B0
		public static Type GetUnderlyingType(Type nullableType)
		{
			if (nullableType == null)
			{
				throw new ArgumentNullException("nullableType");
			}
			if (!nullableType.IsGenericType || nullableType.IsGenericTypeDefinition || !(nullableType.GetGenericTypeDefinition() == typeof(Nullable<>)))
			{
				return null;
			}
			return nullableType.GetGenericArguments()[0];
		}
	}
}
