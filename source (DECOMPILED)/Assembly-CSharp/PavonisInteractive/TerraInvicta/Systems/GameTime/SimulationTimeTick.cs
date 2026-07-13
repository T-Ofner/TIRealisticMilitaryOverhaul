using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using PavonisInteractive.TerraInvicta.Systems.UI;
using PavonisInteractive.TerraInvicta.Tasks;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.GameTime
{
	// Token: 0x020009A4 RID: 2468
	[UpdateInGroup(typeof(PipelineStages.InputProcessStage))]
	public class SimulationTimeTick : ComponentSystem
	{
		// Token: 0x06005CF6 RID: 23798 RVA: 0x002BD010 File Offset: 0x002BB210
		protected override void OnStartRunning()
		{
			this.promptQueue = GameStateManager.PromptQueue();
			this.missionPhase = GameStateManager.MissionPhase();
			this.factionPlanner = GameObject.Find("AIObject").GetComponent<AIDailyFactionPlanner>();
			this.spaceCombat = GameControl.spaceCombat;
			this.precombatController = World.Active.GetExistingManager<CanvasManager>().PrecombatControllerCanvas as PrecombatController;
		}

		// Token: 0x06005CF7 RID: 23799 RVA: 0x002BD070 File Offset: 0x002BB270
		protected override void OnUpdate()
		{
			if (GameControl.solarSystem.enabled)
			{
				this.promptQueue.HandlePrompts();
				if (Input.anyKey)
				{
					this.anyKeyTimer = 0f;
				}
				else if (this.gameTime.Paused && !this.missionPhase.phaseActive)
				{
					this.anyKeyTimer += Time.deltaTime;
					if (this.anyKeyTimer >= 15f)
					{
						this.factionPlanner.IdleAIPlanning();
						this.anyKeyTimer = 0f;
					}
				}
				if (this.spaceCombat.HasActiveState())
				{
					return;
				}
				if (this.precombatController.Canvas.enabled)
				{
					return;
				}
				using (IEnumerator<TISpaceCombatState> enumerator = GameStateManager.IterateByClass<TISpaceCombatState>(false).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						TISpaceCombatState tispaceCombatState = enumerator.Current;
						this.spaceCombat.SetCombat(tispaceCombatState);
						tispaceCombatState.StartCombatFromStrategyLayer();
						return;
					}
				}
				if (TISpaceFleetState.fleetsWaitingToInitiateCombat.Count > 0)
				{
					TISpaceFleetState.fleetsWaitingToInitiateCombat.First<TISpaceFleetState>().FinishWaitingToInitiateCombat();
					return;
				}
				if (this.promptQueue.anyActivePlayerBlocking)
				{
					this.gameTime.Pause();
					return;
				}
				float num = this.gameTime.currentSpeed * Time.deltaTime;
				if ((double)Math.Abs(num) > 0.001)
				{
					float deltaTime = this.gameTime.GetDeltaTime(num);
					this.gameTime.UpdateTime(deltaTime);
				}
				this.gameTime.UpdateEvents();
				return;
			}
			else if (TIGlobalValuesState.isSpaceCombatEnabled)
			{
				float num2 = this.gameTime.currentSpeed * Time.deltaTime;
				if ((double)Math.Abs(num2) > 0.001)
				{
					this.gameTime.UpdateTime(num2);
				}
				this.gameTime.UpdateCombatEvents();
			}
		}

		// Token: 0x04004239 RID: 16953
		[Inject]
		private GameTimeManager gameTime;

		// Token: 0x0400423A RID: 16954
		private float anyKeyTimer;

		// Token: 0x0400423B RID: 16955
		private AIDailyFactionPlanner factionPlanner;

		// Token: 0x0400423C RID: 16956
		private TIPromptQueueState promptQueue;

		// Token: 0x0400423D RID: 16957
		private TIMissionPhaseState missionPhase;

		// Token: 0x0400423E RID: 16958
		private SpaceCombatManager spaceCombat;

		// Token: 0x0400423F RID: 16959
		private PrecombatController precombatController;
	}
}
