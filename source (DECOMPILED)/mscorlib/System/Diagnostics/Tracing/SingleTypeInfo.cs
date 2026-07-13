using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AC2 RID: 2754
	internal sealed class SingleTypeInfo : TraceLoggingTypeInfo<float>
	{
		// Token: 0x06006386 RID: 25478 RVA: 0x00143AB3 File Offset: 0x00141CB3
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format32(format, TraceLoggingDataType.Float));
		}

		// Token: 0x06006387 RID: 25479 RVA: 0x00143AC4 File Offset: 0x00141CC4
		public override void WriteData(TraceLoggingDataCollector collector, ref float value)
		{
			collector.AddScalar(value);
		}
	}
}
