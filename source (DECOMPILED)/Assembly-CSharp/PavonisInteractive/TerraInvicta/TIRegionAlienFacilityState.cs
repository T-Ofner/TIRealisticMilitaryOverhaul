using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000768 RID: 1896
	public class TIRegionAlienFacilityState : TIRegionAlienAssetState
	{
		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06003980 RID: 14720 RVA: 0x00153613 File Offset: 0x00151813
		// (set) Token: 0x06003981 RID: 14721 RVA: 0x0015361B File Offset: 0x0015181B
		public bool built { get; private set; }

		// Token: 0x06003982 RID: 14722 RVA: 0x00153624 File Offset: 0x00151824
		public override bool Extant()
		{
			return this.built;
		}

		// Token: 0x06003983 RID: 14723 RVA: 0x0015362C File Offset: 0x0015182C
		public override string GetIconResourcePath(TIFactionState faction)
		{
			return TemplateManager.global.pathGeoscapeAlienFacility;
		}

		// Token: 0x06003984 RID: 14724 RVA: 0x00153638 File Offset: 0x00151838
		public override string GetIllustrationPath(TIFactionState faction)
		{
			return TemplateManager.global.illus_alienFacility;
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06003985 RID: 14725 RVA: 0x00153644 File Offset: 0x00151844
		public override bool isRegionAlienFacility
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06003986 RID: 14726 RVA: 0x00153647 File Offset: 0x00151847
		public override TIRegionAlienFacilityState ref_alienFacility
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06003987 RID: 14727 RVA: 0x0015364C File Offset: 0x0015184C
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
				this.built = false;
				this.gameStateSubjectCreated = true;
				if (TemplateManager.global.debug_advancedFactionStart && region.templateName == "RockyMountains")
				{
					this.built = true;
					this.currentHP = 80f;
				}
			}
		}

		// Token: 0x06003988 RID: 14728 RVA: 0x001536C0 File Offset: 0x001518C0
		public override void PostInitializationInit_4()
		{
			if (TemplateManager.global.debug_advancedFactionStart && this.built)
			{
				GameStateManager.AllFactions().ToList<TIFactionState>().ForEach(delegate(TIFactionState x)
				{
					x.SetIntel(this, 1f, null, false);
				});
			}
		}

		// Token: 0x06003989 RID: 14729 RVA: 0x001536F4 File Offset: 0x001518F4
		public void BuildFacility()
		{
			this.built = true;
			this.currentHP = 80f;
			foreach (TIFactionState tifactionState in GameStateManager.AllFactions())
			{
				if (tifactionState.IsAlienProxy || tifactionState.IsAlienFaction)
				{
					tifactionState.SetIntel(this, 1f, null, false);
				}
				else
				{
					tifactionState.SetIntel(this, 0f, null, false);
				}
			}
			GameControl.eventManager.TriggerEvent(new AlienRegionEntityUpdated(this, base.region), null, new object[] { base.region });
		}

		// Token: 0x0600398A RID: 14730 RVA: 0x00153780 File Offset: 0x00151980
		public void SightedByFaction(TIFactionState council)
		{
			GameControl.eventManager.TriggerEvent(new AlienRegionEntityUpdated(this, base.region), null, new object[] { this, base.region });
			if (council.proAlien)
			{
				council.CompleteMilestone(CampaignMilestone.AlienInfrastructureExists);
				if (council.veryProAlien)
				{
					council.CompleteMilestone(CampaignMilestone.AlienDiplomacy);
				}
			}
			if (council.GetObjectivesByStatus(ObjectiveStatus.Unlocked).Any<TIObjectiveTemplate>((TIObjectiveTemplate x) => x.targetMissionTarget == ObjectiveMissionTargetType.Abductions))
			{
				base.region.alienActivity.ActivitySightedByFaction(council, TIFactionState.abductionsMission, null, null, null);
			}
			else if (council.GetObjectivesByStatus(ObjectiveStatus.Unlocked).Any<TIObjectiveTemplate>((TIObjectiveTemplate x) => x.targetMissionTarget == ObjectiveMissionTargetType.EnthrallMission))
			{
				base.region.alienActivity.ActivitySightedByFaction(council, TIFactionState.enthrallPublicMission, null, null, null);
			}
			TINotificationQueueState.LogAlienFacilityDetected(council, base.region.alienFacility);
		}

		// Token: 0x0600398B RID: 14731 RVA: 0x00153876 File Offset: 0x00151A76
		public override float GetArmyAssaultDefenseScore()
		{
			return 4.5f + ((base.region.terrain == TerrainType.Rugged) ? 1.5f : 0f);
		}

		// Token: 0x0600398C RID: 14732 RVA: 0x00153898 File Offset: 0x00151A98
		public override string ResolveAssault(TIGameState assaultingState, TIFactionState assaultingFaction, TIMissionOutcome outcome)
		{
			string empty = string.Empty;
			GameControl.eventManager.TriggerEvent(new TIGameStateAttacking(this), null, new object[] { assaultingState });
			GameControl.eventManager.TriggerEvent(new AlienFacilityDamaged(this), null, new object[] { this });
			if (outcome >= TIMissionOutcome.Success)
			{
				this.built = false;
				int num = (int)((float)base.region.abductions * TemplateManager.global.abductionsCancelledFactorOnFacilityAssault * (float)((outcome == TIMissionOutcome.CriticalSuccess) ? 2 : 1));
				float num2 = TemplateManager.global.exoticsFromAlienFacilityRaid * TIUtilities.RandomRange(0.75f, 1.25f) * (float)((outcome == TIMissionOutcome.CriticalSuccess) ? 2 : 1);
				TINotificationQueueState.LogAlienFacilityAssaulted(assaultingState, assaultingFaction, this, num2, num);
				if (assaultingFaction != null && (assaultingState.ref_councilor == assaultingState || assaultingState.ref_army == assaultingState))
				{
					foreach (CampaignMilestone campaignMilestone in this.CampaignMilestonesGrantedOnCapture(assaultingFaction, outcome))
					{
						assaultingFaction.CompleteMilestone(campaignMilestone);
					}
					assaultingFaction.AddToCurrentResource(num2, FactionResource.Exotics, false, "Alien Facility Assault");
				}
				if (!assaultingState.isCouncilorState)
				{
					this.ref_faction.GainFactionHate(assaultingFaction, TemplateManager.global.factionHateForDestroyAlienFacility, false, "Alien Facility Assault", true);
				}
				base.region.ConductAbductions(this.ref_faction, -num);
				this.OnDestruction();
			}
			else if (outcome == TIMissionOutcome.Failure)
			{
				this.currentHP = Mathf.Clamp(this.currentHP - TIUtilities.RandomFloatValue() * 10f, 1f, 80f);
			}
			return empty;
		}

		// Token: 0x0600398D RID: 14733 RVA: 0x00153A2C File Offset: 0x00151C2C
		public bool Bombed(TISpaceFleetState fleet, float damageValue)
		{
			this.currentHP -= damageValue;
			if (damageValue > 0f)
			{
				GameControl.eventManager.TriggerEvent(new AlienFacilityDamaged(this), null, new object[] { this });
			}
			if (this.currentHP <= 0f)
			{
				this.built = false;
				TINotificationQueueState.LogAlienFacilityBombed(fleet, this);
				this.OnDestruction();
				this.ref_faction.GainFactionHate(fleet.faction, TemplateManager.global.factionHateForDestroyAlienFacility, false, "Alien Facility Bombed", true);
				return true;
			}
			return false;
		}

		// Token: 0x0600398E RID: 14734 RVA: 0x00153AB0 File Offset: 0x00151CB0
		public void OnDestruction()
		{
			TIFactionState[] array = GameStateManager.AllFactions();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ExpireIntel(this, true);
			}
			foreach (TIArmyState tiarmyState in base.region.armies)
			{
				using (List<OperationData>.Enumerator enumerator2 = tiarmyState.currentOperations.ToList<OperationData>().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.target == this)
						{
							tiarmyState.ClearOperations();
						}
					}
				}
			}
			GameControl.eventManager.TriggerEvent(new AlienRegionEntityUpdated(this, base.region), null, new object[] { base.region });
		}

		// Token: 0x0600398F RID: 14735 RVA: 0x00153B98 File Offset: 0x00151D98
		public override List<CampaignMilestone> CampaignMilestonesGrantedOnCapture(TIFactionState capturingFaction, TIMissionOutcome outcome)
		{
			List<CampaignMilestone> list = new List<CampaignMilestone>();
			if (outcome >= TIMissionOutcome.Success)
			{
				list.Add(CampaignMilestone.AccessAlienTech);
				if (TIEffectsState.CheckForAnyEffectInContext(Context.ManyAliensOnEarth, this.ref_faction))
				{
					list.Add(CampaignMilestone.AccessSalamanderCorpus);
					if (capturingFaction.CanDetectAlien && TIUtilities.RandomFloatValue() <= 0.5f)
					{
						list.Add(CampaignMilestone.AccessHydraCorpus);
					}
				}
			}
			if (outcome >= TIMissionOutcome.CriticalSuccess && TIEffectsState.CheckForAnyEffectInContext(Context.ManyAliensOnEarth, this.ref_faction))
			{
				list.Add(CampaignMilestone.AccessLiveSalamander);
				if (capturingFaction.CanCaptureAlien && TIUtilities.RandomFloatValue() <= 0.5f)
				{
					list.Add(CampaignMilestone.AccessLiveHydra);
				}
				else if (capturingFaction.CanDetectAlien)
				{
					list.Add(CampaignMilestone.AccessHydraCorpus);
				}
			}
			return list;
		}

		// Token: 0x040024F3 RID: 9459
		private const int maxHP = 80;

		// Token: 0x040024F4 RID: 9460
		public float currentHP;
	}
}
