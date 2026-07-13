using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000937 RID: 2359
	internal class PackingDecision : WildCardDecision
	{
		// Token: 0x06005A23 RID: 23075 RVA: 0x002A81A4 File Offset: 0x002A63A4
		public override IEnumerable<TIHabModuleTemplate> GetChoices(TIFactionState faction, TIGameState location, HabSchematicOrder order)
		{
			Func<TIHabModuleTemplate, int> <>9__2;
			Func<int> func = delegate
			{
				IEnumerable<TIHabModuleTemplate> order2 = order;
				Func<TIHabModuleTemplate, int> func2;
				if ((func2 = <>9__2) == null)
				{
					func2 = (<>9__2 = (TIHabModuleTemplate moduleTemplate) => moduleTemplate.ProspectivePower(location, faction));
				}
				return order2.Sum<TIHabModuleTemplate>(func2);
			};
			int excessPower = func();
			return from x in base.GetChoices(faction, location, order)
				where -x.power <= excessPower
				select x;
		}

		// Token: 0x06005A24 RID: 23076 RVA: 0x002A8210 File Offset: 0x002A6410
		public override IEnumerable<TIHabModuleTemplate> Decide(TIFactionState faction, TIGameState location, HabSchematicOrder order)
		{
			IEnumerable<TIHabModuleTemplate> enumerable = base.Decide(faction, location, order);
			if (enumerable.Any<TIHabModuleTemplate>())
			{
				return enumerable;
			}
			TIHabModuleTemplate bestPowerModuleTemplate = PowerDecision.GetBestPowerModuleTemplate(faction, location, order);
			if (bestPowerModuleTemplate == null)
			{
				return HabSchematicDecision.Nothing;
			}
			return HabSchematicDecision.Nothing.Append(bestPowerModuleTemplate);
		}
	}
}
