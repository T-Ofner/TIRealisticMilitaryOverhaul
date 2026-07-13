using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000920 RID: 2336
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, Inherited = false)]
	[ComVisible(true)]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class MarshalAsAttribute : Attribute
	{
		// Token: 0x060056D9 RID: 22233 RVA: 0x0012ABC1 File Offset: 0x00128DC1
		public MarshalAsAttribute(short unmanagedType)
		{
			this.utype = (UnmanagedType)unmanagedType;
		}

		// Token: 0x060056DA RID: 22234 RVA: 0x0012ABC1 File Offset: 0x00128DC1
		public MarshalAsAttribute(UnmanagedType unmanagedType)
		{
			this.utype = unmanagedType;
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x060056DB RID: 22235 RVA: 0x0012ABD0 File Offset: 0x00128DD0
		public UnmanagedType Value
		{
			get
			{
				return this.utype;
			}
		}

		// Token: 0x060056DC RID: 22236 RVA: 0x0012ABD8 File Offset: 0x00128DD8
		internal MarshalAsAttribute Copy()
		{
			return (MarshalAsAttribute)base.MemberwiseClone();
		}

		// Token: 0x04002DB4 RID: 11700
		public string MarshalCookie;

		// Token: 0x04002DB5 RID: 11701
		[ComVisible(true)]
		public string MarshalType;

		// Token: 0x04002DB6 RID: 11702
		[ComVisible(true)]
		public Type MarshalTypeRef;

		// Token: 0x04002DB7 RID: 11703
		public Type SafeArrayUserDefinedSubType;

		// Token: 0x04002DB8 RID: 11704
		private UnmanagedType utype;

		// Token: 0x04002DB9 RID: 11705
		public UnmanagedType ArraySubType;

		// Token: 0x04002DBA RID: 11706
		public VarEnum SafeArraySubType;

		// Token: 0x04002DBB RID: 11707
		public int SizeConst;

		// Token: 0x04002DBC RID: 11708
		public int IidParameterIndex;

		// Token: 0x04002DBD RID: 11709
		public short SizeParamIndex;
	}
}
