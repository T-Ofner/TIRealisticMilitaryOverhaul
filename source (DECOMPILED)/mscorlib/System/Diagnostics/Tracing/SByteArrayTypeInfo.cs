using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AC6 RID: 2758
	internal sealed class SByteArrayTypeInfo : TraceLoggingTypeInfo<sbyte[]>
	{
		// Token: 0x06006392 RID: 25490 RVA: 0x00143BAE File Offset: 0x00141DAE
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format8(format, TraceLoggingDataType.Int8));
		}

		// Token: 0x06006393 RID: 25491 RVA: 0x00143BBE File Offset: 0x00141DBE
		public override void WriteData(TraceLoggingDataCollector collector, ref sbyte[] value)
		{
			collector.AddArray(value);
		}
	}
}
