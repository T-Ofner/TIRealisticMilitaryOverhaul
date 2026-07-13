using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008BA RID: 2234
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	public sealed class TypeLibTypeAttribute : Attribute
	{
		// Token: 0x060054FF RID: 21759 RVA: 0x00128861 File Offset: 0x00126A61
		public TypeLibTypeAttribute(TypeLibTypeFlags flags)
		{
			this._val = flags;
		}

		// Token: 0x06005500 RID: 21760 RVA: 0x00128861 File Offset: 0x00126A61
		public TypeLibTypeAttribute(short flags)
		{
			this._val = (TypeLibTypeFlags)flags;
		}

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06005501 RID: 21761 RVA: 0x00128870 File Offset: 0x00126A70
		public TypeLibTypeFlags Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002C3B RID: 11323
		internal TypeLibTypeFlags _val;
	}
}
