using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000771 RID: 1905
	public class TIRegionXenoformingState : TIRegionAlienAssetState
	{
		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06003AD0 RID: 15056 RVA: 0x0015AB86 File Offset: 0x00158D86
		// (set) Token: 0x06003AD1 RID: 15057 RVA: 0x0015AB8E File Offset: 0x00158D8E
		public float xenoformingLevel { get; protected set; }

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06003AD2 RID: 15058 RVA: 0x0015AB97 File Offset: 0x00158D97
		public override bool isRegionXenoformingState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06003AD3 RID: 15059 RVA: 0x0015AB9A File Offset: 0x00158D9A
		public override TIRegionXenoformingState ref_xenoforming
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06003AD4 RID: 15060 RVA: 0x0015ABA0 File Offset: 0x00158DA0
		public void InitWithRegionState(TIRegionState region)
		{
			if (!this.gameStateSubjectCreated)
			{
				if (region.template == null)
				{
					return;
				}
				this.templateName = region.template.dataName;
				base.region = region;
				this.xenoformingLevel = 0f;
				this.gameStateSubjectCreated = true;
				if (TemplateManager.global.debug_advancedFactionStart)
				{
					if (region.templateName == "Texas")
					{
						this.xenoformingLevel = 30f;
					}
					if (region.templateName == "MexicoCity")
					{
						this.xenoformingLevel = TIRegionXenoformingState.autodetectThreshold;
					}
					if (region.templateName == "RockyMountains")
					{
						this.xenoformingLevel = 55f;
					}
					if (region.templateName == "Monterrey")
					{
						this.xenoformingLevel = 99.5f;
					}
					if (region.templateName == "Texas")
					{
						this.xenoformingLevel = 99.9f;
					}
				}
			}
		}

		// Token: 0x06003AD5 RID: 15061 RVA: 0x0015AC8C File Offset: 0x00158E8C
		public override void PostInitializationInit_4()
		{
			this.spreadToAdjacentThreshold = (int)Mathf.Clamp(Mathf.Pow(base.region.area_km2, 0.7f) / 250f, 50f, 70f);
			if (base.region.terrain == TerrainType.Rugged)
			{
				this.spreadToAdjacentThreshold += 10;
			}
		}

		// Token: 0x06003AD6 RID: 15062 RVA: 0x0015ACE7 File Offset: 0x00158EE7
		public override string GetIconResourcePath(TIFactionState faction)
		{
			if (this.xenoformingLevel < TIRegionXenoformingState.stage2Xenoforming)
			{
				return TemplateManager.global.pathGeoscapeXenoform1;
			}
			if (this.xenoformingLevel < TIRegionXenoformingState.stage3Xenoforming)
			{
				return TemplateManager.global.pathGeoscapeXenoform2;
			}
			return TemplateManager.global.pathGeoscapeXenoform3;
		}

		// Token: 0x06003AD7 RID: 15063 RVA: 0x0015AD23 File Offset: 0x00158F23
		public override string GetIllustrationPath(TIFactionState faction)
		{
			if (this.xenoformingLevel < TIRegionXenoformingState.stage2Xenoforming)
			{
				return TemplateManager.global.illus_xenoformingStage1;
			}
			if (this.xenoformingLevel < TIRegionXenoformingState.stage3Xenoforming)
			{
				return TemplateManager.global.illus_xenoformingStage2;
			}
			return TemplateManager.global.illus_xenoformingStage3;
		}

		// Token: 0x06003AD8 RID: 15064 RVA: 0x0015AD5F File Offset: 0x00158F5F
		public override string GetDestroyedIllustrationPath()
		{
			return TemplateManager.global.illus_assaultXenoforming;
		}

		// Token: 0x06003AD9 RID: 15065 RVA: 0x0015AD6B File Offset: 0x00158F6B
		public void ChangeXenoformingLevel(float byValue)
		{
			if (byValue != 0f)
			{
				this.xenoformingLevel += byValue;
				this.xenoformingLevel = Mathf.Max(0f, this.xenoformingLevel);
				this.UpdateIntel(byValue < 0f);
			}
		}

		// Token: 0x06003ADA RID: 15066 RVA: 0x0015ADA8 File Offset: 0x00158FA8
		public void SetXenoformingLevel(float toValue)
		{
			float xenoformingLevel = this.xenoformingLevel;
			this.xenoformingLevel = toValue;
			this.xenoformingLevel = Mathf.Max(0f, this.xenoformingLevel);
			if (xenoformingLevel != this.xenoformingLevel)
			{
				this.UpdateIntel(toValue < xenoformingLevel);
			}
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06003ADB RID: 15067 RVA: 0x0015ADEC File Offset: 0x00158FEC
		public string severityDescription
		{
			get
			{
				if (this.xenoformingLevel < TIRegionXenoformingState.stage2Xenoforming)
				{
					return Loc.T("TIRegionXenoformingState.description_light");
				}
				if (this.xenoformingLevel < TIRegionXenoformingState.stage3Xenoforming)
				{
					return Loc.T("TIRegionXenoformingState.description_heavy");
				}
				return Loc.T("TIRegionXenoformingState.description_severe");
			}
		}

		// Token: 0x06003ADC RID: 15068 RVA: 0x0015AE28 File Offset: 0x00159028
		public override bool Extant()
		{
			return this.xenoformingLevel > 0f;
		}

		// Token: 0x06003ADD RID: 15069 RVA: 0x0015AE38 File Offset: 0x00159038
		public void UpdateIntel(bool allowVanish)
		{
			if (!this.Extant())
			{
				TIFactionState[] array = GameStateManager.AllFactions();
				for (int i = 0; i < array.Length; i++)
				{
					array[i].ExpireIntel(this, true);
				}
				return;
			}
			foreach (TIFactionState tifactionState in GameStateManager.AllFactions())
			{
				if (tifactionState.IsAlienFaction)
				{
					tifactionState.SetIntel(this, 1f, this, false);
				}
				else
				{
					bool flag = !this.VisibleToFaction(tifactionState);
					if (allowVanish)
					{
						tifactionState.SetIntel(this, this.xenoformingLevel / 100f, this, false);
					}
					else
					{
						tifactionState.SetIntelIfValueHigher(this, this.xenoformingLevel / 100f, this);
					}
					if (flag && this.VisibleToFaction(tifactionState))
					{
						this.SightedByFaction(tifactionState, true);
					}
				}
			}
		}

		// Token: 0x06003ADE RID: 15070 RVA: 0x0015AEE8 File Offset: 0x001590E8
		public void DailyXenoformingGrowth()
		{
			if (this.xenoformingLevel >= TIRegionXenoformingState.spawnArmyValue)
			{
				List<TIMegafaunaArmyState> existingArmies = base.region.MegafaunaArmiesPresent().ConvertAll<TIMegafaunaArmyState>((TIArmyState x) => x.ref_megafaunaArmyState);
				foreach (TIMegafaunaArmyState timegafaunaArmyState in existingArmies)
				{
					if (this.xenoformingLevel > 0f)
					{
						this.xenoformingLevel -= timegafaunaArmyState.AttemptRepair(this.xenoformingLevel) * 0.5f;
					}
				}
				if (this.xenoformingLevel >= TIRegionXenoformingState.spawnArmyValue)
				{
					if (existingArmies.Count == 0)
					{
						this.SpawnMegafaunaArmy();
						this.ChangeXenoformingLevel(TIRegionXenoformingState.megafaunaSpawnCost);
					}
					else
					{
						existingArmies.ForEach(delegate(TIMegafaunaArmyState x)
						{
							x.bonusTechLevel += 0.1f / (float)existingArmies.Count;
						});
						if (!base.region.nation.alienNation)
						{
							base.region.ApplyDamageToRegion(TIUtilities.RandomRange(0.01f, 0.02f), null, null, false, false, true, false);
						}
						this.ChangeXenoformingLevel(TIRegionXenoformingState.megafaunaSpawnCost);
					}
				}
				foreach (TIFactionState tifactionState in GameStateManager.AllHumanFactions())
				{
					bool flag = !this.VisibleToFaction(tifactionState);
					tifactionState.SetIntel(this, 1f, this, false);
					if (flag && this.VisibleToFaction(tifactionState))
					{
						this.SightedByFaction(tifactionState, true);
					}
				}
				return;
			}
			if (TITimeState.Now().day % 7 == 0)
			{
				List<TIMegafaunaArmyState> list = base.region.MegafaunaArmiesPresent().ConvertAll<TIMegafaunaArmyState>((TIArmyState x) => x.ref_megafaunaArmyState);
				if (list.Count > 1)
				{
					list = list.OrderBy<TIMegafaunaArmyState, float>((TIMegafaunaArmyState x) => x.techLevel).ToList<TIMegafaunaArmyState>();
					TIMegafaunaArmyState timegafaunaArmyState2 = list.Last<TIMegafaunaArmyState>();
					list.Remove(list.Last<TIMegafaunaArmyState>());
					foreach (TIMegafaunaArmyState timegafaunaArmyState3 in list.ToList<TIMegafaunaArmyState>())
					{
						timegafaunaArmyState3.MergeWithOtherXenofauna(timegafaunaArmyState2);
					}
				}
			}
			if (this.Extant())
			{
				float num = 0.025f + TIUtilities.RandomFloatValue() / 25f;
				if (base.region.terrain == TerrainType.Rugged)
				{
					num /= 2f;
				}
				if (Mathf.Abs(base.region.latitude) > 50f)
				{
					num /= 2f;
				}
				if (base.region.hasAlienFacility)
				{
					num *= 2f;
				}
				num *= Mathf.Max(0.25f, GameStateManager.GlobalValues().earthAtmosphericCH4_ppm / 1.5f);
				num *= Mathf.Max(0.25f, GameStateManager.GlobalValues().earthAtmosphericCO2_ppm / 400f);
				this.ChangeXenoformingLevel(Mathf.Min(num, this.xenoformingLevel));
				if (this.xenoformingLevel >= (float)this.spreadToAdjacentThreshold && TIUtilities.RandomFloatValue() < 0.0005f * this.xenoformingLevel)
				{
					IEnumerable<TIRegionState> enumerable = from x in base.region.AdjacentRegions(false)
						where !x.xenoforming.Extant()
						select x;
					TIRegionState tiregionState = ((enumerable != null) ? enumerable.SelectRandomItem<TIRegionState>() : null);
					if (tiregionState == null)
					{
						return;
					}
					tiregionState.xenoforming.ChangeXenoformingLevel(TIUtilities.RandomFloatValue());
				}
			}
		}

		// Token: 0x06003ADF RID: 15071 RVA: 0x0015B280 File Offset: 0x00159480
		public void SpawnMegafaunaArmy()
		{
			TIMegafaunaArmyState timegafaunaArmyState = GameStateManager.CreateNewGameState<TIMegafaunaArmyState>();
			timegafaunaArmyState.SpawnArmy(base.region);
			TINotificationQueueState.LogAlienFaunaArmySpawned(timegafaunaArmyState);
			GameControl.eventManager.TriggerEvent(new NationDataUpdated(timegafaunaArmyState.currentNation), null, new object[] { timegafaunaArmyState.currentNation });
		}

		// Token: 0x06003AE0 RID: 15072 RVA: 0x0015B2CA File Offset: 0x001594CA
		public override bool VisibleToFaction(TIFactionState faction)
		{
			return this.xenoformingLevel >= TIRegionXenoformingState.stage3Xenoforming || (this.xenoformingLevel > 0f && faction != null && faction.SufficientIntel(this, (TIRegionXenoformingState.autodetectThreshold - (float)faction.alienInvestigations) / 100f));
		}

		// Token: 0x06003AE1 RID: 15073 RVA: 0x0015B309 File Offset: 0x00159509
		public void SightedByFaction(TIFactionState faction, bool triggerVisualUpdate)
		{
			if (triggerVisualUpdate)
			{
				GameControl.eventManager.TriggerEvent(new RegionXenoformingIntelUpdate(faction, base.region), null, new object[] { base.region });
			}
			TINotificationQueueState.LogXenoformingDetected(faction, this);
			faction.CompleteMilestone(CampaignMilestone.DetectXenoforming);
		}

		// Token: 0x06003AE2 RID: 15074 RVA: 0x0015B343 File Offset: 0x00159543
		public float AlienAttributeBonus()
		{
			return this.xenoformingLevel * TemplateManager.global.GetXenoformingAttributeBonusDifficultyScaling();
		}

		// Token: 0x06003AE3 RID: 15075 RVA: 0x0015B356 File Offset: 0x00159556
		public override float GetArmyAssaultDefenseScore()
		{
			return 2f + ((base.region.terrain == TerrainType.Rugged) ? 1f : 0f);
		}

		// Token: 0x06003AE4 RID: 15076 RVA: 0x0015B378 File Offset: 0x00159578
		public override string ResolveAssault(TIGameState assaultingState, TIFactionState assaultingfaction, TIMissionOutcome outcome)
		{
			float xenoformingLevel = this.xenoformingLevel;
			if (outcome >= TIMissionOutcome.Success)
			{
				if (assaultingState.isArmyState)
				{
					TIArmyState ref_army = assaultingState.ref_army;
					float num = ref_army.adjustedTechLevel * ref_army.strength;
					num += TIEffectsState.SumEffectsModifiers(Context.XenoformingDestructionStrength, assaultingState.ref_faction, num, null);
					float num2 = 1f - num / 10f;
					num2 *= ((outcome == TIMissionOutcome.CriticalSuccess) ? 0.5f : 1f);
					this.SetXenoformingLevel(this.xenoformingLevel * num2);
				}
				else if (assaultingState.isCouncilorState)
				{
					float num3 = -20f - TIUtilities.RandomFloatValue() * 20f;
					num3 += TIEffectsState.SumEffectsModifiers(Context.XenoformingDestructionStrength, assaultingState.ref_faction, num3, null);
					num3 *= (float)((outcome == TIMissionOutcome.CriticalSuccess) ? 2 : 1);
					num3 /= TIMissionPhaseState.phasesPerMonth;
					this.ChangeXenoformingLevel(num3);
					if (outcome == TIMissionOutcome.CriticalSuccess)
					{
						base.region.ConductAbductions(this.ref_faction, -1);
					}
				}
			}
			this.UpdateIntel(true);
			GameControl.eventManager.TriggerEvent(new AlienRegionEntityUpdated(this, base.region), null, new object[] { this });
			GameControl.eventManager.TriggerEvent(new TIGameStateAttacking(this), null, new object[] { assaultingState });
			GameControl.eventManager.TriggerEvent(new XenoformingDamaged(this), null, new object[] { this });
			if (this.xenoformingLevel > 0f)
			{
				float num4 = Mathf.Min(0.99f, -((this.xenoformingLevel - xenoformingLevel) / xenoformingLevel));
				return Loc.T("UI.Notifications.XenoformingChange", new object[] { num4.ToPercent("P0") });
			}
			GameControl.eventManager.TriggerEvent(new XenoformingDestroyed(this), null, new object[] { this });
			return Loc.T("UI.Notifications.XenoformingKilled");
		}

		// Token: 0x06003AE5 RID: 15077 RVA: 0x0015B520 File Offset: 0x00159720
		public override List<CampaignMilestone> CampaignMilestonesGrantedOnCapture(TIFactionState faction, TIMissionOutcome outcome)
		{
			return new List<CampaignMilestone> { CampaignMilestone.DestroyXenoforming };
		}

		// Token: 0x0400253E RID: 9534
		public static readonly float spawnArmyValue = 100f;

		// Token: 0x0400253F RID: 9535
		public static readonly float stage3Xenoforming = 75f;

		// Token: 0x04002540 RID: 9536
		public static readonly float stage2Xenoforming = 30f;

		// Token: 0x04002541 RID: 9537
		public static readonly float autodetectThreshold = 65f;

		// Token: 0x04002542 RID: 9538
		public static readonly float megafaunaSpawnCost = -50f;

		// Token: 0x04002543 RID: 9539
		private int spreadToAdjacentThreshold;
	}
}
