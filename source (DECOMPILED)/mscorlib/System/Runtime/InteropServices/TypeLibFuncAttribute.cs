using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008BB RID: 2235
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	public sealed class TypeLibFuncAttribute : Attribute
	{
		// Token: 0x06005502 RID: 21762 RVA: 0x00128878 File Offset: 0x00126A78
		public TypeLibFuncAttribute(TypeLibFuncFlags flags)
		{
			this._val = flags;
		}

		// Token: 0x06005503 RID: 21763 RVA: 0x00128878 File Offset: 0x00126A78
		public TypeLibFuncAttribute(short flags)
		{
			this._val = (TypeLibFuncFlags)flags;
		}

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06005504 RID: 21764 RVA: 0x00128887 File Offset: 0x00126A87
		public TypeLibFuncFlags Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002C3C RID: 11324
		internal TypeLibFuncFlags _val;
	}
}
