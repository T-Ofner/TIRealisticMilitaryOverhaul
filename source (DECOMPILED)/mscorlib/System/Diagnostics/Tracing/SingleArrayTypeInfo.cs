using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AD1 RID: 2769
	internal sealed class SingleArrayTypeInfo : TraceLoggingTypeInfo<float[]>
	{
		// Token: 0x060063B3 RID: 25523 RVA: 0x00143D33 File Offset: 0x00141F33
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format32(format, TraceLoggingDataType.Float));
		}

		// Token: 0x060063B4 RID: 25524 RVA: 0x00143D44 File Offset: 0x00141F44
		public override void WriteData(TraceLoggingDataCollector collector, ref float[] value)
		{
			collector.AddArray(value);
		}
	}
}
