using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000776 RID: 1910
	public struct FinishedTechData
	{
		// Token: 0x06003B6F RID: 15215 RVA: 0x00165CD6 File Offset: 0x00163ED6
		public FinishedTechData(int slot, TIFactionState winningCouncil)
		{
			this.slot = slot;
			this.winningCouncil = winningCouncil;
		}

		// Token: 0x04002568 RID: 9576
		public int slot;

		// Token: 0x04002569 RID: 9577
		public TIFactionState winningCouncil;
	}
}
