using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x0200093B RID: 2363
	internal class WildCardDecision : ScoreDecisionBase
	{
		// Token: 0x06005A39 RID: 23097 RVA: 0x002A8887 File Offset: 0x002A6A87
		public override IEnumerable<TIHabModuleTemplate> GetChoices(TIFactionState faction, TIGameState location, HabSchematicOrder order)
		{
			return TemplateManager.HabModuleTemplates.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => !x.coreModule && !x.powerSource && !x.mine && !x.IsFarm);
		}
	}
}
