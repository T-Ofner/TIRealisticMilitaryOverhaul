using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008AB RID: 2219
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class, Inherited = false)]
	[ComVisible(true)]
	public sealed class ClassInterfaceAttribute : Attribute
	{
		// Token: 0x060054E6 RID: 21734 RVA: 0x001286B8 File Offset: 0x001268B8
		public ClassInterfaceAttribute(ClassInterfaceType classInterfaceType)
		{
			this._val = classInterfaceType;
		}

		// Token: 0x060054E7 RID: 21735 RVA: 0x001286B8 File Offset: 0x001268B8
		public ClassInterfaceAttribute(short classInterfaceType)
		{
			this._val = (ClassInterfaceType)classInterfaceType;
		}

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x060054E8 RID: 21736 RVA: 0x001286C7 File Offset: 0x001268C7
		public ClassInterfaceType Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002C04 RID: 11268
		internal ClassInterfaceType _val;
	}
}
