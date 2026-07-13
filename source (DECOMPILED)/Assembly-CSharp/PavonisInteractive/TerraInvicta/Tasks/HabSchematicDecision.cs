using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000934 RID: 2356
	public abstract class HabSchematicDecision
	{
		// Token: 0x06005A12 RID: 23058
		public abstract IEnumerable<TIHabModuleTemplate> Decide(TIFactionState faction, TIGameState location, HabSchematicOrder order);

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06005A13 RID: 23059 RVA: 0x002A7CC5 File Offset: 0x002A5EC5
		protected static IEnumerable<TIHabModuleTemplate> Nothing
		{
			get
			{
				return Enumerable.Empty<TIHabModuleTemplate>();
			}
		}

		// Token: 0x06005A14 RID: 23060 RVA: 0x002A7CCC File Offset: 0x002A5ECC
		protected static bool IsValidModule(TIFactionState faction, TIGameState location, TIHabModuleTemplate moduleTemplate, HabSchematicOrder order)
		{
			return moduleTemplate != null && TIHabState.IsModuleAllowedForHab(faction, location, moduleTemplate, order, false) && (!moduleTemplate.onePerHab || !order.Any<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.SharesUpgradePath(moduleTemplate)));
		}

		// Token: 0x06005A15 RID: 23061 RVA: 0x002A7D28 File Offset: 0x002A5F28
		protected static IEnumerable<TIHabModuleTemplate> InvalidModulesRemoved(TIFactionState faction, TIGameState location, IEnumerable<TIHabModuleTemplate> moduleTemplates, HabSchematicOrder order)
		{
			return moduleTemplates.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => HabSchematicDecision.IsValidModule(faction, location, x, order));
		}
	}
}
