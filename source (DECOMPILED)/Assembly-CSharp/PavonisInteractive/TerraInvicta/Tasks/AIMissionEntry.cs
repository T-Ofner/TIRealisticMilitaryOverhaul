using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000928 RID: 2344
	public class AIMissionEntry
	{
		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06005991 RID: 22929 RVA: 0x002930F4 File Offset: 0x002912F4
		public TIFactionState faction
		{
			get
			{
				TICouncilorState ticouncilorState = this.councilor;
				if (ticouncilorState == null)
				{
					return null;
				}
				return ticouncilorState.faction;
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06005992 RID: 22930 RVA: 0x00293107 File Offset: 0x00291307
		public float estimatedFinalSuccessChance
		{
			get
			{
				return (this.successChanceLow + this.successChanceHigh) / 2f;
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06005993 RID: 22931 RVA: 0x0029311C File Offset: 0x0029131C
		public bool FailureIsOk
		{
			get
			{
				return this.mission.targetEffects.Any<TIMissionEffect>((TIMissionEffect x) => x is TIMissionEffect_Dominate);
			}
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06005994 RID: 22932 RVA: 0x00293152 File Offset: 0x00291352
		public bool isTooRisky
		{
			get
			{
				return this.successChanceHigh < this.acceptableMinimumSuccess && !this.FailureIsOk;
			}
		}

		// Token: 0x06005995 RID: 22933 RVA: 0x00293170 File Offset: 0x00291370
		public AIMissionEntry(AICouncilorMissionPlanner planner, TIMissionTemplate mission_, TICouncilorState councilor_, TIGameState target_, float riskAversion, List<TIMissionTemplate> requiredMissions, List<TIMissionTemplate> missingRequiredMissions, bool objective_, float campaignDuration_years, List<CampaignMilestone> desiredMilestones, bool huntingForAlienActivity, float huntAbility, List<TIFactionState> warFactions, TIRegionState recentAlienSite, float timeSinceAlienSite_days, float availableResource, bool capturingNeutralNations, float basePayoff = -1f)
		{
			this.mission = mission_;
			this.target = target_;
			this.councilor = councilor_;
			this.objective = objective_;
			this.sliderSteps = this.councilor.CurrentMaxSliderSteps(this.mission, 1f);
			float num = (this.mission.hasCost ? (availableResource * 0.333f / this.councilor.faction.GetCurrentResourceAmount(this.mission.cost.resourceType)) : 1f);
			this.maxAffordableSliderSteps = this.councilor.CurrentMaxSliderSteps(this.mission, num);
			this.acceptableMinimumSuccess = 0.4f * riskAversion - Mathf.Min(this.payoff / 80000f, 0.2f);
			if (!this.objective)
			{
				this.acceptableMinimumSuccess = Mathf.Max(this.acceptableMinimumSuccess, 0.15f);
				if (campaignDuration_years < 0.25f)
				{
					this.acceptableMinimumSuccess += 0.5f - campaignDuration_years * 2f;
				}
			}
			this.successChanceLow = this.mission.resolutionMethod.GetSuccessChance(this.mission, this.councilor, this.target, 0f, false);
			if (this.maxAffordableSliderSteps > 0)
			{
				float cost = this.mission.cost.GetCost((float)this.maxAffordableSliderSteps, this.councilor, null);
				this.successChanceHigh = this.mission.resolutionMethod.GetSuccessChance(this.mission, this.councilor, this.target, cost, false);
			}
			else
			{
				this.successChanceHigh = this.successChanceLow;
			}
			this.payoff = basePayoff;
			if (this.payoff < 0f)
			{
				this.payoff = planner.GetPayoffForMissionTarget(this.councilor.faction, this.mission, this.councilor, this.target, requiredMissions, missingRequiredMissions, null, desiredMilestones, campaignDuration_years, huntingForAlienActivity, huntAbility, warFactions, recentAlienSite, timeSinceAlienSite_days, capturingNeutralNations);
			}
			if (this.payoff >= 200000f)
			{
				this.payoff *= 1f;
			}
			this.payoff = Mathf.Pow(this.payoff, 1f);
			float num2 = 1f - this.estimatedFinalSuccessChance;
			this.expectedUtility = this.payoff * this.estimatedFinalSuccessChance * (1f - num2 * (2f * riskAversion - 1f));
		}

		// Token: 0x06005996 RID: 22934 RVA: 0x002933C7 File Offset: 0x002915C7
		public AIMissionEntry()
		{
		}

		// Token: 0x0400406B RID: 16491
		private const float extraCarefulAIDuration_years = 0.25f;

		// Token: 0x0400406C RID: 16492
		public TICouncilorState councilor;

		// Token: 0x0400406D RID: 16493
		public TIMissionTemplate mission;

		// Token: 0x0400406E RID: 16494
		public TIGameState target;

		// Token: 0x0400406F RID: 16495
		public int sliderSteps;

		// Token: 0x04004070 RID: 16496
		public float payoff;

		// Token: 0x04004071 RID: 16497
		public float expectedUtility;

		// Token: 0x04004072 RID: 16498
		public float acceptableMinimumSuccess;

		// Token: 0x04004073 RID: 16499
		public float successChanceHigh;

		// Token: 0x04004074 RID: 16500
		public float successChanceLow;

		// Token: 0x04004075 RID: 16501
		public float finalSuccessChance;

		// Token: 0x04004076 RID: 16502
		public bool objective;

		// Token: 0x04004077 RID: 16503
		public int maxAffordableSliderSteps;

		// Token: 0x04004078 RID: 16504
		public bool finalized;
	}
}
