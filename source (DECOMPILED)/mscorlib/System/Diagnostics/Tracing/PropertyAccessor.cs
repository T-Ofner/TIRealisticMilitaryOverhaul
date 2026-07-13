using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AAD RID: 2733
	internal abstract class PropertyAccessor<ContainerType>
	{
		// Token: 0x06006345 RID: 25413
		public abstract void Write(TraceLoggingDataCollector collector, ref ContainerType value);

		// Token: 0x06006346 RID: 25414
		public abstract object GetData(ContainerType value);

		// Token: 0x06006347 RID: 25415 RVA: 0x00143618 File Offset: 0x00141818
		public static PropertyAccessor<ContainerType> Create(PropertyAnalysis property)
		{
			Type returnType = property.getterInfo.ReturnType;
			if (!Statics.IsValueType(typeof(ContainerType)))
			{
				if (returnType == typeof(int))
				{
					return new ClassPropertyWriter<ContainerType, int>(property);
				}
				if (returnType == typeof(long))
				{
					return new ClassPropertyWriter<ContainerType, long>(property);
				}
				if (returnType == typeof(string))
				{
					return new ClassPropertyWriter<ContainerType, string>(property);
				}
			}
			return new NonGenericProperytWriter<ContainerType>(property);
		}
	}
}
