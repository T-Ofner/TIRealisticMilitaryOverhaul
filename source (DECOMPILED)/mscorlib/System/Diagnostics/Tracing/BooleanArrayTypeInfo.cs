using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AC4 RID: 2756
	internal sealed class BooleanArrayTypeInfo : TraceLoggingTypeInfo<bool[]>
	{
		// Token: 0x0600638C RID: 25484 RVA: 0x00143AFC File Offset: 0x00141CFC
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format8(format, TraceLoggingDataType.Boolean8));
		}

		// Token: 0x0600638D RID: 25485 RVA: 0x00143B10 File Offset: 0x00141D10
		public override void WriteData(TraceLoggingDataCollector collector, ref bool[] value)
		{
			collector.AddArray(value);
		}
	}
}
