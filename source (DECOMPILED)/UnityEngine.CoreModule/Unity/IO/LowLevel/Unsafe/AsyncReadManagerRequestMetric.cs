using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000070 RID: 112
	[RequiredByNativeCode]
	[NativeConditional("ENABLE_PROFILER")]
	public struct AsyncReadManagerRequestMetric
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00003A29 File Offset: 0x00001C29
		[NativeName("assetName")]
		public readonly string AssetName { get; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00003A31 File Offset: 0x00001C31
		[NativeName("fileName")]
		public readonly string FileName { get; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00003A39 File Offset: 0x00001C39
		[NativeName("offsetBytes")]
		public readonly ulong OffsetBytes { get; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00003A41 File Offset: 0x00001C41
		[NativeName("sizeBytes")]
		public readonly ulong SizeBytes { get; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00003A49 File Offset: 0x00001C49
		[NativeName("assetTypeId")]
		public readonly ulong AssetTypeId { get; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00003A51 File Offset: 0x00001C51
		[NativeName("currentBytesRead")]
		public readonly ulong CurrentBytesRead { get; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00003A59 File Offset: 0x00001C59
		[NativeName("batchReadCount")]
		public readonly uint BatchReadCount { get; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00003A61 File Offset: 0x00001C61
		[NativeName("isBatchRead")]
		public readonly bool IsBatchRead { get; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00003A69 File Offset: 0x00001C69
		[NativeName("state")]
		public readonly ProcessingState State { get; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00003A71 File Offset: 0x00001C71
		[NativeName("readType")]
		public readonly FileReadType ReadType { get; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00003A79 File Offset: 0x00001C79
		[NativeName("priorityLevel")]
		public readonly Priority PriorityLevel { get; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00003A81 File Offset: 0x00001C81
		[NativeName("subsystem")]
		public readonly AssetLoadingSubsystem Subsystem { get; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00003A89 File Offset: 0x00001C89
		[NativeName("requestTimeMicroseconds")]
		public readonly double RequestTimeMicroseconds { get; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00003A91 File Offset: 0x00001C91
		[NativeName("timeInQueueMicroseconds")]
		public readonly double TimeInQueueMicroseconds { get; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00003A99 File Offset: 0x00001C99
		[NativeName("totalTimeMicroseconds")]
		public readonly double TotalTimeMicroseconds { get; }
	}
}
