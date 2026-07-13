using System;
using System.Linq;
using PavonisInteractive.TerraInvicta.GamePlayScript.Systems;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using PavonisInteractive.TerraInvicta.Tasks;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta.Systems.PeriodicUpdates
{
	// Token: 0x0200099C RID: 2460
	[UpdateInGroup(typeof(PipelineStages.SimulationStage))]
	public class FactionPeriodicUpdate : StrategyLayerComponentSystem
	{
		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x06005C97 RID: 23703 RVA: 0x002BAD8E File Offset: 0x002B8F8E
		// (set) Token: 0x06005C98 RID: 23704 RVA: 0x002BAD96 File Offset: 0x002B8F96
		public AIDailyFactionPlanner factionPlanner { get; private set; }

		// Token: 0x06005C99 RID: 23705 RVA: 0x002BADA0 File Offset: 0x002B8FA0
		public override void Initialize()
		{
			this.daily0000Condition = GameTimeCondition.Daily0000(this.gameTime.Now);
			this.daily0300Condition = GameTimeCondition.Daily0300(this.gameTime.Now);
			this.daily0600Condition = GameTimeCondition.Daily0600(this.gameTime.Now);
			this.daily0900Condition = GameTimeCondition.Daily0900(this.gameTime.Now);
			this.daily1500Condition = GameTimeCondition.Daily1500(this.gameTime.Now);
			this.daily1800Condition = GameTimeCondition.Daily1800(this.gameTime.Now);
			this.daily2100Condition = GameTimeCondition.Daily2100(this.gameTime.Now);
			this.daily2300Condition = GameTimeCondition.Daily2300(this.gameTime.Now);
			this.monthlyCondition = GameTimeCondition.Monthly(this.gameTime.Now);
			this.midMonthlyCondition = GameTimeCondition.MidMonthly(this.gameTime.Now);
			this.global = GameStateManager.GlobalValues();
			this.factionStates = GameStateManager.AllFactions();
			this.factionPlanner = AIDailyFactionPlanner.singleton;
			this.factionPlanner.Initialize();
		}

		// Token: 0x06005C9A RID: 23706 RVA: 0x002BAEB8 File Offset: 0x002B90B8
		protected override void OnUpdate()
		{
			if (this.daily0000Condition.Satisfied(this.gameTime.Now))
			{
				this.OnDaily0000Update();
			}
			if (this.daily0300Condition.Satisfied(this.gameTime.Now))
			{
				this.OnDaily0300Update();
			}
			if (this.daily0600Condition.Satisfied(this.gameTime.Now))
			{
				this.OnDaily0600Update();
			}
			if (this.daily0900Condition.Satisfied(this.gameTime.Now))
			{
				this.OnDaily0900Update();
			}
			if (this.daily1500Condition.Satisfied(this.gameTime.Now))
			{
				this.OnDaily1500Update();
			}
			if (this.daily1800Condition.Satisfied(this.gameTime.Now))
			{
				this.OnDaily1800Update();
			}
			if (this.daily2100Condition.Satisfied(this.gameTime.Now))
			{
				this.OnDaily2100Update();
			}
			if (this.daily2300Condition.Satisfied(this.gameTime.Now))
			{
				this.OnDaily2300Update();
			}
			if (this.monthlyCondition.Satisfied(this.gameTime.Now))
			{
				this.OnMonthlyUpdate();
				return;
			}
			if (this.midMonthlyCondition.Satisfied(this.gameTime.Now))
			{
				this.OnMidMonthlyUpdate();
			}
		}

		// Token: 0x06005C9B RID: 23707 RVA: 0x002BAFF4 File Offset: 0x002B91F4
		private void OnDaily0000Update()
		{
			GameStateManager.Time().AddDayToCampaign();
			for (int i = 0; i < this.factionStates.Length; i++)
			{
				this.factionStates[i].Daily0000FactionUpdate();
			}
			this.factionPlanner.FactionOperations0000();
		}

		// Token: 0x06005C9C RID: 23708 RVA: 0x002BB036 File Offset: 0x002B9236
		private void OnDaily0300Update()
		{
			this.factionPlanner.FactionOperations(true);
		}

		// Token: 0x06005C9D RID: 23709 RVA: 0x002BB044 File Offset: 0x002B9244
		private void OnDaily0600Update()
		{
			this.factionPlanner.FactionOperations(true);
		}

		// Token: 0x06005C9E RID: 23710 RVA: 0x002BB052 File Offset: 0x002B9252
		private void OnDaily0900Update()
		{
			this.factionPlanner.FactionOperations(true);
		}

		// Token: 0x06005C9F RID: 23711 RVA: 0x002BB060 File Offset: 0x002B9260
		private void OnDaily1500Update()
		{
			this.factionPlanner.FactionOperations(false);
		}

		// Token: 0x06005CA0 RID: 23712 RVA: 0x002BB06E File Offset: 0x002B926E
		private void OnDaily1800Update()
		{
			this.factionPlanner.FactionOperations(false);
		}

		// Token: 0x06005CA1 RID: 23713 RVA: 0x002BB07C File Offset: 0x002B927C
		private void OnDaily2100Update()
		{
			this.factionPlanner.FactionOperations(false);
		}

		// Token: 0x06005CA2 RID: 23714 RVA: 0x002BB08A File Offset: 0x002B928A
		private void OnDaily2300Update()
		{
			this.factionPlanner.FactionOperations(false);
		}

		// Token: 0x06005CA3 RID: 23715 RVA: 0x002BB098 File Offset: 0x002B9298
		private void OnAnnualUpdate()
		{
			foreach (TIOrbitState tiorbitState in GameStateManager.AllOrbits())
			{
				if (tiorbitState.destroyedAssets > 0)
				{
					if (tiorbitState.destroyedAssets < 5)
					{
						if (TIUtilities.RandomFloatValue() < 0.25f)
						{
							tiorbitState.destroyedAssets--;
						}
					}
					else
					{
						tiorbitState.destroyedAssets *= (int)TIUtilities.RandomRange(0.85f, 1f);
					}
				}
			}
		}

		// Token: 0x06005CA4 RID: 23716 RVA: 0x002BB108 File Offset: 0x002B9308
		private void OnMonthlyUpdate()
		{
			this.global.MonthlyGlobalEnvironmentalChanges();
			GameStateManager.Effects().GlobalCheckForRemoveEffects();
			foreach (TIFactionState tifactionState in this.factionStates.ToList<TIFactionState>().Shuffle<TIFactionState>())
			{
				tifactionState.MonthlyFactionUpdate();
			}
			GameControl.eventManager.TriggerEvent(new RecruitListsUpdated(), null, Array.Empty<object>());
			this.global.NarrativeEventsMonthlyUpdate();
			if (this.gameTime.currentTime.month == 1)
			{
				this.OnAnnualUpdate();
			}
		}

		// Token: 0x06005CA5 RID: 23717 RVA: 0x002BB1B0 File Offset: 0x002B93B0
		private void OnMidMonthlyUpdate()
		{
			GameStateManager.Effects().GlobalCheckForRemoveEffects();
			foreach (TIFactionState tifactionState in this.factionStates.ToList<TIFactionState>().Shuffle<TIFactionState>())
			{
				tifactionState.MidMonthlyUpdate();
			}
			this.global.CleanUpOrgs();
		}

		// Token: 0x04004208 RID: 16904
		[Inject]
		private GameTimeManager gameTime;

		// Token: 0x04004209 RID: 16905
		private GameTimeCondition daily0000Condition;

		// Token: 0x0400420A RID: 16906
		private GameTimeCondition daily0300Condition;

		// Token: 0x0400420B RID: 16907
		private GameTimeCondition daily0600Condition;

		// Token: 0x0400420C RID: 16908
		private GameTimeCondition daily0900Condition;

		// Token: 0x0400420D RID: 16909
		private GameTimeCondition daily1500Condition;

		// Token: 0x0400420E RID: 16910
		private GameTimeCondition daily1800Condition;

		// Token: 0x0400420F RID: 16911
		private GameTimeCondition daily2100Condition;

		// Token: 0x04004210 RID: 16912
		private GameTimeCondition daily2300Condition;

		// Token: 0x04004211 RID: 16913
		private GameTimeCondition monthlyCondition;

		// Token: 0x04004212 RID: 16914
		private GameTimeCondition midMonthlyCondition;

		// Token: 0x04004213 RID: 16915
		private TIGlobalValuesState global;

		// Token: 0x04004214 RID: 16916
		private TIFactionState[] factionStates;

		// Token: 0x02001329 RID: 4905
		public struct FactionGroup
		{
			// Token: 0x04006E75 RID: 28277
			public readonly int Length;

			// Token: 0x04006E76 RID: 28278
			public ComponentDataArray<Faction> Faction;
		}
	}
}
