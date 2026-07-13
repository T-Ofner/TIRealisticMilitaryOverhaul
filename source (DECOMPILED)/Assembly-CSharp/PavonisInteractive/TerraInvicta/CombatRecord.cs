using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007AD RID: 1965
	public struct CombatRecord
	{
		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x060042DD RID: 17117 RVA: 0x001B0794 File Offset: 0x001AE994
		public TIHabState Hab
		{
			get
			{
				foreach (CombatRecord.SingleAssetCombatRecord singleAssetCombatRecord in this.singleAssetRecords)
				{
					if (singleAssetCombatRecord.assetName == this.habName)
					{
						return singleAssetCombatRecord.asset as TIHabState;
					}
				}
				return null;
			}
		}

		// Token: 0x060042DE RID: 17118 RVA: 0x001B0804 File Offset: 0x001AEA04
		public void AddAssetSurvivedRecord(TIGameState asset, bool fled = false, SingleAssetCombatOutcome overrideOutcome = SingleAssetCombatOutcome.None)
		{
			List<CombatRecord.SingleAssetCombatRecord> list = this.singleAssetRecords;
			if (list != null && list.Any<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.asset == asset))
			{
				return;
			}
			string text = "";
			SingleAssetCombatOutcome singleAssetCombatOutcome = SingleAssetCombatOutcome.Undamaged;
			if (asset.isSpaceShipState)
			{
				text = asset.ref_ship.template.quickSummary(asset.ref_ship.isAlien && !GameControl.control.activePlayer.finishedProjectNames.Contains("Project_TheirWarships"), asset.ref_ship, false, false, false);
				if (asset.ref_ship.ShipDestroyed())
				{
					singleAssetCombatOutcome = SingleAssetCombatOutcome.Destroyed;
				}
				else if (asset.ref_ship.damaged)
				{
					if (asset.ref_ship.MissionKilled())
					{
						singleAssetCombatOutcome = SingleAssetCombatOutcome.MissionKilled;
					}
					else
					{
						singleAssetCombatOutcome = SingleAssetCombatOutcome.Damaged;
					}
				}
			}
			if (asset.isHabState)
			{
				SingleAssetCombatOutcome singleAssetCombatOutcome2;
				if (asset.ref_hab.SpaceCombatValue() <= 0f)
				{
					singleAssetCombatOutcome2 = (asset.ref_hab.AllModules().Any<TIHabModuleState>((TIHabModuleState x) => x.destroyed) ? SingleAssetCombatOutcome.HabDisabled : SingleAssetCombatOutcome.HabNoncombatant);
				}
				else
				{
					singleAssetCombatOutcome2 = SingleAssetCombatOutcome.Undamaged;
				}
				singleAssetCombatOutcome = singleAssetCombatOutcome2;
				text = asset.ref_hab.GetLocalizedHabModuleList();
			}
			if (overrideOutcome != SingleAssetCombatOutcome.None)
			{
				singleAssetCombatOutcome = overrideOutcome;
			}
			if (this.singleAssetRecords == null)
			{
				this.singleAssetRecords = new List<CombatRecord.SingleAssetCombatRecord>();
			}
			this.singleAssetRecords.RemoveAll((CombatRecord.SingleAssetCombatRecord x) => x.asset == asset);
			this.singleAssetRecords.Add(new CombatRecord.SingleAssetCombatRecord
			{
				faction = asset.ref_faction,
				assetName = asset.GetDisplayName(GameControl.control.activePlayer),
				outcome = singleAssetCombatOutcome,
				fled = fled,
				asset = asset,
				assetSummary = text
			});
		}

		// Token: 0x060042DF RID: 17119 RVA: 0x001B09F8 File Offset: 0x001AEBF8
		public void AddAssetDestroyedRecord(TISpaceShipState ship, TIGameState killer, TIShipWeaponTemplate killerWeapon)
		{
			if (this.singleAssetRecords == null)
			{
				this.singleAssetRecords = new List<CombatRecord.SingleAssetCombatRecord>();
			}
			TIResourcesCost tiresourcesCost = ship.template.spaceResourceConstructionCost(false, null, false, true, false);
			TIResourcesCost tiresourcesCost2 = new TIResourcesCost();
			if (killerWeapon == null || !killerWeapon.isMissileWeapon || !killerWeapon.ref_missileWeapon.AOEWeapon)
			{
				foreach (ResourceValue resourceValue in tiresourcesCost.resourceCosts)
				{
					switch (resourceValue.resource)
					{
					case FactionResource.Volatiles:
					case FactionResource.Metals:
					case FactionResource.NobleMetals:
						tiresourcesCost2.AddCost(resourceValue.resource, tiresourcesCost.GetSingleCostValue(resourceValue.resource) * TIUtilities.RandomRange(0f, TemplateManager.global.basicSalvageRecoveryCap), true);
						break;
					case FactionResource.Antimatter:
						if (TIUtilities.RandomFloatValue() >= TemplateManager.global.antimatterSalvageChance)
						{
							tiresourcesCost2.AddCost(resourceValue.resource, tiresourcesCost.GetSingleCostValue(resourceValue.resource), true);
						}
						break;
					case FactionResource.Exotics:
						tiresourcesCost2.AddCost(resourceValue.resource, tiresourcesCost.GetSingleCostValue(resourceValue.resource) * TemplateManager.global.Diff_GetExoticsSalvageRate() * TIUtilities.RandomRange(0f, TemplateManager.global.exoticsSalvageRecoveryCap), true);
						break;
					}
				}
			}
			if (this.winnerSalvage == null)
			{
				this.winnerSalvage = new TIResourcesCost();
			}
			this.winnerSalvage.SumCosts_NoDuration(tiresourcesCost2);
			this.singleAssetRecords.RemoveAll((CombatRecord.SingleAssetCombatRecord x) => x.asset == ship);
			this.singleAssetRecords.Add(new CombatRecord.SingleAssetCombatRecord
			{
				faction = ship.faction,
				assetName = ship.GetDisplayName(GameControl.control.activePlayer),
				outcome = SingleAssetCombatOutcome.Destroyed,
				fled = false,
				asset = ship,
				killer = killer,
				killerWeaponTemplateName = (((killerWeapon != null) ? killerWeapon.dataName : null) ?? string.Empty),
				assetSummary = ship.template.quickSummary(ship.isAlien && !GameControl.control.activePlayer.finishedProjectNames.Contains("Project_TheirWarships"), ship, false, false, false)
			});
			List<string> list = new List<string> { "AlienMothership", "AlienTitan", "Titan" };
			if (!GameControl.control.skirmishMode && killer != null)
			{
				TIFactionState ref_faction = killer.ref_faction;
				if (ref_faction != null && ref_faction.isActivePlayer && killer.isSpaceShipState && killer.ref_ship.hull.simpleHull && list.Contains(ship.hull.dataName))
				{
					killer.ref_faction.UnlockAchievement("exofighterWin");
				}
			}
		}

		// Token: 0x060042E0 RID: 17120 RVA: 0x001B0D08 File Offset: 0x001AEF08
		public CombatRecord Copy()
		{
			TIResourcesCost tiresourcesCost = null;
			if (this.winnerSalvage != null)
			{
				tiresourcesCost = new TIResourcesCost(this.winnerSalvage);
			}
			List<CombatRecord.SingleAssetCombatRecord> list = null;
			if (this.singleAssetRecords != null)
			{
				list = this.singleAssetRecords.ToList<CombatRecord.SingleAssetCombatRecord>();
			}
			return new CombatRecord
			{
				combatName = this.combatName,
				faction1 = this.faction1,
				faction2 = this.faction2,
				fleet1Name = this.fleet1Name,
				fleet2Name = this.fleet2Name,
				habName = this.habName,
				winnerSalvage = tiresourcesCost,
				singleAssetRecords = list
			};
		}

		// Token: 0x040027A8 RID: 10152
		public string combatName;

		// Token: 0x040027A9 RID: 10153
		public TIFactionState faction1;

		// Token: 0x040027AA RID: 10154
		public TIFactionState faction2;

		// Token: 0x040027AB RID: 10155
		public string fleet1Name;

		// Token: 0x040027AC RID: 10156
		public string fleet2Name;

		// Token: 0x040027AD RID: 10157
		public string habName;

		// Token: 0x040027AE RID: 10158
		public TIResourcesCost winnerSalvage;

		// Token: 0x040027AF RID: 10159
		public List<CombatRecord.SingleAssetCombatRecord> singleAssetRecords;

		// Token: 0x02000F1D RID: 3869
		public struct SingleAssetCombatRecord
		{
			// Token: 0x04005C09 RID: 23561
			public TIFactionState faction;

			// Token: 0x04005C0A RID: 23562
			public string assetName;

			// Token: 0x04005C0B RID: 23563
			public SingleAssetCombatOutcome outcome;

			// Token: 0x04005C0C RID: 23564
			public TIGameState asset;

			// Token: 0x04005C0D RID: 23565
			public bool fled;

			// Token: 0x04005C0E RID: 23566
			public string assetSummary;

			// Token: 0x04005C0F RID: 23567
			public TIGameState killer;

			// Token: 0x04005C10 RID: 23568
			public string killerWeaponTemplateName;
		}
	}
}
