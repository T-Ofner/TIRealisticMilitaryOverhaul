using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AB9 RID: 2745
	internal sealed class Int16TypeInfo : TraceLoggingTypeInfo<short>
	{
		// Token: 0x0600636B RID: 25451 RVA: 0x00143976 File Offset: 0x00141B76
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format16(format, TraceLoggingDataType.Int16));
		}

		// Token: 0x0600636C RID: 25452 RVA: 0x00143986 File Offset: 0x00141B86
		public override void WriteData(TraceLoggingDataCollector collector, ref short value)
		{
			collector.AddScalar(value);
		}
	}
}
