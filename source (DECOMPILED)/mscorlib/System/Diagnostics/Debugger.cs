using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x02000A6B RID: 2667
	[ComVisible(true)]
	[MonoTODO("The Debugger class is not functional")]
	public sealed class Debugger
	{
		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x06006195 RID: 24981 RVA: 0x00140561 File Offset: 0x0013E761
		public static bool IsAttached
		{
			get
			{
				return Debugger.IsAttached_internal();
			}
		}

		// Token: 0x06006196 RID: 24982
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool IsAttached_internal();

		// Token: 0x06006197 RID: 24983 RVA: 0x00002194 File Offset: 0x00000394
		public static void Break()
		{
		}

		// Token: 0x06006198 RID: 24984
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool IsLogging();

		// Token: 0x06006199 RID: 24985 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("Not implemented")]
		public static bool Launch()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600619A RID: 24986
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Log(int level, string category, string message);

		// Token: 0x0600619B RID: 24987 RVA: 0x00002194 File Offset: 0x00000394
		public static void NotifyOfCrossThreadDependency()
		{
		}

		// Token: 0x0600619C RID: 24988 RVA: 0x00002111 File Offset: 0x00000311
		[Obsolete("Call the static methods directly on this type", true)]
		public Debugger()
		{
		}

		// Token: 0x040030BF RID: 12479
		public static readonly string DefaultCategory = "";
	}
}
