using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine.Scripting
{
	// Token: 0x020002AE RID: 686
	[NativeHeader("Runtime/Scripting/GarbageCollector.h")]
	public static class GarbageCollector
	{
		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06001C06 RID: 7174 RVA: 0x0002D7CC File Offset: 0x0002B9CC
		// (remove) Token: 0x06001C07 RID: 7175 RVA: 0x0002D800 File Offset: 0x0002BA00
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<GarbageCollector.Mode> GCModeChanged;

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06001C08 RID: 7176 RVA: 0x0002D834 File Offset: 0x0002BA34
		// (set) Token: 0x06001C09 RID: 7177 RVA: 0x0002D84C File Offset: 0x0002BA4C
		public static GarbageCollector.Mode GCMode
		{
			get
			{
				return GarbageCollector.GetMode();
			}
			set
			{
				bool flag = value == GarbageCollector.GetMode();
				if (!flag)
				{
					GarbageCollector.SetMode(value);
					bool flag2 = GarbageCollector.GCModeChanged != null;
					if (flag2)
					{
						GarbageCollector.GCModeChanged(value);
					}
				}
			}
		}

		// Token: 0x06001C0A RID: 7178
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetMode(GarbageCollector.Mode mode);

		// Token: 0x06001C0B RID: 7179
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern GarbageCollector.Mode GetMode();

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001C0C RID: 7180
		public static extern bool isIncremental
		{
			[NativeMethod("GetIncrementalEnabled")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001C0D RID: 7181
		// (set) Token: 0x06001C0E RID: 7182
		public static extern ulong incrementalTimeSliceNanoseconds
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x06001C0F RID: 7183
		[NativeMethod("CollectIncrementalWrapper")]
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool CollectIncremental(ulong nanoseconds = 0UL);

		// Token: 0x020002AF RID: 687
		public enum Mode
		{
			// Token: 0x0400090F RID: 2319
			Disabled,
			// Token: 0x04000910 RID: 2320
			Enabled,
			// Token: 0x04000911 RID: 2321
			Manual
		}
	}
}
