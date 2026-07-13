using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000930 RID: 2352
	internal class ConstructionDecision : ArchetypeDecision
	{
		// Token: 0x060059FE RID: 23038 RVA: 0x002A6C7D File Offset: 0x002A4E7D
		public ConstructionDecision()
			: base(ArchetypeDecision.HabModuleArchetype.Construction, true)
		{
		}

		// Token: 0x060059FF RID: 23039 RVA: 0x002A6C88 File Offset: 0x002A4E88
		public override IEnumerable<TIHabModuleTemplate> Decide(TIFactionState faction, TIGameState location, HabSchematicOrder order)
		{
			if (order.Any<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.EnablesLocalFounding))
			{
				return HabSchematicDecision.Nothing;
			}
			if (location.ref_system.habsInSystem.Where<TIHabState>((TIHabState x) => x.faction == faction).Any<TIHabState>(delegate(TIHabState x)
			{
				if (x != location)
				{
					return x.OkayModules().Any<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.EnablesLocalFounding);
				}
				return false;
			}))
			{
				return HabSchematicDecision.Nothing;
			}
			TIHabModuleTemplate tihabModuleTemplate = base.Decide(faction, location, order).MinBy<TIHabModuleTemplate, int>((TIHabModuleTemplate x) => x.tier);
			if (tihabModuleTemplate == null)
			{
				return HabSchematicDecision.Nothing;
			}
			return HabSchematicDecision.Nothing.Append(tihabModuleTemplate);
		}
	}
}
