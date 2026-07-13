using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000122 RID: 290
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class LoaderOptimizationAttribute : Attribute
	{
		// Token: 0x06000A2F RID: 2607 RVA: 0x00032529 File Offset: 0x00030729
		public LoaderOptimizationAttribute(byte value)
		{
			this._val = value;
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00032538 File Offset: 0x00030738
		public LoaderOptimizationAttribute(LoaderOptimization value)
		{
			this._val = (byte)value;
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x00032548 File Offset: 0x00030748
		public LoaderOptimization Value
		{
			get
			{
				return (LoaderOptimization)this._val;
			}
		}

		// Token: 0x04000796 RID: 1942
		internal byte _val;
	}
}
