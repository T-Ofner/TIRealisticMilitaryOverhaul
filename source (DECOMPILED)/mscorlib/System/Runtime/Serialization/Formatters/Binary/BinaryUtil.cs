using System;
using System.Diagnostics;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000706 RID: 1798
	internal static class BinaryUtil
	{
		// Token: 0x06004B65 RID: 19301 RVA: 0x0010D23D File Offset: 0x0010B43D
		[Conditional("_LOGGING")]
		public static void NVTraceI(string name, string value)
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x06004B66 RID: 19302 RVA: 0x0010D23D File Offset: 0x0010B43D
		[Conditional("_LOGGING")]
		public static void NVTraceI(string name, object value)
		{
			BCLDebug.CheckEnabled("BINARY");
		}
	}
}
