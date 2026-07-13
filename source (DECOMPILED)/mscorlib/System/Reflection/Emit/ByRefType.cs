using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200034F RID: 847
	[StructLayout(LayoutKind.Sequential)]
	internal class ByRefType : SymbolType
	{
		// Token: 0x060025B2 RID: 9650 RVA: 0x00088011 File Offset: 0x00086211
		internal ByRefType(Type elementType)
			: base(elementType)
		{
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x0008801A File Offset: 0x0008621A
		internal override Type InternalResolve()
		{
			return this.m_baseType.InternalResolve().MakeByRefType();
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x00003B29 File Offset: 0x00001D29
		protected override bool IsByRefImpl()
		{
			return true;
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x0008802C File Offset: 0x0008622C
		internal override string FormatName(string elementName)
		{
			if (elementName == null)
			{
				return null;
			}
			return elementName + "&";
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x0008803E File Offset: 0x0008623E
		public override Type MakeArrayType()
		{
			throw new ArgumentException("Cannot create an array type of a byref type");
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x0008803E File Offset: 0x0008623E
		public override Type MakeArrayType(int rank)
		{
			throw new ArgumentException("Cannot create an array type of a byref type");
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x0008804A File Offset: 0x0008624A
		public override Type MakeByRefType()
		{
			throw new ArgumentException("Cannot create a byref type of an already byref type");
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x00088056 File Offset: 0x00086256
		public override Type MakePointerType()
		{
			throw new ArgumentException("Cannot create a pointer type of a byref type");
		}
	}
}
