using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AC9 RID: 2761
	internal sealed class Int32ArrayTypeInfo : TraceLoggingTypeInfo<int[]>
	{
		// Token: 0x0600639B RID: 25499 RVA: 0x00143C14 File Offset: 0x00141E14
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format32(format, TraceLoggingDataType.Int32));
		}

		// Token: 0x0600639C RID: 25500 RVA: 0x00143C24 File Offset: 0x00141E24
		public override void WriteData(TraceLoggingDataCollector collector, ref int[] value)
		{
			collector.AddArray(value);
		}
	}
}
