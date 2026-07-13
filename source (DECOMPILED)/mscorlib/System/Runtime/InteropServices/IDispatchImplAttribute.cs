using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008B4 RID: 2228
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class, Inherited = false)]
	[Obsolete("This attribute is deprecated and will be removed in a future version.", false)]
	[ComVisible(true)]
	public sealed class IDispatchImplAttribute : Attribute
	{
		// Token: 0x060054F5 RID: 21749 RVA: 0x00128747 File Offset: 0x00126947
		public IDispatchImplAttribute(IDispatchImplType implType)
		{
			this._val = implType;
		}

		// Token: 0x060054F6 RID: 21750 RVA: 0x00128747 File Offset: 0x00126947
		public IDispatchImplAttribute(short implType)
		{
			this._val = (IDispatchImplType)implType;
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x060054F7 RID: 21751 RVA: 0x00128756 File Offset: 0x00126956
		public IDispatchImplType Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002C0E RID: 11278
		internal IDispatchImplType _val;
	}
}
