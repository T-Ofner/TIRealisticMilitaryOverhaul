using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000879 RID: 2169
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class IDispatchConstantAttribute : CustomConstantAttribute
	{
		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06005462 RID: 21602 RVA: 0x00127966 File Offset: 0x00125B66
		public override object Value
		{
			get
			{
				return new DispatchWrapper(null);
			}
		}
	}
}
