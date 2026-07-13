using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ACB RID: 2763
	internal sealed class Int64ArrayTypeInfo : TraceLoggingTypeInfo<long[]>
	{
		// Token: 0x060063A1 RID: 25505 RVA: 0x00143C58 File Offset: 0x00141E58
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format64(format, TraceLoggingDataType.Int64));
		}

		// Token: 0x060063A2 RID: 25506 RVA: 0x00143C69 File Offset: 0x00141E69
		public override void WriteData(TraceLoggingDataCollector collector, ref long[] value)
		{
			collector.AddArray(value);
		}
	}
}
