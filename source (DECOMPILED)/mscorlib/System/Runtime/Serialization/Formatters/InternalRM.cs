using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x020006FE RID: 1790
	[ComVisible(true)]
	[SecurityCritical]
	public sealed class InternalRM
	{
		// Token: 0x06004B2D RID: 19245 RVA: 0x00002194 File Offset: 0x00000394
		[Conditional("_LOGGING")]
		public static void InfoSoap(params object[] messages)
		{
		}

		// Token: 0x06004B2E RID: 19246 RVA: 0x0010CAD5 File Offset: 0x0010ACD5
		public static bool SoapCheckEnabled()
		{
			return BCLDebug.CheckEnabled("SOAP");
		}
	}
}
