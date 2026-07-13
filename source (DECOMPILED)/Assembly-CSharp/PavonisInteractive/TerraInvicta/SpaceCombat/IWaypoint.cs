using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009DD RID: 2525
	public interface IWaypoint
	{
		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x06005F99 RID: 24473
		// (set) Token: 0x06005F9A RID: 24474
		float AlphaBlendValue { get; set; }

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x06005F9B RID: 24475
		// (set) Token: 0x06005F9C RID: 24476
		Vector3 Position { get; set; }

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x06005F9D RID: 24477
		// (set) Token: 0x06005F9E RID: 24478
		Vector3 Velocity { get; set; }

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x06005F9F RID: 24479
		// (set) Token: 0x06005FA0 RID: 24480
		Vector3 Heading { get; set; }

		// Token: 0x06005FA1 RID: 24481
		void SetHeading(Vector3 direction, bool preserveRoll);

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x06005FA2 RID: 24482
		// (set) Token: 0x06005FA3 RID: 24483
		Quaternion Rotation { get; set; }

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x06005FA4 RID: 24484
		// (set) Token: 0x06005FA5 RID: 24485
		TIDateTime Timing { get; set; }
	}
}
