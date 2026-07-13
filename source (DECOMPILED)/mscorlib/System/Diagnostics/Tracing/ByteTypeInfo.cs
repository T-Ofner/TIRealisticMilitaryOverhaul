using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AB7 RID: 2743
	internal sealed class ByteTypeInfo : TraceLoggingTypeInfo<byte>
	{
		// Token: 0x06006365 RID: 25445 RVA: 0x00143932 File Offset: 0x00141B32
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format8(format, TraceLoggingDataType.UInt8));
		}

		// Token: 0x06006366 RID: 25446 RVA: 0x00143942 File Offset: 0x00141B42
		public override void WriteData(TraceLoggingDataCollector collector, ref byte value)
		{
			collector.AddScalar(value);
		}
	}
}
