using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ACA RID: 2762
	internal sealed class UInt32ArrayTypeInfo : TraceLoggingTypeInfo<uint[]>
	{
		// Token: 0x0600639E RID: 25502 RVA: 0x00143C36 File Offset: 0x00141E36
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format32(format, TraceLoggingDataType.UInt32));
		}

		// Token: 0x0600639F RID: 25503 RVA: 0x00143C46 File Offset: 0x00141E46
		public override void WriteData(TraceLoggingDataCollector collector, ref uint[] value)
		{
			collector.AddArray(value);
		}
	}
}
