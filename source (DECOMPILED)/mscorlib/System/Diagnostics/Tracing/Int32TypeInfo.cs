using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ABB RID: 2747
	internal sealed class Int32TypeInfo : TraceLoggingTypeInfo<int>
	{
		// Token: 0x06006371 RID: 25457 RVA: 0x001439BA File Offset: 0x00141BBA
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format32(format, TraceLoggingDataType.Int32));
		}

		// Token: 0x06006372 RID: 25458 RVA: 0x001439CA File Offset: 0x00141BCA
		public override void WriteData(TraceLoggingDataCollector collector, ref int value)
		{
			collector.AddScalar(value);
		}
	}
}
