using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000889 RID: 2185
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class IUnknownConstantAttribute : CustomConstantAttribute
	{
		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x0600546A RID: 21610 RVA: 0x0012799D File Offset: 0x00125B9D
		public override object Value
		{
			get
			{
				return new UnknownWrapper(null);
			}
		}
	}
}
