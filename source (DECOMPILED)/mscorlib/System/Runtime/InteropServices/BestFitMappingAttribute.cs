using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008D1 RID: 2257
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	public sealed class BestFitMappingAttribute : Attribute
	{
		// Token: 0x0600553E RID: 21822 RVA: 0x00128D44 File Offset: 0x00126F44
		public BestFitMappingAttribute(bool BestFitMapping)
		{
			this._bestFitMapping = BestFitMapping;
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x0600553F RID: 21823 RVA: 0x00128D53 File Offset: 0x00126F53
		public bool BestFitMapping
		{
			get
			{
				return this._bestFitMapping;
			}
		}

		// Token: 0x04002CB8 RID: 11448
		internal bool _bestFitMapping;

		// Token: 0x04002CB9 RID: 11449
		public bool ThrowOnUnmappableChar;
	}
}
