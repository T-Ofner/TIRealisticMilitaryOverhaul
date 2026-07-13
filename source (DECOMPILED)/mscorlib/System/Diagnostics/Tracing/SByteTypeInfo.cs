using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AB8 RID: 2744
	internal sealed class SByteTypeInfo : TraceLoggingTypeInfo<sbyte>
	{
		// Token: 0x06006368 RID: 25448 RVA: 0x00143954 File Offset: 0x00141B54
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format8(format, TraceLoggingDataType.Int8));
		}

		// Token: 0x06006369 RID: 25449 RVA: 0x00143964 File Offset: 0x00141B64
		public override void WriteData(TraceLoggingDataCollector collector, ref sbyte value)
		{
			collector.AddScalar(value);
		}
	}
}
