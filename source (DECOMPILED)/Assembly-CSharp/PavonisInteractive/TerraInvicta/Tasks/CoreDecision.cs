using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000931 RID: 2353
	internal class CoreDecision : ArchetypeDecision
	{
		// Token: 0x06005A00 RID: 23040 RVA: 0x002A6D5C File Offset: 0x002A4F5C
		public CoreDecision()
			: base(ArchetypeDecision.HabModuleArchetype.Core, false)
		{
		}

		// Token: 0x06005A01 RID: 23041 RVA: 0x002A6D68 File Offset: 0x002A4F68
		public override IEnumerable<TIHabModuleTemplate> Decide(TIFactionState faction, TIGameState location, HabSchematicOrder order)
		{
			IEnumerable<TIHabModuleTemplate> enumerable = from x in base.Decide(faction, location, order)
				where !x.automated
				select x;
			if (!enumerable.Any<TIHabModuleTemplate>())
			{
				return HabSchematicDecision.Nothing;
			}
			TIHabModuleTemplate tihabModuleTemplate = enumerable.MaxBy<TIHabModuleTemplate, int>((TIHabModuleTemplate x) => x.tier);
			return HabSchematicDecision.Nothing.Append(tihabModuleTemplate);
		}
	}
}
