using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000622 RID: 1570
	public class TechCompleted : GameEvent
	{
		// Token: 0x0600281A RID: 10266 RVA: 0x000D9199 File Offset: 0x000D7399
		public TechCompleted(TIFactionState winningCouncil, TITechTemplate completedTechTemplate)
		{
			this.winningCouncil = winningCouncil;
			this.completedTechTemplate = completedTechTemplate;
		}

		// Token: 0x04001DF0 RID: 7664
		public TIFactionState winningCouncil;

		// Token: 0x04001DF1 RID: 7665
		public TITechTemplate completedTechTemplate;
	}
}
