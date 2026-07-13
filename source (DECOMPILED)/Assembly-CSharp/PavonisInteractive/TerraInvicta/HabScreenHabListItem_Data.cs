using System;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000863 RID: 2147
	public class HabScreenHabListItem_Data
	{
		// Token: 0x06004F94 RID: 20372 RVA: 0x00224A4C File Offset: 0x00222C4C
		public void SetData(TIHabState habState)
		{
			this.habState = habState;
			this.MCSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.MissionControl, false, false);
			this.WaterSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.Water, false, false);
			this.VolatilesSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.Volatiles, false, false);
			this.MetalsSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.Metals, false, false);
			this.NobleMetalsSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.NobleMetals, false, false);
			this.FissilesSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.Fissiles, false, false);
			this.AntimatterSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.Antimatter, false, false);
			this.ExoticsSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.Exotics, false, false);
			this.ResupplySortValue = habState.AllowsResupply(habState.coreFaction, false, false);
			this.ShipyardSortValue = habState.AllowsShipConstruction(habState.coreFaction, false, false);
			this.ConstructionSortValue = habState.AllModules().Any<TIHabModuleState>((TIHabModuleState x) => x.underConstruction);
			this.TierSortValue = habState.tier;
			this.PopulationSortValue = habState.crew;
			this.PowerSortValue = habState.FunctionalModules().Any<TIHabModuleState>((TIHabModuleState x) => !x.powered);
			this.ModuleConstructionSortValue = habState.GetModuleConstructionTimeModifier(false, null) < 1f;
			this.MoneySortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.Money, false, false);
			this.InfluenceSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.Influence, false, false);
			this.OpsSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.Operations, false, false);
			this.ResearchSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.Research, false, false);
			this.ProjectsSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.Projects, false, false);
			this.BoostSortValue = habState.GetNetCurrentMonthlyIncome(habState.coreFaction, FactionResource.Boost, false, false);
		}

		// Token: 0x040032F8 RID: 13048
		public bool showInList;

		// Token: 0x040032F9 RID: 13049
		public TIHabState habState;

		// Token: 0x040032FA RID: 13050
		public HabitatsScreenController controller;

		// Token: 0x040032FB RID: 13051
		public IHabitatsPreviewer previewer;

		// Token: 0x040032FC RID: 13052
		public float MCSortValue;

		// Token: 0x040032FD RID: 13053
		public float WaterSortValue;

		// Token: 0x040032FE RID: 13054
		public float VolatilesSortValue;

		// Token: 0x040032FF RID: 13055
		public float MetalsSortValue;

		// Token: 0x04003300 RID: 13056
		public float NobleMetalsSortValue;

		// Token: 0x04003301 RID: 13057
		public float FissilesSortValue;

		// Token: 0x04003302 RID: 13058
		public float AntimatterSortValue;

		// Token: 0x04003303 RID: 13059
		public float ExoticsSortValue;

		// Token: 0x04003304 RID: 13060
		public bool ResupplySortValue;

		// Token: 0x04003305 RID: 13061
		public bool ShipyardSortValue;

		// Token: 0x04003306 RID: 13062
		public bool ConstructionSortValue;

		// Token: 0x04003307 RID: 13063
		public int TierSortValue;

		// Token: 0x04003308 RID: 13064
		public int PopulationSortValue;

		// Token: 0x04003309 RID: 13065
		public bool PowerSortValue;

		// Token: 0x0400330A RID: 13066
		public bool ModuleConstructionSortValue;

		// Token: 0x0400330B RID: 13067
		public float MoneySortValue;

		// Token: 0x0400330C RID: 13068
		public float InfluenceSortValue;

		// Token: 0x0400330D RID: 13069
		public float OpsSortValue;

		// Token: 0x0400330E RID: 13070
		public float ResearchSortValue;

		// Token: 0x0400330F RID: 13071
		public float ProjectsSortValue;

		// Token: 0x04003310 RID: 13072
		public float BoostSortValue;
	}
}
