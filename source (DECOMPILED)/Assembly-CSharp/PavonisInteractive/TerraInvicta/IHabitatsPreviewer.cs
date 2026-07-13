using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000865 RID: 2149
	public interface IHabitatsPreviewer
	{
		// Token: 0x06004FAC RID: 20396
		void SelectHabFromMenu(TIHabState hab);

		// Token: 0x06004FAD RID: 20397
		void SelectModule(HabGridCell item);

		// Token: 0x06004FAE RID: 20398
		bool IsManaging();

		// Token: 0x06004FAF RID: 20399
		void ManageHab();

		// Token: 0x06004FB0 RID: 20400
		HabitatsScreenController GetController();
	}
}
