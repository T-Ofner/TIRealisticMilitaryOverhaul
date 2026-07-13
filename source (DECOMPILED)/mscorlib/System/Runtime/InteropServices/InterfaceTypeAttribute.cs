using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008A8 RID: 2216
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Interface, Inherited = false)]
	public sealed class InterfaceTypeAttribute : Attribute
	{
		// Token: 0x060054E1 RID: 21729 RVA: 0x0012868A File Offset: 0x0012688A
		public InterfaceTypeAttribute(ComInterfaceType interfaceType)
		{
			this._val = interfaceType;
		}

		// Token: 0x060054E2 RID: 21730 RVA: 0x0012868A File Offset: 0x0012688A
		public InterfaceTypeAttribute(short interfaceType)
		{
			this._val = (ComInterfaceType)interfaceType;
		}

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x060054E3 RID: 21731 RVA: 0x00128699 File Offset: 0x00126899
		public ComInterfaceType Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002BFE RID: 11262
		internal ComInterfaceType _val;
	}
}
