using System;
using PavonisInteractive.TerraInvicta.Components;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.SolarSystem
{
	// Token: 0x0200099A RID: 2458
	[UpdateInGroup(typeof(PipelineStages.RenderStage))]
	[UpdateAfter(typeof(SpaceObjectPositioning))]
	public class SunFlaring : StrategyLayerComponentSystem
	{
		// Token: 0x06005C93 RID: 23699 RVA: 0x002BAAD4 File Offset: 0x002B8CD4
		protected override void OnUpdate()
		{
			if (this.flare == null)
			{
				this.flare = this.suns.Entity[0].GetComponentInChildren<LensFlare>();
				this.sun = this.suns.SpaceObject[0].Value;
				return;
			}
			double num = 387300.0;
			Vector3d vector3d = this.sun.Position - this.camera.Position;
			double num2 = num / Mathd.Sqrt(Vector3d.Magnitude(in vector3d));
			num2 = Mathd.Clamp(num2, 0.1, 3.0);
			this.flare.brightness = (float)num2;
		}

		// Token: 0x040041FD RID: 16893
		private const double FlareScale = 387300.0;

		// Token: 0x040041FE RID: 16894
		private const double FlareMinBrightness = 0.1;

		// Token: 0x040041FF RID: 16895
		private const double FlareMaxBrightness = 3.0;

		// Token: 0x04004200 RID: 16896
		[Inject]
		private CameraManager camera;

		// Token: 0x04004201 RID: 16897
		[Inject]
		private SunFlaring.SunGroup suns;

		// Token: 0x04004202 RID: 16898
		private LensFlare flare;

		// Token: 0x04004203 RID: 16899
		private SpaceObject sun;

		// Token: 0x02001327 RID: 4903
		private struct SunGroup
		{
			// Token: 0x04006E6C RID: 28268
			public readonly int Length;

			// Token: 0x04006E6D RID: 28269
			public GameObjectArray Entity;

			// Token: 0x04006E6E RID: 28270
			[ReadOnly]
			public ComponentArray<SpaceObjectComponent> SpaceObject;

			// Token: 0x04006E6F RID: 28271
			private SubtractiveComponent<OrbitComponent> _;
		}
	}
}
