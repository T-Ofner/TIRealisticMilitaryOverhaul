using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000073 RID: 115
	[NativeConditional("ENABLE_PROFILER")]
	[NativeAsStruct]
	[StructLayout(LayoutKind.Sequential)]
	public class AsyncReadManagerSummaryMetrics
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00003BE9 File Offset: 0x00001DE9
		[NativeName("totalBytesRead")]
		public ulong TotalBytesRead { get; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00003BF1 File Offset: 0x00001DF1
		[NativeName("averageBandwidthMBPerSecond")]
		public float AverageBandwidthMBPerSecond { get; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x00003BF9 File Offset: 0x00001DF9
		[NativeName("averageReadSizeInBytes")]
		public float AverageReadSizeInBytes { get; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00003C01 File Offset: 0x00001E01
		[NativeName("averageWaitTimeMicroseconds")]
		public float AverageWaitTimeMicroseconds { get; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00003C09 File Offset: 0x00001E09
		[NativeName("averageReadTimeMicroseconds")]
		public float AverageReadTimeMicroseconds { get; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00003C11 File Offset: 0x00001E11
		[NativeName("averageTotalRequestTimeMicroseconds")]
		public float AverageTotalRequestTimeMicroseconds { get; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00003C19 File Offset: 0x00001E19
		[NativeName("averageThroughputMBPerSecond")]
		public float AverageThroughputMBPerSecond { get; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00003C21 File Offset: 0x00001E21
		[NativeName("longestWaitTimeMicroseconds")]
		public float LongestWaitTimeMicroseconds { get; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00003C29 File Offset: 0x00001E29
		[NativeName("longestReadTimeMicroseconds")]
		public float LongestReadTimeMicroseconds { get; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00003C31 File Offset: 0x00001E31
		[NativeName("longestReadAssetType")]
		public ulong LongestReadAssetType { get; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00003C39 File Offset: 0x00001E39
		[NativeName("longestWaitAssetType")]
		public ulong LongestWaitAssetType { get; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00003C41 File Offset: 0x00001E41
		[NativeName("longestReadSubsystem")]
		public AssetLoadingSubsystem LongestReadSubsystem { get; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00003C49 File Offset: 0x00001E49
		[NativeName("longestWaitSubsystem")]
		public AssetLoadingSubsystem LongestWaitSubsystem { get; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00003C51 File Offset: 0x00001E51
		[NativeName("numberOfInProgressRequests")]
		public int NumberOfInProgressRequests { get; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00003C59 File Offset: 0x00001E59
		[NativeName("numberOfCompletedRequests")]
		public int NumberOfCompletedRequests { get; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00003C61 File Offset: 0x00001E61
		[NativeName("numberOfFailedRequests")]
		public int NumberOfFailedRequests { get; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00003C69 File Offset: 0x00001E69
		[NativeName("numberOfWaitingRequests")]
		public int NumberOfWaitingRequests { get; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00003C71 File Offset: 0x00001E71
		[NativeName("numberOfCanceledRequests")]
		public int NumberOfCanceledRequests { get; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x00003C79 File Offset: 0x00001E79
		[NativeName("totalNumberOfRequests")]
		public int TotalNumberOfRequests { get; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00003C81 File Offset: 0x00001E81
		[NativeName("numberOfCachedReads")]
		public int NumberOfCachedReads { get; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00003C89 File Offset: 0x00001E89
		[NativeName("numberOfAsyncReads")]
		public int NumberOfAsyncReads { get; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00003C91 File Offset: 0x00001E91
		[NativeName("numberOfSyncReads")]
		public int NumberOfSyncReads { get; }
	}
}
