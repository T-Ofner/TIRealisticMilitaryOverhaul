using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007D9 RID: 2009
	public static class Enums
	{
		// Token: 0x040029DF RID: 10719
		public static readonly FactionResource[] FactionResources = ((FactionResource[])Enum.GetValues(typeof(FactionResource))).Except<FactionResource>(new FactionResource[1]).ToArray<FactionResource>();

		// Token: 0x040029E0 RID: 10720
		public static readonly PriorityType[] PriorityTypes = ((PriorityType[])Enum.GetValues(typeof(PriorityType))).Except<PriorityType>(Enumerable.Repeat<PriorityType>(PriorityType.None, 1)).ToArray<PriorityType>();

		// Token: 0x040029E1 RID: 10721
		public static readonly TechCategory[] TechCategories = (TechCategory[])Enum.GetValues(typeof(TechCategory));

		// Token: 0x040029E2 RID: 10722
		public static readonly ShipRole[] ShipRoles = (ShipRole[])Enum.GetValues(typeof(ShipRole));

		// Token: 0x040029E3 RID: 10723
		public static readonly ShipRole[] ActiveShipRoles = Enums.ShipRoles.Except<ShipRole>(new ShipRole[1]).ToArray<ShipRole>();

		// Token: 0x040029E4 RID: 10724
		public static readonly ShipRole[] HumanShipRoles = Enums.ActiveShipRoles.Except<ShipRole>(new ShipRole[] { ShipRole.ArmyCarrier }).ToArray<ShipRole>();

		// Token: 0x040029E5 RID: 10725
		public static readonly CouncilorAttribute[] CouncilorAttributes = ((CouncilorAttribute[])Enum.GetValues(typeof(CouncilorAttribute))).Except<CouncilorAttribute>(new CouncilorAttribute[1]).ToArray<CouncilorAttribute>();

		// Token: 0x040029E6 RID: 10726
		public static readonly ShipSystem[] ShipSystems = ((ShipSystem[])Enum.GetValues(typeof(ShipSystem))).Except<ShipSystem>(new ShipSystem[1]).ToArray<ShipSystem>();

		// Token: 0x040029E7 RID: 10727
		public static readonly ShipSystem[] DamageableShipSystems = Enums.ShipSystems.Except<ShipSystem>(new ShipSystem[]
		{
			ShipSystem.HullWeapons,
			ShipSystem.NoseWeapons,
			ShipSystem.UtilityModules,
			ShipSystem.Propellant,
			ShipSystem.Drive,
			ShipSystem.Radiators,
			ShipSystem.PowerPlant,
			ShipSystem.None
		}).ToArray<ShipSystem>();

		// Token: 0x040029E8 RID: 10728
		public static readonly HashSet<ShipSystem> DamageableShipSystemsSet = new HashSet<ShipSystem>(Enums.DamageableShipSystems);

		// Token: 0x040029E9 RID: 10729
		public static readonly GoalType[] GoalTypes = ((GoalType[])Enum.GetValues(typeof(GoalType))).Except<GoalType>(new GoalType[1]).ToArray<GoalType>();
	}
}
