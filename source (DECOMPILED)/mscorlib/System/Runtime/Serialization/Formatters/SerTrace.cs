using System;
using System.Diagnostics;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x02000700 RID: 1792
	internal static class SerTrace
	{
		// Token: 0x06004B37 RID: 19255 RVA: 0x00002194 File Offset: 0x00000394
		[Conditional("_LOGGING")]
		internal static void InfoLog(params object[] messages)
		{
		}

		// Token: 0x06004B38 RID: 19256 RVA: 0x0010CAED File Offset: 0x0010ACED
		[Conditional("SER_LOGGING")]
		internal static void Log(params object[] messages)
		{
			if (!(messages[0] is string))
			{
				messages[0] = messages[0].GetType().Name + " ";
				return;
			}
			messages[0] = messages[0] + " ";
		}
	}
}
