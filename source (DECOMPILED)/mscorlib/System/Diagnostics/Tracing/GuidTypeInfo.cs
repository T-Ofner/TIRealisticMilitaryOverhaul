using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ADB RID: 2779
	internal sealed class GuidTypeInfo : TraceLoggingTypeInfo<Guid>
	{
		// Token: 0x060063DA RID: 25562 RVA: 0x00143E33 File Offset: 0x00142033
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.MakeDataType(TraceLoggingDataType.Guid, format));
		}

		// Token: 0x060063DB RID: 25563 RVA: 0x00143E44 File Offset: 0x00142044
		public override void WriteData(TraceLoggingDataCollector collector, ref Guid value)
		{
			collector.AddScalar(value);
		}
	}
}
