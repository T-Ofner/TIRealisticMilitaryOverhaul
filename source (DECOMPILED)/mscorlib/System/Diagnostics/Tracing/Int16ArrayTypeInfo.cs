using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AC7 RID: 2759
	internal sealed class Int16ArrayTypeInfo : TraceLoggingTypeInfo<short[]>
	{
		// Token: 0x06006395 RID: 25493 RVA: 0x00143BD0 File Offset: 0x00141DD0
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format16(format, TraceLoggingDataType.Int16));
		}

		// Token: 0x06006396 RID: 25494 RVA: 0x00143BE0 File Offset: 0x00141DE0
		public override void WriteData(TraceLoggingDataCollector collector, ref short[] value)
		{
			collector.AddArray(value);
		}
	}
}
