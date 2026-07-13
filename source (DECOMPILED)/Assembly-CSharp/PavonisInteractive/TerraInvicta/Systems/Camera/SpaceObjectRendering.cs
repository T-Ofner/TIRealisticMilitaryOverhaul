using System;
using PavonisInteractive.TerraInvicta.Components;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.Camera
{
	// Token: 0x020009A8 RID: 2472
	[UpdateInGroup(typeof(PipelineStages.RenderStage))]
	[UpdateAfter(typeof(SpaceObjectRenderingLOD))]
	[UpdateAfter(typeof(CameraManager))]
	public class SpaceObjectRendering : StrategyLayerComponentSystem
	{
		// Token: 0x06005D39 RID: 23865 RVA: 0x002BE948 File Offset: 0x002BCB48
		protected override void OnUpdate()
		{
			if (this.cameraManager.ForceVisualizationUpdate || this.cameraManager.IsAltitudeChanging || TIUtilities.IsTimeFlowing || TIUtilities.IsTimeFlowing != this.wasTimeFlowingLastFrame)
			{
				for (int i = 0; i < this.spaceObjects.Length; i++)
				{
					SpaceObjectLOD value = this.spaceObjects.LOD[i].Value;
					if (this.cameraManager.ForceVisualizationUpdate || this.cameraManager.IsAltitudeChanging || value.DisplayModel || value.DisplaySymbol || value.DisplaySurface)
					{
						SpaceObjectComponent spaceObjectComponent = this.spaceObjects.SpaceObject[i];
						if (this.cameraManager.SelectedState != null && this.cameraManager.SelectedState == spaceObjectComponent.State)
						{
							SpaceBodyRotating.CenterSpaceObject(spaceObjectComponent.State);
						}
						else
						{
							Vector3 vector = this.cameraManager.ScaledPosition(spaceObjectComponent.Value.Position);
							if (!float.IsNaN(vector.magnitude))
							{
								this.spaceObjects.Transform[i].position = vector;
							}
						}
					}
				}
			}
			this.wasTimeFlowingLastFrame = TIUtilities.IsTimeFlowing;
		}

		// Token: 0x04004274 RID: 17012
		[Inject]
		private SpaceObjectRendering.SpaceObjectGroup spaceObjects;

		// Token: 0x04004275 RID: 17013
		[Inject]
		private CameraManager cameraManager;

		// Token: 0x04004276 RID: 17014
		private bool wasTimeFlowingLastFrame;

		// Token: 0x02001330 RID: 4912
		private struct SpaceObjectGroup
		{
			// Token: 0x04006E8A RID: 28298
			public readonly int Length;

			// Token: 0x04006E8B RID: 28299
			[ReadOnly]
			public ComponentArray<SpaceObjectComponent> SpaceObject;

			// Token: 0x04006E8C RID: 28300
			[ReadOnly]
			public ComponentArray<SpaceObjectLODComponent> LOD;

			// Token: 0x04006E8D RID: 28301
			public ComponentArray<Transform> Transform;
		}
	}
}
