using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200088C RID: 2188
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class MethodImplAttribute : Attribute
	{
		// Token: 0x0600546B RID: 21611 RVA: 0x001279A8 File Offset: 0x00125BA8
		internal MethodImplAttribute(MethodImplAttributes methodImplAttributes)
		{
			MethodImplOptions methodImplOptions = MethodImplOptions.Unmanaged | MethodImplOptions.ForwardRef | MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall | MethodImplOptions.Synchronized | MethodImplOptions.NoInlining | MethodImplOptions.AggressiveInlining | MethodImplOptions.NoOptimization;
			this._val = (MethodImplOptions)(methodImplAttributes & (MethodImplAttributes)methodImplOptions);
		}

		// Token: 0x0600546C RID: 21612 RVA: 0x001279CA File Offset: 0x00125BCA
		public MethodImplAttribute(MethodImplOptions methodImplOptions)
		{
			this._val = methodImplOptions;
		}

		// Token: 0x0600546D RID: 21613 RVA: 0x001279CA File Offset: 0x00125BCA
		public MethodImplAttribute(short value)
		{
			this._val = (MethodImplOptions)value;
		}

		// Token: 0x0600546E RID: 21614 RVA: 0x00002180 File Offset: 0x00000380
		public MethodImplAttribute()
		{
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x0600546F RID: 21615 RVA: 0x001279D9 File Offset: 0x00125BD9
		public MethodImplOptions Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002BD4 RID: 11220
		internal MethodImplOptions _val;

		// Token: 0x04002BD5 RID: 11221
		public MethodCodeType MethodCodeType;
	}
}
