using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020003C4 RID: 964
public class TIShipHullTemplate : TIShipModuleTemplate
{
	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x060011EE RID: 4590 RVA: 0x00056AF4 File Offset: 0x00054CF4
	public override string description
	{
		get
		{
			return Loc.T("UI.Fleets.HullDescription", new object[]
			{
				this.noseHardpoints,
				this.hullHardpoints,
				this.internalModules,
				TemplateManager.global.missionControlInlineSpritePath,
				this.missionControl,
				TemplateManager.global.moneyInlineSpritePath,
				-this.monthlyIncome_Money
			});
		}
	}

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x060011EF RID: 4591 RVA: 0x00056B72 File Offset: 0x00054D72
	public override List<ShipModuleSlotType> allowedSlots
	{
		get
		{
			return new List<ShipModuleSlotType>();
		}
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x060011F0 RID: 4592 RVA: 0x00056B79 File Offset: 0x00054D79
	public float volume_m3
	{
		get
		{
			return 3.1415927f * (this.width_m / 2f) * (this.width_m / 2f) * this.length_m;
		}
	}

	// Token: 0x170001F6 RID: 502
	// (get) Token: 0x060011F1 RID: 4593 RVA: 0x00056BA1 File Offset: 0x00054DA1
	public float capSurfaceArea_m2
	{
		get
		{
			return 3.1415927f * (this.width_m / 2f) * (this.width_m / 2f);
		}
	}

	// Token: 0x170001F7 RID: 503
	// (get) Token: 0x060011F2 RID: 4594 RVA: 0x00056BC2 File Offset: 0x00054DC2
	public bool largeHull
	{
		get
		{
			if (!this.alien)
			{
				return this.length_m >= 200f;
			}
			return this.length_m >= 250f && this.length_m < 500f;
		}
	}

	// Token: 0x170001F8 RID: 504
	// (get) Token: 0x060011F3 RID: 4595 RVA: 0x00056BF9 File Offset: 0x00054DF9
	public bool smallHull
	{
		get
		{
			if (!this.alien)
			{
				return this.length_m <= 100f;
			}
			return this.length_m <= 125f;
		}
	}

	// Token: 0x170001F9 RID: 505
	// (get) Token: 0x060011F4 RID: 4596 RVA: 0x00056C24 File Offset: 0x00054E24
	public bool hugeHull
	{
		get
		{
			return this.length_m >= 500f;
		}
	}

	// Token: 0x170001FA RID: 506
	// (get) Token: 0x060011F5 RID: 4597 RVA: 0x00056C38 File Offset: 0x00054E38
	public bool mediumHull
	{
		get
		{
			if (!this.alien)
			{
				return this.length_m > 100f && this.length_m < 200f;
			}
			return this.length_m > 125f && this.length_m < 250f;
		}
	}

	// Token: 0x060011F6 RID: 4598 RVA: 0x00056C88 File Offset: 0x00054E88
	public int slotIndex(TIShipHullTemplate.ShipModuleSlot shipModuleSlot)
	{
		return this.shipModuleSlots.FindIndex((TIShipHullTemplate.ShipModuleSlot x) => x.x == shipModuleSlot.x && x.y == shipModuleSlot.y);
	}

	// Token: 0x170001FB RID: 507
	// (get) Token: 0x060011F7 RID: 4599 RVA: 0x00056CB9 File Offset: 0x00054EB9
	public float maxNoseArmorDepth_m
	{
		get
		{
			return this.length_m * (this.simpleHull ? 0.018f : 0.036f);
		}
	}

	// Token: 0x170001FC RID: 508
	// (get) Token: 0x060011F8 RID: 4600 RVA: 0x00056CD6 File Offset: 0x00054ED6
	public float maxTailArmorDepth_m
	{
		get
		{
			return this.length_m * (this.simpleHull ? 0f : 0.036f);
		}
	}

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x060011F9 RID: 4601 RVA: 0x00056CF3 File Offset: 0x00054EF3
	public float maxLateralArmorDepth_m
	{
		get
		{
			return this.width_m * (this.simpleHull ? 0.06f : 0.12f);
		}
	}

	// Token: 0x170001FE RID: 510
	// (get) Token: 0x060011FA RID: 4602 RVA: 0x00056D10 File Offset: 0x00054F10
	public float baseArmorCapAngleCoverage_deg_realisticScaling
	{
		get
		{
			return 57.29578f * Mathf.Tan(this.width_m / this.length_m);
		}
	}

	// Token: 0x060011FB RID: 4603 RVA: 0x00056D2A File Offset: 0x00054F2A
	public float noShipyardConstructionTime_Days(TIFactionState faction)
	{
		return (this.baseConstructionTime_days + TIEffectsState.SumEffectsModifiers(Context.ShipConstructionTime, faction, this.baseConstructionTime_days, null)) * TIGlobalValuesState.GetShipConstructionTimeSettingsModifier(faction);
	}

	// Token: 0x060011FC RID: 4604 RVA: 0x00056D4C File Offset: 0x00054F4C
	public float constructionTime_Days(TIHabModuleState shipyard)
	{
		float num = this.baseConstructionTime_days * shipyard.moduleTemplate.ShipyardConstructionSpeedModifier(this) * TIGlobalValuesState.GetShipConstructionTimeSettingsModifier(shipyard.ref_faction);
		return num + TIEffectsState.SumEffectsModifiers(Context.ShipConstructionTime, shipyard.ref_faction, num, null);
	}

	// Token: 0x060011FD RID: 4605 RVA: 0x00056D90 File Offset: 0x00054F90
	public float constructionTime_Days(int shipyardTier, TIFactionState faction)
	{
		TIHabModuleTemplate tihabModuleTemplate = TemplateManager.IterateByClass<TIHabModuleTemplate>(true).First<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.allowsShipConstruction && x.tier == shipyardTier && faction.IsAlienFaction == x.alienModule);
		float num = this.baseConstructionTime_days * tihabModuleTemplate.ShipyardConstructionSpeedModifier(this) * TIGlobalValuesState.GetShipConstructionTimeSettingsModifier(faction);
		return num + TIEffectsState.SumEffectsModifiers(Context.ShipConstructionTime, faction, num, null);
	}

