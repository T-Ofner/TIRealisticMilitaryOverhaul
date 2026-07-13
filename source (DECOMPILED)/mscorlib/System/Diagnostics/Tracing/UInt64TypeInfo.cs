using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ABE RID: 2750
	internal sealed class UInt64TypeInfo : TraceLoggingTypeInfo<ulong>
	{
		// Token: 0x0600637A RID: 25466 RVA: 0x00143A21 File Offset: 0x00141C21
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format64(format, TraceLoggingDataType.UInt64));
		}

		// Token: 0x0600637B RID: 25467 RVA: 0x00143A32 File Offset: 0x00141C32
		public override void WriteData(TraceLoggingDataCollector collector, ref ulong value)
		{
			collector.AddScalar(value);
		}
	}
}
