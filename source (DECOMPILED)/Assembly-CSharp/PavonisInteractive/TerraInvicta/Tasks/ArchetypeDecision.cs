using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x0200092F RID: 2351
	public class ArchetypeDecision : HabSchematicDecision
	{
		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x060059F1 RID: 23025 RVA: 0x002A667B File Offset: 0x002A487B
		public static IEnumerable<ArchetypeDecision.HabModuleArchetype> Archetypes
		{
			get
			{
				return (ArchetypeDecision.HabModuleArchetype[])Enum.GetValues(typeof(ArchetypeDecision.HabModuleArchetype));
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x060059F2 RID: 23026 RVA: 0x002A6691 File Offset: 0x002A4891
		// (set) Token: 0x060059F3 RID: 23027 RVA: 0x002A6699 File Offset: 0x002A4899
		public ArchetypeDecision.HabModuleArchetype Archetype { get; private set; }

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x060059F4 RID: 23028 RVA: 0x002A66A2 File Offset: 0x002A48A2
		// (set) Token: 0x060059F5 RID: 23029 RVA: 0x002A66AA File Offset: 0x002A48AA
		public bool ReturnAllMatches { get; private set; }

		// Token: 0x060059F6 RID: 23030 RVA: 0x002A66B3 File Offset: 0x002A48B3
		public ArchetypeDecision(ArchetypeDecision.HabModuleArchetype archetype, bool returnAllMatches = false)
		{
			this.Archetype = archetype;
			this.ReturnAllMatches = returnAllMatches;
		}

		// Token: 0x060059F7 RID: 23031 RVA: 0x002A66C9 File Offset: 0x002A48C9
		public ArchetypeDecision()
		{
		}

		// Token: 0x060059F8 RID: 23032 RVA: 0x002A66D4 File Offset: 0x002A48D4
		public override IEnumerable<TIHabModuleTemplate> Decide(TIFactionState faction, TIGameState location, HabSchematicOrder order)
		{
			List<TIHabModuleTemplate> list = (from x in ArchetypeDecision.GetTemplatesWithinArchetype(this.Archetype)
				where x.EverAllowedForFaction(faction)
				where x.AllowedLocation(location, location.isHabState ? location.ref_hab : null)
				where HabSchematicDecision.IsValidModule(faction, location, x, order)
				select x).ToList<TIHabModuleTemplate>();
			if (this.ReturnAllMatches || list.Count == 0)
			{
				return list;
			}
			return HabSchematicDecision.Nothing.Append(list.First<TIHabModuleTemplate>());
		}

		// Token: 0x060059F9 RID: 23033 RVA: 0x002A6764 File Offset: 0x002A4964
		public static IEnumerable<TIHabModuleTemplate> GetTemplatesWithinArchetype(ArchetypeDecision.HabModuleArchetype archetype)
		{
			List<TIHabModuleTemplate> list;
			if (ArchetypeDecision.templatesByArchetype.TryGetValue(archetype, out list))
			{
				return list;
			}
			IOrderedEnumerable<TIHabModuleTemplate> orderedEnumerable = TemplateManager.HabModuleTemplates.OrderBy<TIHabModuleTemplate, float>((TIHabModuleTemplate x) => TIUtilities.RandomFloatValue());
			Func<TIHabModuleTemplate, float> func = (TIHabModuleTemplate x) => 0f;
			FactionResource archetypeResource = FactionResource.None;
			switch (archetype)
			{
			case ArchetypeDecision.HabModuleArchetype.Core:
				list = orderedEnumerable.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.coreModule).ToList<TIHabModuleTemplate>();
				func = (TIHabModuleTemplate x) => (float)x.tier;
				break;
			case ArchetypeDecision.HabModuleArchetype.Power:
				list = orderedEnumerable.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.powerSource).ToList<TIHabModuleTemplate>();
				func = (TIHabModuleTemplate x) => (float)x.power;
				break;
			case ArchetypeDecision.HabModuleArchetype.Research:
				archetypeResource = FactionResource.Research;
				break;
			case ArchetypeDecision.HabModuleArchetype.ResearchCategory:
				list = orderedEnumerable.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.techBonuses.Sum<TechBonus>((TechBonus x) => x.bonus) > 0f).ToList<TIHabModuleTemplate>();
				func = (TIHabModuleTemplate x) => x.techBonuses.Sum<TechBonus>((TechBonus x) => x.bonus);
				break;
			case ArchetypeDecision.HabModuleArchetype.Projects:
				archetypeResource = FactionResource.Projects;
				break;
			case ArchetypeDecision.HabModuleArchetype.MissionControl:
				archetypeResource = FactionResource.MissionControl;
				break;
			case ArchetypeDecision.HabModuleArchetype.Influence:
				archetypeResource = FactionResource.Influence;
				break;
			case ArchetypeDecision.HabModuleArchetype.Money:
				archetypeResource = FactionResource.Money;
				break;
			case ArchetypeDecision.HabModuleArchetype.Operations:
				archetypeResource = FactionResource.Operations;
				break;
			case ArchetypeDecision.HabModuleArchetype.Antimatter:
				archetypeResource = FactionResource.Antimatter;
				break;
			case ArchetypeDecision.HabModuleArchetype.Mining:
				list = orderedEnumerable.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.mine).ToList<TIHabModuleTemplate>();
				func = (TIHabModuleTemplate x) => x.miningModifier;
				break;
			case ArchetypeDecision.HabModuleArchetype.Farming:
				list = orderedEnumerable.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.IsFarm).ToList<TIHabModuleTemplate>();
				func = (TIHabModuleTemplate x) => x.FarmValue;
				break;
			case ArchetypeDecision.HabModuleArchetype.Shipbuilding:
				list = orderedEnumerable.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.allowsShipConstruction).ToList<TIHabModuleTemplate>();
				func = (TIHabModuleTemplate x) => (float)x.tier;
				break;
			case ArchetypeDecision.HabModuleArchetype.Defense:
				list = orderedEnumerable.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.spaceCombatModule).ToList<TIHabModuleTemplate>();
				func = (TIHabModuleTemplate x) => x.specialRulesValue;
				break;
			case ArchetypeDecision.HabModuleArchetype.Marines:
				list = orderedEnumerable.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.specialRules.Contains(HabModuleSpecialRule.DropTroops)).ToList<TIHabModuleTemplate>();
				func = (TIHabModuleTemplate x) => (float)x.crew;
				break;
			case ArchetypeDecision.HabModuleArchetype.Construction:
				list = orderedEnumerable.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.EnablesLocalFounding).ToList<TIHabModuleTemplate>();
				func = (TIHabModuleTemplate x) => 1f / x.buildTime_Days;
				break;
			case ArchetypeDecision.HabModuleArchetype.LEO:
				list = orderedEnumerable.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.HasLEOBonus()).ToList<TIHabModuleTemplate>();
				func = (TIHabModuleTemplate x) => (float)x.tier;
				break;
			default:
				return Enumerable.Empty<TIHabModuleTemplate>();
			}
			if (archetypeResource != FactionResource.None)
			{
				list = orderedEnumerable.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.DailyResourceIncome(archetypeResource, null, null) > 0f).ToList<TIHabModuleTemplate>();
				func = (TIHabModuleTemplate x) => x.DailyResourceIncome(archetypeResource, null, null);
			}
			if (archetypeResource == FactionResource.Research)
			{
				list = list.Union<TIHabModuleTemplate>(ArchetypeDecision.GetTemplatesWithinArchetype(ArchetypeDecision.HabModuleArchetype.Projects)).Union<TIHabModuleTemplate>(ArchetypeDecision.GetTemplatesWithinArchetype(ArchetypeDecision.HabModuleArchetype.ResearchCategory)).ToList<TIHabModuleTemplate>();
			}
			list = list.OrderByDescending<TIHabModuleTemplate, float>(func).ToList<TIHabModuleTemplate>();
			ArchetypeDecision.templatesByArchetype[archetype] = list;
			return list;
		}

		// Token: 0x060059FA RID: 23034 RVA: 0x002A6C0C File Offset: 0x002A4E0C
		public static void ClearTemplates()
		{
			ArchetypeDecision.templatesByArchetype.Clear();
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x060059FB RID: 23035 RVA: 0x002A6C18 File Offset: 0x002A4E18
		public static TIHabModuleTemplate HumanOutpostCore
		{
			get
			{
				return ArchetypeDecision.GetTemplatesWithinArchetype(ArchetypeDecision.HabModuleArchetype.Core).FirstOrDefault<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.habType == HabType.Base && !x.alienModule && !x.automated && x.tier == 1);
			}
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x060059FC RID: 23036 RVA: 0x002A6C44 File Offset: 0x002A4E44
		public static TIHabModuleTemplate HumanOutpostMine
		{
			get
			{
				return ArchetypeDecision.GetTemplatesWithinArchetype(ArchetypeDecision.HabModuleArchetype.Mining).FirstOrDefault<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.habType == HabType.Base && !x.alienModule && !x.automated && x.tier == 1);
			}
		}

		// Token: 0x040040AD RID: 16557
		private static Dictionary<ArchetypeDecision.HabModuleArchetype, List<TIHabModuleTemplate>> templatesByArchetype = new Dictionary<ArchetypeDecision.HabModuleArchetype, List<TIHabModuleTemplate>>();

		// Token: 0x02001293 RID: 4755
		public enum HabModuleArchetype
		{
			// Token: 0x04006B7D RID: 27517
			None,
			// Token: 0x04006B7E RID: 27518
			Core,
			// Token: 0x04006B7F RID: 27519
			Power,
			// Token: 0x04006B80 RID: 27520
			Research,
			// Token: 0x04006B81 RID: 27521
			ResearchCategory,
			// Token: 0x04006B82 RID: 27522
			Projects,
			// Token: 0x04006B83 RID: 27523
			MissionControl,
			// Token: 0x04006B84 RID: 27524
			Influence,
			// Token: 0x04006B85 RID: 27525
			Money,
			// Token: 0x04006B86 RID: 27526
			Operations,
			// Token: 0x04006B87 RID: 27527
			Antimatter,
			// Token: 0x04006B88 RID: 27528
			Mining,
			// Token: 0x04006B89 RID: 27529
			Farming,
			// Token: 0x04006B8A RID: 27530
			Shipbuilding,
			// Token: 0x04006B8B RID: 27531
			Defense,
			// Token: 0x04006B8C RID: 27532
			Marines,
			// Token: 0x04006B8D RID: 27533
			Construction,
			// Token: 0x04006B8E RID: 27534
			LEO
		}
	}
}
