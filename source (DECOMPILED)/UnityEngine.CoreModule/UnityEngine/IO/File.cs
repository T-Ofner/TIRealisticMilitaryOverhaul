using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine.IO
{
	// Token: 0x020003EB RID: 1003
	[NativeHeader("Runtime/VirtualFileSystem/VirtualFileSystem.h")]
	[StaticAccessor("FileAccessor", StaticAccessorType.DoubleColon)]
	[NativeConditional("ENABLE_PROFILER")]
	internal static class File
	{
		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x0600225F RID: 8799 RVA: 0x0003A184 File Offset: 0x00038384
		internal static ulong totalOpenCalls
		{
			get
			{
				return File.GetTotalOpenCalls();
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06002260 RID: 8800 RVA: 0x0003A19C File Offset: 0x0003839C
		internal static ulong totalCloseCalls
		{
			get
			{
				return File.GetTotalCloseCalls();
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06002261 RID: 8801 RVA: 0x0003A1B4 File Offset: 0x000383B4
		internal static ulong totalReadCalls
		{
			get
			{
				return File.GetTotalReadCalls();
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06002262 RID: 8802 RVA: 0x0003A1CC File Offset: 0x000383CC
		internal static ulong totalWriteCalls
		{
			get
			{
				return File.GetTotalWriteCalls();
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06002263 RID: 8803 RVA: 0x0003A1E4 File Offset: 0x000383E4
		internal static ulong totalSeekCalls
		{
			get
			{
				return File.GetTotalSeekCalls();
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06002264 RID: 8804 RVA: 0x0003A1FC File Offset: 0x000383FC
		internal static ulong totalZeroSeekCalls
		{
			get
			{
				return File.GetTotalZeroSeekCalls();
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06002265 RID: 8805 RVA: 0x0003A214 File Offset: 0x00038414
		internal static ulong totalFilesOpened
		{
			get
			{
				return File.GetTotalFilesOpened();
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06002266 RID: 8806 RVA: 0x0003A22C File Offset: 0x0003842C
		internal static ulong totalFilesClosed
		{
			get
			{
				return File.GetTotalFilesClosed();
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06002267 RID: 8807 RVA: 0x0003A244 File Offset: 0x00038444
		internal static ulong totalBytesRead
		{
			get
			{
				return File.GetTotalBytesRead();
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06002268 RID: 8808 RVA: 0x0003A25C File Offset: 0x0003845C
		internal static ulong totalBytesWritten
		{
			get
			{
				return File.GetTotalBytesWritten();
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x0600226A RID: 8810 RVA: 0x0003A280 File Offset: 0x00038480
		// (set) Token: 0x06002269 RID: 8809 RVA: 0x0003A273 File Offset: 0x00038473
		internal static bool recordZeroSeeks
		{
			get
			{
				return File.GetRecordZeroSeeks();
			}
			set
			{
				File.SetRecordZeroSeeks(value);
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x0600226B RID: 8811 RVA: 0x0003A298 File Offset: 0x00038498
		// (set) Token: 0x0600226C RID: 8812 RVA: 0x0003A2AF File Offset: 0x000384AF
		internal static ThreadIORestrictionMode MainThreadIORestrictionMode
		{
			get
			{
				return File.GetMainThreadFileIORestriction();
			}
			set
			{
				File.SetMainThreadFileIORestriction(value);
			}
		}

		// Token: 0x0600226D RID: 8813
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void SetRecordZeroSeeks(bool enable);

		// Token: 0x0600226E RID: 8814
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool GetRecordZeroSeeks();

		// Token: 0x0600226F RID: 8815
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern ulong GetTotalOpenCalls();

		// Token: 0x06002270 RID: 8816
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern ulong GetTotalCloseCalls();

		// Token: 0x06002271 RID: 8817
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern ulong GetTotalReadCalls();

		// Token: 0x06002272 RID: 8818
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern ulong GetTotalWriteCalls();

		// Token: 0x06002273 RID: 8819
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern ulong GetTotalSeekCalls();

		// Token: 0x06002274 RID: 8820
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern ulong GetTotalZeroSeekCalls();

		// Token: 0x06002275 RID: 8821
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern ulong GetTotalFilesOpened();

		// Token: 0x06002276 RID: 8822
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern ulong GetTotalFilesClosed();

		// Token: 0x06002277 RID: 8823
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern ulong GetTotalBytesRead();

		// Token: 0x06002278 RID: 8824
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern ulong GetTotalBytesWritten();

		// Token: 0x06002279 RID: 8825
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetMainThreadFileIORestriction(ThreadIORestrictionMode mode);

		// Token: 0x0600227A RID: 8826
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern ThreadIORestrictionMode GetMainThreadFileIORestriction();
	}
}
