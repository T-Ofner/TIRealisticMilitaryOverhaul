using System;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x0200094B RID: 2379
	public class StratTechSelector : ITechSelectionStrategy
	{
		// Token: 0x06005A7C RID: 23164 RVA: 0x002B165F File Offset: 0x002AF85F
		public TITechTemplate SelectTech(TIFactionState faction)
		{
			return AIEvaluators.SelectTech(faction, TIGlobalResearchState.AvailableTechs(), true);
		}
	}
}
