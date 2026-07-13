using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000071 RID: 113
	[NativeConditional("ENABLE_PROFILER")]
	public static class AsyncReadManagerMetrics
	{
		// Token: 0x060001AB RID: 427
		[FreeFunction("AreMetricsEnabled_Internal")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool IsEnabled();

		// Token: 0x060001AC RID: 428
		[FreeFunction("GetAsyncReadManagerMetrics()->ClearMetrics")]
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void ClearMetrics_Internal();

		// Token: 0x060001AD RID: 429 RVA: 0x00003AA1 File Offset: 0x00001CA1
		public static void ClearCompletedMetrics()
		{
			AsyncReadManagerMetrics.ClearMetrics_Internal();
		}

		// Token: 0x060001AE RID: 430
		[ThreadSafe]
		[FreeFunction("GetAsyncReadManagerMetrics()->GetMarshalledMetrics")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern AsyncReadManagerRequestMetric[] GetMetrics_Internal(bool clear);

		// Token: 0x060001AF RID: 431
		[FreeFunction("GetAsyncReadManagerMetrics()->GetMetrics_NoAlloc")]
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void GetMetrics_NoAlloc_Internal([NotNull("ArgumentNullException")] List<AsyncReadManagerRequestMetric> metrics, bool clear);

		// Token: 0x060001B0 RID: 432
		[ThreadSafe]
		[FreeFunction("GetAsyncReadManagerMetrics()->GetMarshalledMetrics_Filtered_Managed")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern AsyncReadManagerRequestMetric[] GetMetrics_Filtered_Internal(AsyncReadManagerMetricsFilters filters, bool clear);

		// Token: 0x060001B1 RID: 433
		[ThreadSafe]
		[FreeFunction("GetAsyncReadManagerMetrics()->GetMetrics_NoAlloc_Filtered_Managed")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void GetMetrics_NoAlloc_Filtered_Internal([NotNull("ArgumentNullException")] List<AsyncReadManagerRequestMetric> metrics, AsyncReadManagerMetricsFilters filters, bool clear);

		// Token: 0x060001B2 RID: 434 RVA: 0x00003AAC File Offset: 0x00001CAC
		public static AsyncReadManagerRequestMetric[] GetMetrics(AsyncReadManagerMetricsFilters filters, AsyncReadManagerMetrics.Flags flags)
		{
			bool flag = (flags & AsyncReadManagerMetrics.Flags.ClearOnRead) == AsyncReadManagerMetrics.Flags.ClearOnRead;
			return AsyncReadManagerMetrics.GetMetrics_Filtered_Internal(filters, flag);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00003AD0 File Offset: 0x00001CD0
		public static void GetMetrics(List<AsyncReadManagerRequestMetric> outMetrics, AsyncReadManagerMetricsFilters filters, AsyncReadManagerMetrics.Flags flags)
		{
			bool flag = (flags & AsyncReadManagerMetrics.Flags.ClearOnRead) == AsyncReadManagerMetrics.Flags.ClearOnRead;
			AsyncReadManagerMetrics.GetMetrics_NoAlloc_Filtered_Internal(outMetrics, filters, flag);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00003AF4 File Offset: 0x00001CF4
		public static AsyncReadManagerRequestMetric[] GetMetrics(AsyncReadManagerMetrics.Flags flags)
		{
			bool flag = (flags & AsyncReadManagerMetrics.Flags.ClearOnRead) == AsyncReadManagerMetrics.Flags.ClearOnRead;
			return AsyncReadManagerMetrics.GetMetrics_Internal(flag);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00003B18 File Offset: 0x00001D18
		public static void GetMetrics(List<AsyncReadManagerRequestMetric> outMetrics, AsyncReadManagerMetrics.Flags flags)
		{
			bool flag = (flags & AsyncReadManagerMetrics.Flags.ClearOnRead) == AsyncReadManagerMetrics.Flags.ClearOnRead;
			AsyncReadManagerMetrics.GetMetrics_NoAlloc_Internal(outMetrics, flag);
		}

		// Token: 0x060001B6 RID: 438
		[FreeFunction("GetAsyncReadManagerMetrics()->StartCollecting")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void StartCollectingMetrics();

		// Token: 0x060001B7 RID: 439
		[FreeFunction("GetAsyncReadManagerMetrics()->StopCollecting")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void StopCollectingMetrics();

		// Token: 0x060001B8 RID: 440
		[FreeFunction("GetAsyncReadManagerMetrics()->GetCurrentSummaryMetrics")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern AsyncReadManagerSummaryMetrics GetSummaryMetrics_Internal(bool clear);

		// Token: 0x060001B9 RID: 441 RVA: 0x00003B3C File Offset: 0x00001D3C
		public static AsyncReadManagerSummaryMetrics GetCurrentSummaryMetrics(AsyncReadManagerMetrics.Flags flags)
		{
			bool flag = (flags & AsyncReadManagerMetrics.Flags.ClearOnRead) == AsyncReadManagerMetrics.Flags.ClearOnRead;
			return AsyncReadManagerMetrics.GetSummaryMetrics_Internal(flag);
		}

		// Token: 0x060001BA RID: 442
		[FreeFunction("GetAsyncReadManagerMetrics()->GetCurrentSummaryMetricsWithFilters")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern AsyncReadManagerSummaryMetrics GetSummaryMetricsWithFilters_Internal(AsyncReadManagerMetricsFilters metricsFilters, bool clear);

		// Token: 0x060001BB RID: 443 RVA: 0x00003B60 File Offset: 0x00001D60
		public static AsyncReadManagerSummaryMetrics GetCurrentSummaryMetrics(AsyncReadManagerMetricsFilters metricsFilters, AsyncReadManagerMetrics.Flags flags)
		{
			bool flag = (flags & AsyncReadManagerMetrics.Flags.ClearOnRead) == AsyncReadManagerMetrics.Flags.ClearOnRead;
			return AsyncReadManagerMetrics.GetSummaryMetricsWithFilters_Internal(metricsFilters, flag);
		}

		// Token: 0x060001BC RID: 444
		[ThreadSafe]
		[FreeFunction("GetAsyncReadManagerMetrics()->GetSummaryOfMetrics_Managed")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern AsyncReadManagerSummaryMetrics GetSummaryOfMetrics_Internal(AsyncReadManagerRequestMetric[] metrics);

		// Token: 0x060001BD RID: 445 RVA: 0x00003B84 File Offset: 0x00001D84
		public static AsyncReadManagerSummaryMetrics GetSummaryOfMetrics(AsyncReadManagerRequestMetric[] metrics)
		{
			return AsyncReadManagerMetrics.GetSummaryOfMetrics_Internal(metrics);
		}

		// Token: 0x060001BE RID: 446
		[ThreadSafe]
		[FreeFunction("GetAsyncReadManagerMetrics()->GetSummaryOfMetrics_FromContainer_Managed", ThrowsException = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern AsyncReadManagerSummaryMetrics GetSummaryOfMetrics_FromContainer_Internal(List<AsyncReadManagerRequestMetric> metrics);

		// Token: 0x060001BF RID: 447 RVA: 0x00003B9C File Offset: 0x00001D9C
		public static AsyncReadManagerSummaryMetrics GetSummaryOfMetrics(List<AsyncReadManagerRequestMetric> metrics)
		{
			return AsyncReadManagerMetrics.GetSummaryOfMetrics_FromContainer_Internal(metrics);
		}

		// Token: 0x060001C0 RID: 448
		[ThreadSafe]
		[FreeFunction("GetAsyncReadManagerMetrics()->GetSummaryOfMetricsWithFilters_Managed")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern AsyncReadManagerSummaryMetrics GetSummaryOfMetricsWithFilters_Internal(AsyncReadManagerRequestMetric[] metrics, AsyncReadManagerMetricsFilters metricsFilters);

		// Token: 0x060001C1 RID: 449 RVA: 0x00003BB4 File Offset: 0x00001DB4
		public static AsyncReadManagerSummaryMetrics GetSummaryOfMetrics(AsyncReadManagerRequestMetric[] metrics, AsyncReadManagerMetricsFilters metricsFilters)
		{
			return AsyncReadManagerMetrics.GetSummaryOfMetricsWithFilters_Internal(metrics, metricsFilters);
		}

		// Token: 0x060001C2 RID: 450
		[FreeFunction("GetAsyncReadManagerMetrics()->GetSummaryOfMetricsWithFilters_FromContainer_Managed", ThrowsException = true)]
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern AsyncReadManagerSummaryMetrics GetSummaryOfMetricsWithFilters_FromContainer_Internal(List<AsyncReadManagerRequestMetric> metrics, AsyncReadManagerMetricsFilters metricsFilters);

		// Token: 0x060001C3 RID: 451 RVA: 0x00003BD0 File Offset: 0x00001DD0
		public static AsyncReadManagerSummaryMetrics GetSummaryOfMetrics(List<AsyncReadManagerRequestMetric> metrics, AsyncReadManagerMetricsFilters metricsFilters)
		{
			return AsyncReadManagerMetrics.GetSummaryOfMetricsWithFilters_FromContainer_Internal(metrics, metricsFilters);
		}

		// Token: 0x060001C4 RID: 452
		[FreeFunction("GetAsyncReadManagerMetrics()->GetTotalSizeNonASRMReadsBytes")]
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern ulong GetTotalSizeOfNonASRMReadsBytes(bool emptyAfterRead);

		// Token: 0x02000072 RID: 114
		[Flags]
		public enum Flags
		{
			// Token: 0x040001A6 RID: 422
			None = 0,
			// Token: 0x040001A7 RID: 423
			ClearOnRead = 1
		}
	}
}
