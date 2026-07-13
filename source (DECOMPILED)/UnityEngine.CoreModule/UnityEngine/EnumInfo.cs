using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001E4 RID: 484
	internal class EnumInfo
	{
		// Token: 0x0600151E RID: 5406 RVA: 0x000221E8 File Offset: 0x000203E8
		[UsedByNativeCode]
		internal static EnumInfo CreateEnumInfoFromNativeEnum(string[] names, int[] values, string[] annotations, bool isFlags)
		{
			return new EnumInfo
			{
				names = names,
				values = values,
				annotations = annotations,
				isFlags = isFlags
			};
		}

		// Token: 0x04000754 RID: 1876
		public string[] names;

		// Token: 0x04000755 RID: 1877
		public int[] values;

		// Token: 0x04000756 RID: 1878
		public string[] annotations;

		// Token: 0x04000757 RID: 1879
		public bool isFlags;
	}
}
