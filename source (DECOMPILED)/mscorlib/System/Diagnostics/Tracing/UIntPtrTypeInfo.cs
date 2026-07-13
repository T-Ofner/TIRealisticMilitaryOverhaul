using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AC0 RID: 2752
	internal sealed class UIntPtrTypeInfo : TraceLoggingTypeInfo<UIntPtr>
	{
		// Token: 0x06006380 RID: 25472 RVA: 0x00143A6A File Offset: 0x00141C6A
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.FormatPtr(format, Statics.UIntPtrType));
		}

		// Token: 0x06006381 RID: 25473 RVA: 0x00143A7E File Offset: 0x00141C7E
		public override void WriteData(TraceLoggingDataCollector collector, ref UIntPtr value)
		{
			collector.AddScalar(value);
		}
	}
}
