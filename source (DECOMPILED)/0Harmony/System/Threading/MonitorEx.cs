using System;
using System.Runtime.CompilerServices;

namespace System.Threading
{
	// Token: 0x02000465 RID: 1125
	internal static class MonitorEx
	{
		// Token: 0x0600188E RID: 6286 RVA: 0x00051471 File Offset: 0x0004F671
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Enter(object obj, ref bool lockTaken)
		{
			Monitor.Enter(obj, ref lockTaken);
		}
	}
}
