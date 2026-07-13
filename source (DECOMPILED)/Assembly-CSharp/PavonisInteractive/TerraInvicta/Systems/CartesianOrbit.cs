using System;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x02000984 RID: 2436
	[Serializable]
	public struct CartesianOrbit : IComponentData
	{
		// Token: 0x04004191 RID: 16785
		public Vector3d Position;

		// Token: 0x04004192 RID: 16786
		public Vector3d Velocity;
	}
}
