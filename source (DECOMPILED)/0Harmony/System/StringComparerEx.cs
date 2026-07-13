using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000460 RID: 1120
	internal static class StringComparerEx
	{
		// Token: 0x0600184D RID: 6221 RVA: 0x00050F54 File Offset: 0x0004F154
		[NullableContext(1)]
		public static StringComparer FromComparison(StringComparison comparisonType)
		{
			StringComparer stringComparer;
			switch (comparisonType)
			{
			case StringComparison.CurrentCulture:
				stringComparer = StringComparer.CurrentCulture;
				break;
			case StringComparison.CurrentCultureIgnoreCase:
				stringComparer = StringComparer.CurrentCultureIgnoreCase;
				break;
			case StringComparison.InvariantCulture:
				stringComparer = StringComparer.InvariantCulture;
				break;
			case StringComparison.InvariantCultureIgnoreCase:
				stringComparer = StringComparer.InvariantCultureIgnoreCase;
				break;
			case StringComparison.Ordinal:
				stringComparer = StringComparer.Ordinal;
				break;
			case StringComparison.OrdinalIgnoreCase:
				stringComparer = StringComparer.OrdinalIgnoreCase;
				break;
			default:
				throw new ArgumentException("Invalid StringComparison value", "comparisonType");
			}
			return stringComparer;
		}
	}
}
