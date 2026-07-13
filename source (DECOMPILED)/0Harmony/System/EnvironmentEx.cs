using System;

namespace System
{
	// Token: 0x0200044C RID: 1100
	internal static class EnvironmentEx
	{
		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001738 RID: 5944 RVA: 0x00049ED0 File Offset: 0x000480D0
		public static int CurrentManagedThreadId
		{
			get
			{
				return Environment.CurrentManagedThreadId;
			}
		}
	}
}
