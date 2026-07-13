using System;

namespace System.Runtime.ConstrainedExecution
{
	// Token: 0x02000830 RID: 2096
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Interface, Inherited = false)]
	public sealed class ReliabilityContractAttribute : Attribute
	{
		// Token: 0x0600538E RID: 21390 RVA: 0x00125CC0 File Offset: 0x00123EC0
		public ReliabilityContractAttribute(Consistency consistencyGuarantee, Cer cer)
		{
			this._consistency = consistencyGuarantee;
			this._cer = cer;
		}

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x0600538F RID: 21391 RVA: 0x00125CD6 File Offset: 0x00123ED6
		public Consistency ConsistencyGuarantee
		{
			get
			{
				return this._consistency;
			}
		}

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06005390 RID: 21392 RVA: 0x00125CDE File Offset: 0x00123EDE
		public Cer Cer
		{
			get
			{
				return this._cer;
			}
		}

		// Token: 0x04002B76 RID: 11126
		private Consistency _consistency;

		// Token: 0x04002B77 RID: 11127
		private Cer _cer;
	}
}
