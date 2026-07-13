using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ADA RID: 2778
	internal sealed class StringTypeInfo : TraceLoggingTypeInfo<string>
	{
		// Token: 0x060063D6 RID: 25558 RVA: 0x00143DEE File Offset: 0x00141FEE
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddBinary(name, Statics.MakeDataType(TraceLoggingDataType.CountedUtf16String, format));
		}

		// Token: 0x060063D7 RID: 25559 RVA: 0x00143DFF File Offset: 0x00141FFF
		public override void WriteData(TraceLoggingDataCollector collector, ref string value)
		{
			collector.AddBinary(value);
		}

		// Token: 0x060063D8 RID: 25560 RVA: 0x00143E0C File Offset: 0x0014200C
		public override object GetData(object value)
		{
			object obj = base.GetData(value);
			if (obj == null)
			{
				obj = "";
			}
			return obj;
		}
	}
}
