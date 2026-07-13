using System;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x0200094A RID: 2378
	public class StratProjectSelector : IProjectSelectionStrategy
	{
		// Token: 0x06005A79 RID: 23161 RVA: 0x002B1646 File Offset: 0x002AF846
		public TIProjectTemplate SelectProject(TIFactionState faction, int slot = -1)
		{
			return AIEvaluators.SelectProject(faction, slot);
		}

		// Token: 0x06005A7A RID: 23162 RVA: 0x002B164F File Offset: 0x002AF84F
		public int SelectSlotForProject(TIFactionState faction)
		{
			return faction.BestAvailableEmptySlot();
		}
	}
}
