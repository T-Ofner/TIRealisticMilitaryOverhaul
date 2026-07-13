using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000A9 RID: 169
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public sealed class ContractAnnotationAttribute : Attribute
	{
		// Token: 0x060002DF RID: 735 RVA: 0x00005671 File Offset: 0x00003871
		public ContractAnnotationAttribute([NotNull] string contract)
			: this(contract, false)
		{
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000567D File Offset: 0x0000387D
		public ContractAnnotationAttribute([NotNull] string contract, bool forceFullStates)
		{
			this.Contract = contract;
			this.ForceFullStates = forceFullStates;
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x00005695 File Offset: 0x00003895
		[NotNull]
		public string Contract { get; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000569D File Offset: 0x0000389D
		public bool ForceFullStates { get; }
	}
}
