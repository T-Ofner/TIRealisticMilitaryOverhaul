using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ACC RID: 2764
	internal sealed class UInt64ArrayTypeInfo : TraceLoggingTypeInfo<ulong[]>
	{
		// Token: 0x060063A4 RID: 25508 RVA: 0x00143C7B File Offset: 0x00141E7B
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format64(format, TraceLoggingDataType.UInt64));
		}

		// Token: 0x060063A5 RID: 25509 RVA: 0x00143C8C File Offset: 0x00141E8C
		public override void WriteData(TraceLoggingDataCollector collector, ref ulong[] value)
		{
			collector.AddArray(value);
		}
	}
}
