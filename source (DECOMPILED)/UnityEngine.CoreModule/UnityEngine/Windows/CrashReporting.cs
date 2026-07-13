using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine.Windows
{
	// Token: 0x02000262 RID: 610
	public static class CrashReporting
	{
		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06001A4B RID: 6731
		public static extern string crashReportFolder
		{
			[ThreadSafe]
			[NativeHeader("PlatformDependent/WinPlayer/Bindings/CrashReportingBindings.h")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}
	}
}
