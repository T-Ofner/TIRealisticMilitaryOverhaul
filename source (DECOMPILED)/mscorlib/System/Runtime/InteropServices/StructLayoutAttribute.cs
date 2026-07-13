using System;
using System.Reflection;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008C8 RID: 2248
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
	[ComVisible(true)]
	public sealed class StructLayoutAttribute : Attribute
	{
		// Token: 0x06005520 RID: 21792 RVA: 0x00128B14 File Offset: 0x00126D14
		[SecurityCritical]
		internal static StructLayoutAttribute GetCustomAttribute(RuntimeType type)
		{
			if (!StructLayoutAttribute.IsDefined(type))
			{
				return null;
			}
			int num = 0;
			int num2 = 0;
			LayoutKind layoutKind = LayoutKind.Auto;
			TypeAttributes typeAttributes = type.Attributes & TypeAttributes.LayoutMask;
			if (typeAttributes != TypeAttributes.NotPublic)
			{
				if (typeAttributes != TypeAttributes.SequentialLayout)
				{
					if (typeAttributes == TypeAttributes.ExplicitLayout)
					{
						layoutKind = LayoutKind.Explicit;
					}
				}
				else
				{
					layoutKind = LayoutKind.Sequential;
				}
			}
			else
			{
				layoutKind = LayoutKind.Auto;
			}
			CharSet charSet = CharSet.None;
			typeAttributes = type.Attributes & TypeAttributes.StringFormatMask;
			if (typeAttributes != TypeAttributes.NotPublic)
			{
				if (typeAttributes != TypeAttributes.UnicodeClass)
				{
					if (typeAttributes == TypeAttributes.AutoClass)
					{
						charSet = CharSet.Auto;
					}
				}
				else
				{
					charSet = CharSet.Unicode;
				}
			}
			else
			{
				charSet = CharSet.Ansi;
			}
			type.GetPacking(out num, out num2);
			if (num == 0)
			{
				num = 8;
			}
			return new StructLayoutAttribute(layoutKind, num, num2, charSet);
		}

		// Token: 0x06005521 RID: 21793 RVA: 0x00128B9F File Offset: 0x00126D9F
		internal static bool IsDefined(RuntimeType type)
		{
			return !type.IsInterface && !type.HasElementType && !type.IsGenericParameter;
		}

		// Token: 0x06005522 RID: 21794 RVA: 0x00128BBC File Offset: 0x00126DBC
		internal StructLayoutAttribute(LayoutKind layoutKind, int pack, int size, CharSet charSet)
		{
			this._val = layoutKind;
			this.Pack = pack;
			this.Size = size;
			this.CharSet = charSet;
		}

		// Token: 0x06005523 RID: 21795 RVA: 0x00128BE1 File Offset: 0x00126DE1
		public StructLayoutAttribute(LayoutKind layoutKind)
		{
			this._val = layoutKind;
		}

		// Token: 0x06005524 RID: 21796 RVA: 0x00128BE1 File Offset: 0x00126DE1
		public StructLayoutAttribute(short layoutKind)
		{
			this._val = (LayoutKind)layoutKind;
		}

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06005525 RID: 21797 RVA: 0x00128BF0 File Offset: 0x00126DF0
		public LayoutKind Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002CA5 RID: 11429
		private const int DEFAULT_PACKING_SIZE = 8;

		// Token: 0x04002CA6 RID: 11430
		internal LayoutKind _val;

		// Token: 0x04002CA7 RID: 11431
		public int Pack;

		// Token: 0x04002CA8 RID: 11432
		public int Size;

		// Token: 0x04002CA9 RID: 11433
		public CharSet CharSet;
	}
}
