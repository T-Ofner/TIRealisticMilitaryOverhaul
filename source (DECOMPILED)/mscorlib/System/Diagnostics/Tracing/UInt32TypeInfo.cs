using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ABC RID: 2748
	internal sealed class UInt32TypeInfo : TraceLoggingTypeInfo<uint>
	{
		// Token: 0x06006374 RID: 25460 RVA: 0x001439DC File Offset: 0x00141BDC
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format32(format, TraceLoggingDataType.UInt32));
		}

		// Token: 0x06006375 RID: 25461 RVA: 0x001439EC File Offset: 0x00141BEC
		public override void WriteData(TraceLoggingDataCollector collector, ref uint value)
		{
			collector.AddScalar(value);
		}
	}
}
