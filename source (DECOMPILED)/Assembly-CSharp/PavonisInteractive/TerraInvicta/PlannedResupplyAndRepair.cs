using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007BC RID: 1980
	public class PlannedResupplyAndRepair
	{
		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06004666 RID: 18022 RVA: 0x001CBBF1 File Offset: 0x001C9DF1
		public float duration_days
		{
			get
			{
				return this.resupplyCost.completionTime_days + this.repairCost.completionTime_days;
			}
		}

		// Token: 0x06004667 RID: 18023 RVA: 0x001CBC0C File Offset: 0x001C9E0C
		public void SetStartDate(TIDateTime startDate)
		{
			if (this.startDate == null || this.startDate < TITimeState.Now() || this.startDate < startDate)
			{
				if (startDate < TITimeState.Now())
				{
					startDate = TITimeState.Now();
				}
				this.startDate = new TIDateTime(startDate);
			}
		}

		// Token: 0x06004668 RID: 18024 RVA: 0x001CBC67 File Offset: 0x001C9E67
		public void AddtoResupplyCost(TIResourcesCost totalCost)
		{
			this.resupplyCost.SumCostsWithDuration(totalCost);
		}

		// Token: 0x06004669 RID: 18025 RVA: 0x001CBC75 File Offset: 0x001C9E75
		public void AddtoRepairCost(TIResourcesCost totalCost)
		{
			this.repairCost.SumCostsWithDuration(totalCost);
		}

		// Token: 0x0600466A RID: 18026 RVA: 0x001CBC84 File Offset: 0x001C9E84
		public bool OnlyRefueling(bool freeOnly)
		{
			return this.propellantToReload > 0f && this.shipSystemsToRepair.Count == 0 && this.modulesToRepair.Count == 0 && (this.ammoToReload.Count == 0 || this.ammoToReload.Values.Sum() == 0) && this.armorToRepair.Count == 0 && (!freeOnly || (!this.resupplyCost.anyDebit && !this.repairCost.anyCredit));
		}

		// Token: 0x0600466B RID: 18027 RVA: 0x001CBD08 File Offset: 0x001C9F08
		public void AddPropellantToReload(float propellant_tons)
		{
			this.propellantToReload += propellant_tons;
			this.active = true;
		}

		// Token: 0x0600466C RID: 18028 RVA: 0x001CBD1F File Offset: 0x001C9F1F
		public void AddSystemToRepair(ShipSystem system)
		{
			this.shipSystemsToRepair.Add(system);
			this.active = true;
		}

		// Token: 0x0600466D RID: 18029 RVA: 0x001CBD34 File Offset: 0x001C9F34
		public void AddModuleToRepair(DamagedShipPartData damagedPart)
		{
			this.modulesToRepair.Add(damagedPart);
			this.active = true;
		}

		// Token: 0x0600466E RID: 18030 RVA: 0x001CBD4C File Offset: 0x001C9F4C
		public void AddAmmoOrder(ModuleDataEntry weapon, int valueToReload)
		{
			if (!this.ammoToReload.ContainsKey(weapon))
			{
				this.ammoToReload.Add(weapon, 0);
			}
			Dictionary<ModuleDataEntry, int> dictionary = this.ammoToReload;
			dictionary[weapon] += valueToReload;
			if (valueToReload > 0)
			{
				this.active = true;
			}
		}

		// Token: 0x0600466F RID: 18031 RVA: 0x001CBD98 File Offset: 0x001C9F98
		public void AddArmorFacingToRepair(ArmorFacing facing)
		{
			this.armorToRepair.Add(facing);
			this.active = true;
		}

		// Token: 0x06004670 RID: 18032 RVA: 0x001CBDB0 File Offset: 0x001C9FB0
		public void ProcessResupplyAndRepair(TISpaceShipState ship)
		{
			if (TIGameState.Valid(ship))
			{
				foreach (ShipSystem shipSystem in this.shipSystemsToRepair)
				{
					ship.RepairSystem(shipSystem);
				}
				foreach (DamagedShipPartData damagedShipPartData in this.modulesToRepair)
				{
					ship.RepairPart(damagedShipPartData);
				}
				foreach (ArmorFacing armorFacing in this.armorToRepair)
				{
					ship.RepairArmorFacing(armorFacing);
				}
				ship.RefuelPropellant(this.propellantToReload);
				foreach (ModuleDataEntry moduleDataEntry in this.ammoToReload.Keys)
				{
					Dictionary<ModuleDataEntry, int> ammo = ship.ammo;
					ModuleDataEntry moduleDataEntry2 = moduleDataEntry;
					ammo[moduleDataEntry2] += this.ammoToReload[moduleDataEntry];
					if (ship.ammo[moduleDataEntry] > moduleDataEntry.moduleTemplate.ref_projectileWeapon.FullAmmoCount_Current(ship))
					{
						ship.ammo[moduleDataEntry] = moduleDataEntry.moduleTemplate.ref_projectileWeapon.FullAmmoCount_Current(ship);
						Log.Warn("Attempted to load too much ammo", Array.Empty<object>());
					}
				}
				ship.visualizerLink.ModelController.OnWeaponsRepaired();
				ship.ClearShipDamageVisualizations();
			}
			this.ClearAllResupplyAndRepair();
		}

		// Token: 0x06004671 RID: 18033 RVA: 0x001CBF80 File Offset: 0x001CA180
		public void CancelResupply(TIFactionState faction)
		{
			this.ammoToReload.Clear();
			this.propellantToReload = 0f;
			if (this.active)
			{
				this.resupplyCost.RefundCost(faction, "Resupply Cancel");
			}
			this.resupplyCost = new TIResourcesCost();
			this.active = this.active && (this.shipSystemsToRepair.Count > 0 || this.armorToRepair.Count > 0 || this.modulesToRepair.Count > 0);
			if (!this.active)
			{
				this.startDate = null;
			}
		}

		// Token: 0x06004672 RID: 18034 RVA: 0x001CC014 File Offset: 0x001CA214
		public void CancelRepair(TIFactionState faction)
		{
			this.shipSystemsToRepair.Clear();
			this.modulesToRepair.Clear();
			this.armorToRepair.Clear();
			if (this.active)
			{
				this.repairCost.RefundCost(faction, "Repair Cancel");
			}
			this.repairCost = new TIResourcesCost();
			this.active = this.active && (this.ammoToReload.Count > 0 || this.propellantToReload > 0f);
			if (!this.active)
			{
				this.startDate = null;
			}
		}

		// Token: 0x06004673 RID: 18035 RVA: 0x001CC0A4 File Offset: 0x001CA2A4
		public void ClearAllResupplyAndRepair()
		{
			this.shipSystemsToRepair.Clear();
			this.modulesToRepair.Clear();
			this.propellantToReload = 0f;
			this.ammoToReload.Clear();
			this.armorToRepair.Clear();
			this.resupplyCost = new TIResourcesCost();
			this.repairCost = new TIResourcesCost();
			this.startDate = null;
			this.active = false;
		}

		// Token: 0x0400289F RID: 10399
		public TISpaceShipState ship;

		// Token: 0x040028A0 RID: 10400
		public TIResourcesCost resupplyCost = new TIResourcesCost();

		// Token: 0x040028A1 RID: 10401
		public TIResourcesCost repairCost = new TIResourcesCost();

		// Token: 0x040028A2 RID: 10402
		public TIDateTime startDate;

		// Token: 0x040028A3 RID: 10403
		public List<ShipSystem> shipSystemsToRepair = new List<ShipSystem>();

		// Token: 0x040028A4 RID: 10404
		public List<DamagedShipPartData> modulesToRepair = new List<DamagedShipPartData>();

		// Token: 0x040028A5 RID: 10405
		public float propellantToReload;

		// Token: 0x040028A6 RID: 10406
		public Dictionary<ModuleDataEntry, int> ammoToReload = new Dictionary<ModuleDataEntry, int>();

		// Token: 0x040028A7 RID: 10407
		public List<ArmorFacing> armorToRepair = new List<ArmorFacing>();

		// Token: 0x040028A8 RID: 10408
		public bool active;
	}
}
