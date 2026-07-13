using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008BC RID: 2236
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Field, Inherited = false)]
	public sealed class TypeLibVarAttribute : Attribute
	{
		// Token: 0x06005505 RID: 21765 RVA: 0x0012888F File Offset: 0x00126A8F
		public TypeLibVarAttribute(TypeLibVarFlags flags)
		{
			this._val = flags;
		}

		// Token: 0x06005506 RID: 21766 RVA: 0x0012888F File Offset: 0x00126A8F
		public TypeLibVarAttribute(short flags)
		{
			this._val = (TypeLibVarFlags)flags;
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06005507 RID: 21767 RVA: 0x0012889E File Offset: 0x00126A9E
		public TypeLibVarFlags Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002C3D RID: 11325
		internal TypeLibVarFlags _val;
	}
}
