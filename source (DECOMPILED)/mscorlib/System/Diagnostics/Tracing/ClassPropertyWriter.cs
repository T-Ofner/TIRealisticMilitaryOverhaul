using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AB1 RID: 2737
	internal class ClassPropertyWriter<ContainerType, ValueType> : PropertyAccessor<ContainerType>
	{
		// Token: 0x06006353 RID: 25427 RVA: 0x001437C2 File Offset: 0x001419C2
		public ClassPropertyWriter(PropertyAnalysis property)
		{
			this.valueTypeInfo = (TraceLoggingTypeInfo<ValueType>)property.typeInfo;
			this.getter = (ClassPropertyWriter<ContainerType, ValueType>.Getter)Statics.CreateDelegate(typeof(ClassPropertyWriter<ContainerType, ValueType>.Getter), property.getterInfo);
		}

		// Token: 0x06006354 RID: 25428 RVA: 0x001437FC File Offset: 0x001419FC
		public override void Write(TraceLoggingDataCollector collector, ref ContainerType container)
		{
			ValueType valueType = ((container == null) ? default(ValueType) : this.getter(container));
			this.valueTypeInfo.WriteData(collector, ref valueType);
		}

		// Token: 0x06006355 RID: 25429 RVA: 0x00143844 File Offset: 0x00141A44
		public override object GetData(ContainerType container)
		{
			return (container == null) ? default(ValueType) : this.getter(container);
		}

		// Token: 0x04003182 RID: 12674
		private readonly TraceLoggingTypeInfo<ValueType> valueTypeInfo;

		// Token: 0x04003183 RID: 12675
		private readonly ClassPropertyWriter<ContainerType, ValueType>.Getter getter;

		// Token: 0x02000AB2 RID: 2738
		// (Invoke) Token: 0x06006357 RID: 25431
		private delegate ValueType Getter(ContainerType container);
	}
}
