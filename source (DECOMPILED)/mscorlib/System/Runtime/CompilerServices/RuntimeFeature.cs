using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000839 RID: 2105
	public static class RuntimeFeature
	{
		// Token: 0x060053AB RID: 21419 RVA: 0x00125F96 File Offset: 0x00124196
		public static bool IsSupported(string feature)
		{
			return feature == "PortablePdb";
		}

		// Token: 0x04002B82 RID: 11138
		public const string PortablePdb = "PortablePdb";
	}
}
