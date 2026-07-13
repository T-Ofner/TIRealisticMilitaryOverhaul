using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ABA RID: 2746
	internal sealed class UInt16TypeInfo : TraceLoggingTypeInfo<ushort>
	{
		// Token: 0x0600636E RID: 25454 RVA: 0x00143998 File Offset: 0x00141B98
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format16(format, TraceLoggingDataType.UInt16));
		}

		// Token: 0x0600636F RID: 25455 RVA: 0x001439A8 File Offset: 0x00141BA8
		public override void WriteData(TraceLoggingDataCollector collector, ref ushort value)
		{
			collector.AddScalar(value);
		}
	}
}
