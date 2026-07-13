using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ABF RID: 2751
	internal sealed class IntPtrTypeInfo : TraceLoggingTypeInfo<IntPtr>
	{
		// Token: 0x0600637D RID: 25469 RVA: 0x00143A44 File Offset: 0x00141C44
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.FormatPtr(format, Statics.IntPtrType));
		}

		// Token: 0x0600637E RID: 25470 RVA: 0x00143A58 File Offset: 0x00141C58
		public override void WriteData(TraceLoggingDataCollector collector, ref IntPtr value)
		{
			collector.AddScalar(value);
		}
	}
}
