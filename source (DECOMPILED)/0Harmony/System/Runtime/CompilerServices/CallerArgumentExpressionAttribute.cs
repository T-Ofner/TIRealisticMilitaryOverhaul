using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000490 RID: 1168
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
	internal sealed class CallerArgumentExpressionAttribute : Attribute
	{
		// Token: 0x060019CA RID: 6602 RVA: 0x00054587 File Offset: 0x00052787
		public CallerArgumentExpressionAttribute(string parameterName)
		{
			this.ParameterName = parameterName;
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060019CB RID: 6603 RVA: 0x00054596 File Offset: 0x00052796
		public string ParameterName { get; }
	}
}
