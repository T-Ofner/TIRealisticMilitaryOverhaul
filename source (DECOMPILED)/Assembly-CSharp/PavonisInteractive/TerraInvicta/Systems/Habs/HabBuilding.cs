using System;
using PavonisInteractive.TerraInvicta.Components;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta.Systems.Habs
{
	// Token: 0x0200099F RID: 2463
	[UpdateInGroup(typeof(PipelineStages.SimulationStage))]
	public class HabBuilding : StrategyLayerComponentSystem, IHabBuilder
	{
		// Token: 0x06005CB5 RID: 23733 RVA: 0x002BC1EC File Offset: 0x002BA3EC
		public override void Initialize()
		{
			base.Initialize();
			this.oldNow = default(DateTime);
		}

		// Token: 0x06005CB6 RID: 23734 RVA: 0x002BC200 File Offset: 0x002BA400
		protected override void OnUpdate()
		{
			DateTime dateTime = TITimeState.SystemNow();
			if (dateTime.Day != this.oldNow.Day || this.oldNow == default(DateTime))
			{
				for (int i = 0; i < this.habBuilds.Length; i++)
				{
					if (!(this.habBuilds.Hab[i] == null))
					{
						TIHabState hab = this.habBuilds.Hab[i].hab;
						if (!(hab == null) && hab.sectors != null)
						{
							this.habBuilds.Hab[i].notBuilding = true;
							for (int j = 0; j < hab.sectors.Count; j++)
							{
								TISectorState tisectorState = hab.sectors[j];
								for (int k = 0; k < tisectorState.habModules.Count; k++)
								{
									TIHabModuleState tihabModuleState = tisectorState.habModules[k];
									if (!tihabModuleState.constructionCompleted)
									{
										if (tihabModuleState.completionDate > dateTime)
										{
											this.habBuilds.Hab[i].notBuilding = false;
										}
										else
										{
											hab.CompleteModuleConstruction(tihabModuleState);
										}
									}
									else if (tihabModuleState.decommissioning)
									{
										if (tihabModuleState.decommissionDate > dateTime)
										{
											this.habBuilds.Hab[i].notBuilding = false;
										}
										else
										{
											hab.CompleteDecommissionModule(tihabModuleState, true);
										}
									}
								}
							}
						}
					}
				}
			}
			this.oldNow = dateTime;
		}

		// Token: 0x06005CB7 RID: 23735 RVA: 0x002BC39C File Offset: 0x002BA59C
		public void BuildHab(TIHabState habState)
		{
			int i = 0;
			while (i < this.habs.Length)
			{
				if (this.habs.Hab[i].hab == habState)
				{
					if (this.habs.Hab[i].notBuilding)
					{
						this.habs.GameObject[i].GetOrAdd<HabBuildComponent>();
						return;
					}
					break;
				}
				else
				{
					i++;
				}
			}
		}

		// Token: 0x0400421D RID: 16925
		[Inject]
		private HabBuilding.HabGroup habs;

		// Token: 0x0400421E RID: 16926
		[Inject]
		private HabBuilding.HabBuildGroup habBuilds;

		// Token: 0x0400421F RID: 16927
		private DateTime oldNow;

		// Token: 0x0200132C RID: 4908
		public struct HabGroup
		{
			// Token: 0x04006E81 RID: 28289
			public readonly int Length;

			// Token: 0x04006E82 RID: 28290
			public GameObjectArray GameObject;

			// Token: 0x04006E83 RID: 28291
			public ComponentArray<HabComponent> Hab;
		}

		// Token: 0x0200132D RID: 4909
		public struct HabBuildGroup
		{
			// Token: 0x04006E84 RID: 28292
			public readonly int Length;

			// Token: 0x04006E85 RID: 28293
			public GameObjectArray GameObject;

			// Token: 0x04006E86 RID: 28294
			public ComponentArray<HabComponent> Hab;

			// Token: 0x04006E87 RID: 28295
			public ComponentArray<HabBuildComponent> HabBuild;
		}
	}
}
