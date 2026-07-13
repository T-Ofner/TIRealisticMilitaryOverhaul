using System;
using PavonisInteractive.TerraInvicta.Components;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.SolarSystem
{
	// Token: 0x02000996 RID: 2454
	[UpdateInGroup(typeof(PipelineStages.RenderStage))]
	[UpdateAfter(typeof(CameraManager))]
	public class SpaceBodyRotating : StrategyLayerComponentSystem
	{
		// Token: 0x06005C72 RID: 23666 RVA: 0x002B9380 File Offset: 0x002B7580
		protected override void OnUpdate()
		{
			for (int i = 0; i < this.spaceBodies.Length; i++)
			{
				if (this.camera.ForceVisualizationUpdate || TIUtilities.IsTimeFlowing || this.spaceBodies.LOD[i].Value.JustPoppedIn)
				{
					if (this.camera.SelectedState != null && this.camera.SelectedState == this.spaceBodies.SpaceObject[i].State)
					{
						SpaceBodyRotating.CenterSpaceObject(this.spaceBodies.SpaceObject[i].State);
					}
					else if (this.spaceBodies.LOD[i].Value.DisplayModel)
					{
						SpaceBodyRotating.RotateTransform(this.spaceBodies.Controller[i].modelLink.transform, ref this.spaceBodies.SpaceObject[i].Value, ref this.spaceBodies.Rotation[i].Value, this.gameTime.Now);
						this.spaceBodies.Controller[i].modelLink.transform.rotation = Quaternion.Inverse(this.camera.SurfaceRotation) * this.spaceBodies.Controller[i].modelLink.transform.rotation;
						if (this.spaceBodies.Controller[i].HasMap && this.spaceBodies.Controller[i].mapController.enabled)
						{
							SpaceBodyRotating.RotateTransform(this.spaceBodies.Controller[i].mapTransform, ref this.spaceBodies.SpaceObject[i].Value, ref this.spaceBodies.Rotation[i].Value, this.gameTime.Now);
							this.spaceBodies.Controller[i].mapTransform.rotation = Quaternion.Inverse(this.camera.SurfaceRotation) * this.spaceBodies.Controller[i].mapTransform.rotation;
						}
					}
				}
			}
		}

		// Token: 0x06005C73 RID: 23667 RVA: 0x002B95DC File Offset: 0x002B77DC
		public static void CenterSpaceObject(TISpaceObjectState spaceObjectState)
		{
			Transform transform = spaceObjectState.controller.transform;
			Transform transform2 = spaceObjectState.controller.modelLink.transform;
			if (transform.position != Vector3.zero || transform.rotation != Quaternion.identity || transform2.rotation != Quaternion.identity)
			{
				transform.position = Vector3.zero;
				transform.rotation = Quaternion.identity;
				transform2.rotation = Quaternion.identity;
				if (spaceObjectState.controller.HasMap && spaceObjectState.controller.mapController.enabled)
				{
					spaceObjectState.controller.mapController.mapTransform.rotation = Quaternion.identity;
				}
			}
		}

		// Token: 0x06005C74 RID: 23668 RVA: 0x002B9698 File Offset: 0x002B7898
		private static void RotateTransform(Transform transform, ref SpaceObject spaceObject, ref SpaceBodyRotation rotation, DateTime now)
		{
			transform.rotation = (Quaternion)spaceObject.SpatialRotation;
			float num = (float)(SpaceBodyRotating.GetSurfaceRotation(ref spaceObject, ref rotation, now) * 57.29577951308232);
			transform.Rotate(Vector3.up, num, Space.Self);
		}

		// Token: 0x06005C75 RID: 23669 RVA: 0x002B96D8 File Offset: 0x002B78D8
		public static double GetSurfaceRotation(ref SpaceObject spaceObject, ref SpaceBodyRotation rotation, DateTime time)
		{
			double num = rotation.RotationOffset_rad / 6.283185307179586;
			return 6.283185307179586 - (num + (time - spaceObject.Epoch).TotalSeconds / rotation.RotationPeriod_s) % 1.0 * 6.283185307179586;
		}

		// Token: 0x06005C76 RID: 23670 RVA: 0x002B9734 File Offset: 0x002B7934
		public static double GetSurfaceRotation(SpaceObjectController spaceObjectController)
		{
			if (!spaceObjectController.HasSpaceBodyRotation)
			{
				return 0.0;
			}
			SpaceObject spaceObject = spaceObjectController.SpaceObject;
			SpaceBodyRotation spaceBodyRotation = spaceObjectController.SpaceBodyRotation;
			TIDateTime tidateTime = TITimeState.Now();
			if (tidateTime == null)
			{
				return 0.0;
			}
			return SpaceBodyRotating.GetSurfaceRotation(ref spaceObject, ref spaceBodyRotation, tidateTime.ExportTime());
		}

		// Token: 0x040041D8 RID: 16856
		[Inject]
		private SpaceBodyRotating.SpaceBodyGroup spaceBodies;

		// Token: 0x040041D9 RID: 16857
		[Inject]
		private GameTimeManager gameTime;

		// Token: 0x040041DA RID: 16858
		[Inject]
		private CameraManager camera;

		// Token: 0x0200131F RID: 4895
		private struct SpaceBodyGroup
		{
			// Token: 0x04006E47 RID: 28231
			public readonly int Length;

			// Token: 0x04006E48 RID: 28232
			[ReadOnly]
			public ComponentArray<SpaceBodyRotationComponent> Rotation;

			// Token: 0x04006E49 RID: 28233
			[ReadOnly]
			public ComponentArray<SpaceObjectComponent> SpaceObject;

			// Token: 0x04006E4A RID: 28234
			[ReadOnly]
			public ComponentArray<SpaceObjectLODComponent> LOD;

			// Token: 0x04006E4B RID: 28235
			public ComponentArray<SpaceObjectController> Controller;
		}
	}
}