	// Token: 0x060011FE RID: 4606 RVA: 0x00056DFA File Offset: 0x00054FFA
	public string combatUINosePath_OK(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_head_A").ToString();
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x00056E18 File Offset: 0x00055018
	public string combatUINosePath_Damaged(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_head_B").ToString();
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x00056E36 File Offset: 0x00055036
	public string combatUINosePath_Destroyed(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_head_C").ToString();
	}

	// Token: 0x06001201 RID: 4609 RVA: 0x00056E54 File Offset: 0x00055054
	public string combatUIMidPath_OK(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_mid_A").ToString();
	}

	// Token: 0x06001202 RID: 4610 RVA: 0x00056E72 File Offset: 0x00055072
	public string combatUIMidPath_Damaged(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_mid_B").ToString();
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x00056E90 File Offset: 0x00055090
	public string combatUIMidPath_Destroyed(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_mid_C").ToString();
	}

	// Token: 0x06001204 RID: 4612 RVA: 0x00056EAE File Offset: 0x000550AE
	public string combatUITailPath_OK(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_tail_A").ToString();
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x00056ECC File Offset: 0x000550CC
	public string combatUITailPath_Damaged(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_tail_B").ToString();
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x00056EEA File Offset: 0x000550EA
	public string combatUITailPath_Destroyed(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_tail_C").ToString();
	}

	// Token: 0x06001207 RID: 4615 RVA: 0x00056F08 File Offset: 0x00055108
	public string combatUINoseArmorPath_OK(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_head_armor_A").ToString();
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x00056F26 File Offset: 0x00055126
	public string combatUINoseArmorPath_Destroyed(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_head_armor_B").ToString();
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x00056F44 File Offset: 0x00055144
	public string combatUIPortArmorPath_OK(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_mid_armor_up_A").ToString();
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x00056F62 File Offset: 0x00055162
	public string combatUIPortArmorPath_Destroyed(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_mid_armor_up_B").ToString();
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x00056F80 File Offset: 0x00055180
	public string combatUIStarboardArmorPath_OK(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_mid_armor_down_A").ToString();
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x00056F9E File Offset: 0x0005519E
	public string combatUIStarboardArmorPath_Destroyed(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_mid_armor_down_B").ToString();
	}

	// Token: 0x0600120D RID: 4621 RVA: 0x00056FBC File Offset: 0x000551BC
	public string combatUITailArmorPath_OK(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_tail_armor_A").ToString();
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x00056FDA File Offset: 0x000551DA
	public string combatUITailArmorPath_Destroyed(int idx)
	{
		return new StringBuilder(this.combatUIpath[idx]).Append("_tail_armor_B").ToString();
	}

	// Token: 0x0600120F RID: 4623 RVA: 0x00056FF8 File Offset: 0x000551F8
	public string largeCombatUIPath(int idx)
	{
		return this.combatUIpath[idx];
	}

	// Token: 0x06001210 RID: 4624 RVA: 0x00057002 File Offset: 0x00055202
	public string noseUIResourcePath(int idx)
	{
		return new StringBuilder("Objects/").Append(this.path1[idx]).Append(this.path2[idx]).Append("_head_A")
			.ToString();
	}

	// Token: 0x06001211 RID: 4625 RVA: 0x00057037 File Offset: 0x00055237
	public string midUIResourcePath(int idx)
	{
		return new StringBuilder("Objects/").Append(this.path1[idx]).Append(this.path2[idx]).Append("_mid_A")
			.ToString();
	}

	// Token: 0x06001212 RID: 4626 RVA: 0x0005706C File Offset: 0x0005526C
	public string tailUIResourcePath(int idx)
	{
		return new StringBuilder("Objects/").Append(this.path1[idx]).Append(this.path2[idx]).Append("_tail_A")
			.ToString();
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x000570A4 File Offset: 0x000552A4
	public Vector2Int GetUniqueSlotCoordinates(ShipModuleSlotType slotType)
	{
		foreach (TIShipHullTemplate.ShipModuleSlot shipModuleSlot in this.shipModuleSlots)
		{
			if (slotType == shipModuleSlot.moduleSlotType)
			{
				return shipModuleSlot.slotPosition;
			}
		}
		return new Vector2Int(-1, -1);
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x0005710C File Offset: 0x0005530C
	public int GetUniqueSlotIndex(ShipModuleSlotType slotType)
	{
		for (int i = 0; i < this.shipModuleSlots.Count; i++)
		{
			if (slotType == this.shipModuleSlots[i].moduleSlotType)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x00057148 File Offset: 0x00055348
	public TIShipHullTemplate.ShipModuleSlot GetSlotByCoordinates(int x, int y)
	{
		foreach (TIShipHullTemplate.ShipModuleSlot shipModuleSlot in this.shipModuleSlots)
		{
			if (shipModuleSlot.x == x && shipModuleSlot.y == y)
			{
				return shipModuleSlot;
			}
		}
		return default(TIShipHullTemplate.ShipModuleSlot);
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x000571B8 File Offset: 0x000553B8
	public TIShipHullTemplate.ShipModuleSlot GetSlotByCoordinates(Vector2 coordinates)
	{
		return this.GetSlotByCoordinates((int)coordinates.x, (int)coordinates.y);
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x000571D0 File Offset: 0x000553D0
	public Vector2 GetCoordinatesForSlot(int slot)
	{
		return this.shipModuleSlots[slot].slotPosition;
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x000571F8 File Offset: 0x000553F8
	public List<TIShipHullTemplate.ShipModuleSlot> GetAllSlotsOfType(ShipModuleSlotType slotType)
	{
		List<TIShipHullTemplate.ShipModuleSlot> list = new List<TIShipHullTemplate.ShipModuleSlot>();
		foreach (TIShipHullTemplate.ShipModuleSlot shipModuleSlot in this.shipModuleSlots)
		{
			if (shipModuleSlot.moduleSlotType == slotType)
			{
				list.Add(shipModuleSlot);
			}
		}
		return list;
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x0005725C File Offset: 0x0005545C
	public TIShipHullTemplate.ShipModuleSlot AdjacentRightSlot(TIShipHullTemplate.ShipModuleSlot testModuleSlot)
	{
		foreach (TIShipHullTemplate.ShipModuleSlot shipModuleSlot in this.shipModuleSlots)
		{
			if (testModuleSlot.x + 1 == shipModuleSlot.x && testModuleSlot.y == shipModuleSlot.y)
			{
				return shipModuleSlot;
			}
		}
		return default(TIShipHullTemplate.ShipModuleSlot);
	}

	// Token: 0x0600121A RID: 4634 RVA: 0x000572D8 File Offset: 0x000554D8
	public TIShipHullTemplate.ShipModuleSlot AdjacentDownSlot(TIShipHullTemplate.ShipModuleSlot testModuleSlot)
	{
		foreach (TIShipHullTemplate.ShipModuleSlot shipModuleSlot in this.shipModuleSlots)
		{
			if (testModuleSlot.y + 2 == shipModuleSlot.y && testModuleSlot.x == shipModuleSlot.x)
			{
				return shipModuleSlot;
			}
		}
		return default(TIShipHullTemplate.ShipModuleSlot);
	}

	// Token: 0x0600121B RID: 4635 RVA: 0x00057354 File Offset: 0x00055554
	public TIShipHullTemplate.ShipModuleSlot AdjacentHorizNoseSlot(TIShipHullTemplate.ShipModuleSlot testModuleSlot)
	{
		foreach (TIShipHullTemplate.ShipModuleSlot shipModuleSlot in this.shipModuleSlots)
		{
			if (testModuleSlot.x + 1 == shipModuleSlot.x && (testModuleSlot.y == shipModuleSlot.y || testModuleSlot.y + 1 == shipModuleSlot.y))
			{
				return shipModuleSlot;
			}
		}
		return default(TIShipHullTemplate.ShipModuleSlot);
	}

	// Token: 0x0600121C RID: 4636 RVA: 0x000573E0 File Offset: 0x000555E0
	public List<TIShipHullTemplate.ShipModuleSlot> WeaponSlotSet(TIShipHullTemplate.ShipModuleSlot coreSlot, Mount mount)
	{
		List<TIShipHullTemplate.ShipModuleSlot> list = new List<TIShipHullTemplate.ShipModuleSlot>();
		switch (mount)
		{
		default:
			list.Add(coreSlot);
			break;
		case Mount.TwoHullHoriz:
		{
			TIShipHullTemplate.ShipModuleSlot shipModuleSlot = this.AdjacentRightSlot(coreSlot);
			if (shipModuleSlot.moduleSlotType == ShipModuleSlotType.HullHardPoint)
			{
				list.Add(coreSlot);
				list.Add(shipModuleSlot);
			}
			break;
		}
		case Mount.TwoHullVert:
		{
			TIShipHullTemplate.ShipModuleSlot shipModuleSlot2 = this.AdjacentDownSlot(coreSlot);
			if (shipModuleSlot2.moduleSlotType == ShipModuleSlotType.HullHardPoint)
			{
				list.Add(coreSlot);
				list.Add(shipModuleSlot2);
			}
			break;
		}
		case Mount.ThreeHullHoriz:
		{
			TIShipHullTemplate.ShipModuleSlot shipModuleSlot3 = this.AdjacentRightSlot(coreSlot);
			if (shipModuleSlot3.moduleSlotType == ShipModuleSlotType.HullHardPoint)
			{
				TIShipHullTemplate.ShipModuleSlot shipModuleSlot4 = this.AdjacentRightSlot(shipModuleSlot3);
				if (shipModuleSlot4.moduleSlotType == ShipModuleSlotType.HullHardPoint)
				{
					list.Add(coreSlot);
					list.Add(shipModuleSlot3);
					list.Add(shipModuleSlot4);
				}
			}
			break;
		}
		case Mount.FourHull:
		{
			TIShipHullTemplate.ShipModuleSlot shipModuleSlot5 = this.AdjacentRightSlot(coreSlot);
			if (shipModuleSlot5.moduleSlotType == ShipModuleSlotType.HullHardPoint)
			{
				TIShipHullTemplate.ShipModuleSlot shipModuleSlot6 = this.AdjacentDownSlot(coreSlot);
				if (shipModuleSlot6.moduleSlotType == ShipModuleSlotType.HullHardPoint)
				{
					TIShipHullTemplate.ShipModuleSlot shipModuleSlot7 = this.AdjacentDownSlot(shipModuleSlot5);
					if (shipModuleSlot7.moduleSlotType == ShipModuleSlotType.HullHardPoint)
					{
						list.Add(coreSlot);
						list.Add(shipModuleSlot5);
						list.Add(shipModuleSlot6);
						list.Add(shipModuleSlot7);
					}
				}
			}
			break;
		}
		case Mount.TwoNoseHoriz:
		{
			TIShipHullTemplate.ShipModuleSlot shipModuleSlot8 = this.AdjacentHorizNoseSlot(coreSlot);
			if (shipModuleSlot8.moduleSlotType == ShipModuleSlotType.NoseHardPoint)
			{
				list.Add(coreSlot);
				list.Add(shipModuleSlot8);
			}
			break;
		}
		case Mount.TwoNoseVert:
		{
			TIShipHullTemplate.ShipModuleSlot shipModuleSlot9 = this.AdjacentDownSlot(coreSlot);
			if (shipModuleSlot9.moduleSlotType == ShipModuleSlotType.NoseHardPoint)
			{
				list.Add(coreSlot);
				list.Add(shipModuleSlot9);
			}
			break;
		}
		case Mount.ThreeNoseAngle:
		{
			TIShipHullTemplate.ShipModuleSlot shipModuleSlot10 = this.AdjacentDownSlot(coreSlot);
			if (shipModuleSlot10.moduleSlotType == ShipModuleSlotType.NoseHardPoint)
			{
				TIShipHullTemplate.ShipModuleSlot shipModuleSlot11 = this.AdjacentHorizNoseSlot(coreSlot);
				if (shipModuleSlot11.moduleSlotType == ShipModuleSlotType.NoseHardPoint)
				{
					list.Add(coreSlot);
					list.Add(shipModuleSlot10);
					list.Add(shipModuleSlot11);
				}
			}
			break;
		}
		case Mount.FourNose:
		{
			TIShipHullTemplate.ShipModuleSlot shipModuleSlot12 = this.AdjacentDownSlot(coreSlot);
			if (shipModuleSlot12.moduleSlotType == ShipModuleSlotType.NoseHardPoint)
			{
				TIShipHullTemplate.ShipModuleSlot shipModuleSlot13 = this.AdjacentRightSlot(shipModuleSlot12);
				if (shipModuleSlot13.moduleSlotType == ShipModuleSlotType.NoseHardPoint)
				{
					TIShipHullTemplate.ShipModuleSlot shipModuleSlot14 = this.AdjacentDownSlot(shipModuleSlot12);
					if (shipModuleSlot13.moduleSlotType == ShipModuleSlotType.NoseHardPoint)
					{
						list.Add(coreSlot);
						list.Add(shipModuleSlot12);
						list.Add(shipModuleSlot13);
						list.Add(shipModuleSlot14);
					}
				}
			}
			break;
		}
		}
		return list;
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x00057628 File Offset: 0x00055828
	public List<List<TIShipHullTemplate.ShipModuleSlot>> ValidBigWeaponSlotSets(Mount mount)
	{
		List<List<TIShipHullTemplate.ShipModuleSlot>> list = new List<List<TIShipHullTemplate.ShipModuleSlot>>();
		if (mount - Mount.TwoHullHoriz > 3)
		{
			if (mount - Mount.TwoNoseHoriz > 3)
			{
				return list;
			}
		}
		else
		{
			List<TIShipHullTemplate.ShipModuleSlot> allSlotsOfType = this.GetAllSlotsOfType(ShipModuleSlotType.HullHardPoint);
			if (allSlotsOfType.Count <= 0)
			{
				return list;
			}
			using (List<TIShipHullTemplate.ShipModuleSlot>.Enumerator enumerator = allSlotsOfType.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIShipHullTemplate.ShipModuleSlot shipModuleSlot = enumerator.Current;
					List<TIShipHullTemplate.ShipModuleSlot> list2 = this.WeaponSlotSet(shipModuleSlot, mount);
					if (list2.Count > 0)
					{
						list.Add(list2);
					}
				}
				return list;
			}
		}
		List<TIShipHullTemplate.ShipModuleSlot> allSlotsOfType2 = this.GetAllSlotsOfType(ShipModuleSlotType.NoseHardPoint);
		if (allSlotsOfType2.Count > 0)
		{
			foreach (TIShipHullTemplate.ShipModuleSlot shipModuleSlot2 in allSlotsOfType2)
			{
				List<TIShipHullTemplate.ShipModuleSlot> list3 = this.WeaponSlotSet(shipModuleSlot2, mount);
				if (list3.Count > 0)
				{
					list.Add(list3);
				}
			}
		}
		return list;
	}

	// Token: 0x0600121E RID: 4638 RVA: 0x00057720 File Offset: 0x00055920
	public static TIShipHullTemplate.ShipModuleSlot AssignCoreSlotOnMultiMountPlacement(TISpaceShipTemplate ship, TIShipWeaponTemplate weapon, int droppedSlot)
	{
		List<List<TIShipHullTemplate.ShipModuleSlot>> list = ship.hullTemplate.ValidBigWeaponSlotSets(weapon.mount);
		List<List<TIShipHullTemplate.ShipModuleSlot>> list2 = new List<List<TIShipHullTemplate.ShipModuleSlot>>();
		Vector2Int slotCoordinates = ship.hullTemplate.shipModuleSlots[droppedSlot].slotPosition;
		Func<TIShipHullTemplate.ShipModuleSlot, bool> <>9__0;
		foreach (List<TIShipHullTemplate.ShipModuleSlot> list3 in list)
		{
			IEnumerable<TIShipHullTemplate.ShipModuleSlot> enumerable = list3;
			Func<TIShipHullTemplate.ShipModuleSlot, bool> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = (TIShipHullTemplate.ShipModuleSlot x) => x.slotPosition == slotCoordinates);
			}
			if (enumerable.Any<TIShipHullTemplate.ShipModuleSlot>(func))
			{
				bool flag = false;
				foreach (TIShipHullTemplate.ShipModuleSlot shipModuleSlot in list3)
				{
					if (ship.GetPartInHullSlot(shipModuleSlot, true) != null)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					list2.Add(list3);
				}
			}
		}
		if (list2.Count == 1)
		{
			return list[0][0];
		}
		int num = 999;
		TIShipHullTemplate.ShipModuleSlot shipModuleSlot2 = list[0][0];
		foreach (List<TIShipHullTemplate.ShipModuleSlot> list4 in list2)
		{
			for (int i = 0; i < list4.Count; i++)
			{
				if (ship.hullTemplate.slotIndex(list4[i]) == droppedSlot && i < num)
				{
					shipModuleSlot2 = list4[i];
					num = i;
				}
			}
		}
		return shipModuleSlot2;
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x000578D0 File Offset: 0x00055AD0
	public string GetLocalizedMaximums(TISpaceShipTemplate ship, ShipModuleSlotType slot)
	{
		if (ship != null && ship.GetArmorFacingTemplateInSlot(slot).materialTemplate != null)
		{
			switch (slot)
			{
			case ShipModuleSlotType.NoseArmor:
			{
				float num;
				return Loc.T("TIShipArmorTemplate.MaxArmorPoints_Nose", new object[] { ship.GetMaxAllowedArmorBySlot(slot, out num, null) });
			}
			case ShipModuleSlotType.LateralArmor:
			{
				float num;
				return Loc.T("TIShipArmorTemplate.MaxArmorPoints_Lateral", new object[] { ship.GetMaxAllowedArmorBySlot(slot, out num, null) });
			}
			case ShipModuleSlotType.TailArmor:
			{
				float num;
				return Loc.T("TIShipArmorTemplate.MaxArmorPoints_Tail", new object[] { ship.GetMaxAllowedArmorBySlot(slot, out num, null) });
			}
			}
		}
		else
		{
			switch (slot)
			{
			case ShipModuleSlotType.NoseArmor:
			{
				string text = "TIShipArmorTemplate.MaxArmorThickness_Nose";
				object[] array = new object[1];
				int num2 = 0;
				float num = this.maxNoseArmorDepth_m * 100f;
				array[num2] = num.ToString("N0");
				return Loc.T(text, array);
			}
			case ShipModuleSlotType.LateralArmor:
			{
				string text2 = "TIShipArmorTemplate.MaxArmorThickness_Lateral";
				object[] array2 = new object[1];
				int num3 = 0;
				float num = this.maxLateralArmorDepth_m * 100f;
				array2[num3] = num.ToString("N0");
				return Loc.T(text2, array2);
			}
			case ShipModuleSlotType.TailArmor:
			{
				string text3 = "TIShipArmorTemplate.MaxArmorThickness_Tail";
				object[] array3 = new object[1];
				int num4 = 0;
				float num = this.maxTailArmorDepth_m * 100f;
				array3[num4] = num.ToString("N0");
				return Loc.T(text3, array3);
			}
			}
		}
		return string.Empty;
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x00057A20 File Offset: 0x00055C20
	public override string GetDescriptionData(TISpaceShipState ship = null, TISpaceShipTemplate shipTemplate = null, bool prospective = false, ShipModuleSlotType slot = ShipModuleSlotType.None, bool splitFireModes = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(this.GetLocalizedMaximums(shipTemplate, ShipModuleSlotType.NoseArmor));
		stringBuilder.AppendLine(this.GetLocalizedMaximums(shipTemplate, ShipModuleSlotType.LateralArmor));
		stringBuilder.AppendLine(this.GetLocalizedMaximums(shipTemplate, ShipModuleSlotType.TailArmor));
		stringBuilder.AppendLine(this.GetLocalizedMass());
		if (this.crew > 0)
		{
			stringBuilder.AppendLine(base.GetLocalizedCrew());
		}
		stringBuilder.AppendLine(this.GetLocalizedCost());
		return stringBuilder.ToString();
	}

	// Token: 0x0400107A RID: 4218
	public int noseHardpoints;

	// Token: 0x0400107B RID: 4219
	public int hullHardpoints;

	// Token: 0x0400107C RID: 4220
	public int internalModules;

	// Token: 0x0400107D RID: 4221
	public float length_m;

	// Token: 0x0400107E RID: 4222
	public float width_m;

	// Token: 0x0400107F RID: 4223
	public int thrusterMultiplier = 1;

	// Token: 0x04001080 RID: 4224
	public int structuralIntegrity;

	// Token: 0x04001081 RID: 4225
	public float monthlyIncome_Money;

	// Token: 0x04001082 RID: 4226
	public int missionControl;

	// Token: 0x04001083 RID: 4227
	public bool alien;

	// Token: 0x04001084 RID: 4228
	public float baseConstructionTime_days;

	// Token: 0x04001085 RID: 4229
	public int consTier;

	// Token: 0x04001086 RID: 4230
	public int maxOfficers;

	// Token: 0x04001087 RID: 4231
	public bool simpleHull;

	// Token: 0x04001088 RID: 4232
	public bool noShipyardBuild;

	// Token: 0x04001089 RID: 4233
	public string[] path1;

	// Token: 0x0400108A RID: 4234
	public string[] path2;

	// Token: 0x0400108B RID: 4235
	public float[] shipyardyOffset = new float[3];

	// Token: 0x0400108C RID: 4236
	public new string[] modelResource;

	// Token: 0x0400108D RID: 4237
	public new string[] combatUIpath;

	// Token: 0x0400108E RID: 4238
	public List<TIShipHullTemplate.ShipModuleSlot> shipModuleSlots = new List<TIShipHullTemplate.ShipModuleSlot>();

	// Token: 0x02000BD3 RID: 3027
	public struct ShipModuleSlot
	{
		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x06006A03 RID: 27139 RVA: 0x002F7F6E File Offset: 0x002F616E
		public Vector2Int slotPosition
		{
			get
			{
				return new Vector2Int(this.x, this.y);
			}
		}

		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x06006A04 RID: 27140 RVA: 0x002F7F81 File Offset: 0x002F6181
		public bool weaponSlot
		{
			get
			{
				return this.moduleSlotType == ShipModuleSlotType.HullHardPoint || this.moduleSlotType == ShipModuleSlotType.NoseHardPoint;
			}
		}

		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x06006A05 RID: 27141 RVA: 0x002F7F98 File Offset: 0x002F6198
		public bool armorSlot
		{
			get
			{
				return this.moduleSlotType == ShipModuleSlotType.LateralArmor || this.moduleSlotType == ShipModuleSlotType.NoseArmor || this.moduleSlotType == ShipModuleSlotType.TailArmor;
			}
		}

		// Token: 0x04004BBD RID: 19389
		public int x;

		// Token: 0x04004BBE RID: 19390
		public int y;

		// Token: 0x04004BBF RID: 19391
		public ShipModuleSlotType moduleSlotType;
	}
}
