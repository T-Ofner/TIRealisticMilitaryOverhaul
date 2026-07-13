using System;
using System.Reflection;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AB3 RID: 2739
	internal sealed class PropertyAnalysis
	{
		// Token: 0x0600635A RID: 25434 RVA: 0x00143875 File Offset: 0x00141A75
		public PropertyAnalysis(string name, MethodInfo getterInfo, TraceLoggingTypeInfo typeInfo, EventFieldAttribute fieldAttribute)
		{
			this.name = name;
			this.getterInfo = getterInfo;
			this.typeInfo = typeInfo;
			this.fieldAttribute = fieldAttribute;
		}

		// Token: 0x04003184 RID: 12676
		internal readonly string name;

		// Token: 0x04003185 RID: 12677
		internal readonly MethodInfo getterInfo;

		// Token: 0x04003186 RID: 12678
		internal readonly TraceLoggingTypeInfo typeInfo;

		// Token: 0x04003187 RID: 12679
		internal readonly EventFieldAttribute fieldAttribute;
	}
}
