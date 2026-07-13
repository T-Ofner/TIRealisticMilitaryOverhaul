using System;
using PavonisInteractive.TerraInvicta.Components;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.SolarSystem
{
	// Token: 0x02000992 RID: 2450
	[UpdateInGroup(typeof(PipelineStages.RenderStage))]
	[UpdateAfter(typeof(SpaceObjectRenderingLOD))]
	[UpdateAfter(typeof(SpaceObjectRendering))]
	[UpdateAfter(typeof(SpaceBodyRotating))]
	[UpdateAfter(typeof(ModelRendering))]
	public class MapRendering : StrategyLayerComponentSystem
	{
		// Token: 0x06005C65 RID: 23653 RVA: 0x002B8670 File Offset: 0x002B6870
		protected override void OnStopRunning()
		{
			if (GameControl.spaceCombat != null && TIGlobalValuesState.isSpaceCombatEnabled)
			{
				for (int i = 0; i < this.mapObjects.Length; i++)
				{
					MapComponent mapComponent = this.mapObjects.Map[i];
					MapController mapController = ((mapComponent != null) ? mapComponent.MapController : null);
					if (mapController.isActive)
					{
						mapController.MakeActive(false);
					}
				}
			}
			base.OnStopRunning();
		}

		// Token: 0x06005C66 RID: 23654 RVA: 0x002B86DC File Offset: 0x002B68DC
		protected override void OnUpdate()
		{
			for (int i = 0; i < this.mapObjects.Length; i++)
			{
				MapController mapController = this.mapObjects.Map[i].MapController;
				SpaceObjectLOD value = this.mapObjects.Map[i].LodComponentLink.Value;
				if (mapController.isActive != value.DisplaySurface)
				{
					mapController.MakeActive(value.DisplaySurface);
				}
				Transform transform = this.mapObjects.Map[i].SpaceObjectController.modelController.transform;
				if (mapController.transform.localScale != transform.localScale)
				{
					mapController.transform.localScale = this.mapObjects.Map[i].SpaceObjectController.modelController.transform.localScale;
				}
			}
		}

		// Token: 0x040041C8 RID: 16840
		[Inject]
		private CameraManager camera;

		// Token: 0x040041C9 RID: 16841
		[Inject]
		private MapRendering.MapObjectGroup mapObjects;

		// Token: 0x040041CA RID: 16842
		[Inject]
		private GameTimeManager gameTime;

		// Token: 0x0200131A RID: 4890
		private struct MapObjectGroup
		{
			// Token: 0x04006E32 RID: 28210
			public readonly int Length;

			// Token: 0x04006E33 RID: 28211
			public ComponentArray<MapComponent> Map;
		}
	}
}
