using System;
using System.Reflection;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AAE RID: 2734
	internal class NonGenericProperytWriter<ContainerType> : PropertyAccessor<ContainerType>
	{
		// Token: 0x06006349 RID: 25417 RVA: 0x00143693 File Offset: 0x00141893
		public NonGenericProperytWriter(PropertyAnalysis property)
		{
			this.getterInfo = property.getterInfo;
			this.typeInfo = property.typeInfo;
		}

		// Token: 0x0600634A RID: 25418 RVA: 0x001436B4 File Offset: 0x001418B4
		public override void Write(TraceLoggingDataCollector collector, ref ContainerType container)
		{
			object obj = ((container == null) ? null : this.getterInfo.Invoke(container, null));
			this.typeInfo.WriteObjectData(collector, obj);
		}

		// Token: 0x0600634B RID: 25419 RVA: 0x001436F6 File Offset: 0x001418F6
		public override object GetData(ContainerType container)
		{
			if (container != null)
			{
				return this.getterInfo.Invoke(container, null);
			}
			return null;
		}

		// Token: 0x0400317E RID: 12670
		private readonly TraceLoggingTypeInfo typeInfo;

		// Token: 0x0400317F RID: 12671
		private readonly MethodInfo getterInfo;
	}
}
