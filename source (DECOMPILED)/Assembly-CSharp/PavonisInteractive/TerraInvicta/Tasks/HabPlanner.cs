using System;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x0200092E RID: 2350
	public abstract class HabPlanner
	{
		// Token: 0x060059EA RID: 23018 RVA: 0x002A6628 File Offset: 0x002A4828
		public static HabPlanner GetPlanner(TIFactionState faction)
		{
			if (faction.IsAlienFaction)
			{
				return HabPlanner.AlienHabPlanner;
			}
			return HabPlanner.HumanHabPlanner;
		}

		// Token: 0x060059EB RID: 23019 RVA: 0x002A663D File Offset: 0x002A483D
		public static void ClearStaticData()
		{
			PavonisInteractive.TerraInvicta.Tasks.HumanHabPlanner.nextTargetOrderCount.Clear();
			HabPlanner.HumanHabPlanner = new HumanHabPlanner();
			HabPlanner.AlienHabPlanner = new AlienHabPlanner();
		}

		// Token: 0x060059EC RID: 23020
		public abstract void ManageHabGoals(TIFactionState faction);

		// Token: 0x060059ED RID: 23021
		public abstract void FoundHabs(TIFactionState faction);

		// Token: 0x060059EE RID: 23022
		public abstract void ManageHabs(TIFactionState faction);

		// Token: 0x040040A9 RID: 16553
		public static HabPlanner HumanHabPlanner = new HumanHabPlanner();

		// Token: 0x040040AA RID: 16554
		public static HabPlanner AlienHabPlanner = new AlienHabPlanner();
	}
}
