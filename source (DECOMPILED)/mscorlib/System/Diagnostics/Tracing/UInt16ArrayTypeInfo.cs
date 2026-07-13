using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AC8 RID: 2760
	internal sealed class UInt16ArrayTypeInfo : TraceLoggingTypeInfo<ushort[]>
	{
		// Token: 0x06006398 RID: 25496 RVA: 0x00143BF2 File Offset: 0x00141DF2
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format16(format, TraceLoggingDataType.UInt16));
		}

		// Token: 0x06006399 RID: 25497 RVA: 0x00143C02 File Offset: 0x00141E02
		public override void WriteData(TraceLoggingDataCollector collector, ref ushort[] value)
		{
			collector.AddArray(value);
		}
	}
}
