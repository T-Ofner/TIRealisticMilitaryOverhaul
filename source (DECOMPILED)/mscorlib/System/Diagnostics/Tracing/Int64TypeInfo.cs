using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ABD RID: 2749
	internal sealed class Int64TypeInfo : TraceLoggingTypeInfo<long>
	{
		// Token: 0x06006377 RID: 25463 RVA: 0x001439FE File Offset: 0x00141BFE
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format64(format, TraceLoggingDataType.Int64));
		}

		// Token: 0x06006378 RID: 25464 RVA: 0x00143A0F File Offset: 0x00141C0F
		public override void WriteData(TraceLoggingDataCollector collector, ref long value)
		{
			collector.AddScalar(value);
		}
	}
}
