using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000350 RID: 848
	[StructLayout(LayoutKind.Sequential)]
	internal class PointerType : SymbolType
	{
		// Token: 0x060025BA RID: 9658 RVA: 0x00088011 File Offset: 0x00086211
		internal PointerType(Type elementType)
			: base(elementType)
		{
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x00088062 File Offset: 0x00086262
		internal override Type InternalResolve()
		{
			return this.m_baseType.InternalResolve().MakePointerType();
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x00003B29 File Offset: 0x00001D29
		protected override bool IsPointerImpl()
		{
			return true;
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x00088074 File Offset: 0x00086274
		internal override string FormatName(string elementName)
		{
			if (elementName == null)
			{
				return null;
			}
			return elementName + "*";
		}
	}
}
