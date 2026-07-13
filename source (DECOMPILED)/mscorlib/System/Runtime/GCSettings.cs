using System;
using System.Runtime.ConstrainedExecution;

namespace System.Runtime
{
	// Token: 0x020006B7 RID: 1719
	public static class GCSettings
	{
		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06004967 RID: 18791 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("Always returns false")]
		public static bool IsServerGC
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06004968 RID: 18792 RVA: 0x00003B29 File Offset: 0x00001D29
		// (set) Token: 0x06004969 RID: 18793 RVA: 0x00002194 File Offset: 0x00000394
		[MonoTODO("Always returns GCLatencyMode.Interactive and ignores set")]
		public static GCLatencyMode LatencyMode
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get
			{
				return GCLatencyMode.Interactive;
			}
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			set
			{
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x0600496A RID: 18794 RVA: 0x00107CEA File Offset: 0x00105EEA
		// (set) Token: 0x0600496B RID: 18795 RVA: 0x00107CF1 File Offset: 0x00105EF1
		public static GCLargeObjectHeapCompactionMode LargeObjectHeapCompactionMode
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get;
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			set;
		}
	}
}
