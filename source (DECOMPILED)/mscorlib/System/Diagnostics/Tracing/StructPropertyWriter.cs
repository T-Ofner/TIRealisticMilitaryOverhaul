using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AAF RID: 2735
	internal class StructPropertyWriter<ContainerType, ValueType> : PropertyAccessor<ContainerType>
	{
		// Token: 0x0600634C RID: 25420 RVA: 0x00143714 File Offset: 0x00141914
		public StructPropertyWriter(PropertyAnalysis property)
		{
			this.valueTypeInfo = (TraceLoggingTypeInfo<ValueType>)property.typeInfo;
			this.getter = (StructPropertyWriter<ContainerType, ValueType>.Getter)Statics.CreateDelegate(typeof(StructPropertyWriter<ContainerType, ValueType>.Getter), property.getterInfo);
		}

		// Token: 0x0600634D RID: 25421 RVA: 0x00143750 File Offset: 0x00141950
		public override void Write(TraceLoggingDataCollector collector, ref ContainerType container)
		{
			ValueType valueType = ((container == null) ? default(ValueType) : this.getter(ref container));
			this.valueTypeInfo.WriteData(collector, ref valueType);
		}

		// Token: 0x0600634E RID: 25422 RVA: 0x00143790 File Offset: 0x00141990
		public override object GetData(ContainerType container)
		{
			return (container == null) ? default(ValueType) : this.getter(ref container);
		}

		// Token: 0x04003180 RID: 12672
		private readonly TraceLoggingTypeInfo<ValueType> valueTypeInfo;

		// Token: 0x04003181 RID: 12673
		private readonly StructPropertyWriter<ContainerType, ValueType>.Getter getter;

		// Token: 0x02000AB0 RID: 2736
		// (Invoke) Token: 0x06006350 RID: 25424
		private delegate ValueType Getter(ref ContainerType container);
	}
}
