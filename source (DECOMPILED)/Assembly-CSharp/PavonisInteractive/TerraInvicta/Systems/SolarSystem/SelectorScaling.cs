using System;
using PavonisInteractive.TerraInvicta.Components;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.SolarSystem
{
	// Token: 0x02000995 RID: 2453
	[UpdateInGroup(typeof(PipelineStages.RenderStage))]
	[UpdateAfter(typeof(SpaceObjectRenderingLOD))]
	[UpdateAfter(typeof(SymbolRendering))]
	[UpdateAfter(typeof(ModelRendering))]
	public class SelectorScaling : StrategyLayerComponentSystem
	{
		// Token: 0x06005C70 RID: 23664 RVA: 0x002B91BC File Offset: 0x002B73BC
		protected override void OnUpdate()
		{
			if (this.camera.ForceVisualizationUpdate || this.camera.IsAnimating || !this.gameTime.Paused || this.gameTime.PausedThisFrame())
			{
				for (int i = 0; i < this.spaceObjects.Length; i++)
				{
					SpaceObjectLOD value = this.spaceObjects.LOD[i].Value;
					SpaceObjectController spaceObjectController = this.spaceObjects.Controller[i];
					SphereCollider sphereCollider = spaceObjectController.sphereCollider;
					if (!value.DisplayModel && !value.DisplaySymbol)
					{
						sphereCollider.enabled = false;
					}
					else if (value.DisplaySymbol)
					{
						sphereCollider.radius = Vector3.Distance(spaceObjectController.symbolLink.transform.position, this.camera.Transform.position) * 0.0045f * 3f * spaceObjectController.symbolController.scaleSize;
						sphereCollider.enabled = true;
					}
					else if (spaceObjectController.spaceObjectState.isSpaceAssetState)
					{
						sphereCollider.enabled = false;
					}
					else if (value.DisplayModel)
					{
						SpaceObject value2 = this.spaceObjects.SpaceObject[i].Value;
						sphereCollider.enabled = true;
						Vector3d vector3d = value2.Position - this.camera.Position;
						double num = Vector3d.Magnitude(in vector3d);
						double num2 = (double)Vector3.Distance(this.camera.Transform.position, spaceObjectController.transform.position);
						num /= this.camera.WorldScale;
						double num3 = value2.MeanRadius / this.camera.WorldScale;
						sphereCollider.radius = (float)(num3 * (num2 / num));
					}
				}
			}
		}

		// Token: 0x040041D5 RID: 16853
		[Inject]
		private SelectorScaling.SpaceObjectGroup spaceObjects;

		// Token: 0x040041D6 RID: 16854
		[Inject]
		private CameraManager camera;

		// Token: 0x040041D7 RID: 16855
		[Inject]
		private GameTimeManager gameTime;

		// Token: 0x0200131E RID: 4894
		private struct SpaceObjectGroup
		{
			// Token: 0x04006E42 RID: 28226
			public readonly int Length;

			// Token: 0x04006E43 RID: 28227
			public GameObjectArray GameObject;

			// Token: 0x04006E44 RID: 28228
			[ReadOnly]
			public ComponentArray<SpaceObjectComponent> SpaceObject;

			// Token: 0x04006E45 RID: 28229
			[ReadOnly]
			public ComponentArray<SpaceObjectLODComponent> LOD;

			// Token: 0x04006E46 RID: 28230
			[ReadOnly]
			public ComponentArray<SpaceObjectController> Controller;
		}
	}
}
