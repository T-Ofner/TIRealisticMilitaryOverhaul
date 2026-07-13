using System;
using System.Reflection;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008C9 RID: 2249
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Field, Inherited = false)]
	public sealed class FieldOffsetAttribute : Attribute
	{
		// Token: 0x06005526 RID: 21798 RVA: 0x00128BF8 File Offset: 0x00126DF8
		[SecurityCritical]
		internal static Attribute GetCustomAttribute(RuntimeFieldInfo field)
		{
			int fieldOffset;
			if (field.DeclaringType != null && (fieldOffset = field.GetFieldOffset()) >= 0)
			{
				return new FieldOffsetAttribute(fieldOffset);
			}
			return null;
		}

		// Token: 0x06005527 RID: 21799 RVA: 0x00128C26 File Offset: 0x00126E26
		[SecurityCritical]
		internal static bool IsDefined(RuntimeFieldInfo field)
		{
			return FieldOffsetAttribute.GetCustomAttribute(field) != null;
		}

		// Token: 0x06005528 RID: 21800 RVA: 0x00128C31 File Offset: 0x00126E31
		public FieldOffsetAttribute(int offset)
		{
			this._val = offset;
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06005529 RID: 21801 RVA: 0x00128C40 File Offset: 0x00126E40
		public int Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002CAA RID: 11434
		internal int _val;
	}
}
