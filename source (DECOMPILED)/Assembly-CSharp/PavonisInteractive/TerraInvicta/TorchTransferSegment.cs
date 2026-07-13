using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000795 RID: 1941
	public class TorchTransferSegment : IPatchedTransferSegment
	{
		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06003E2D RID: 15917 RVA: 0x00191AA0 File Offset: 0x0018FCA0
		public TIDateTime startTime
		{
			get
			{
				return this.torch.launchTime;
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06003E2E RID: 15918 RVA: 0x00191AAD File Offset: 0x0018FCAD
		public TIDateTime endTime
		{
			get
			{
				return this.torch.arrivalTime;
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06003E2F RID: 15919 RVA: 0x00191ABA File Offset: 0x0018FCBA
		// (set) Token: 0x06003E30 RID: 15920 RVA: 0x00191AC2 File Offset: 0x0018FCC2
		public TINaturalSpaceObjectState barycenter { get; set; }

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06003E31 RID: 15921 RVA: 0x00191ACB File Offset: 0x0018FCCB
		public double DV_mps
		{
			get
			{
				return this.torch.DV_mps + (this.initialGravwellDuration_s + this.finalGravwellDuration_s) * this.fleetAcceleration_mps;
			}
		}

		// Token: 0x0400267C RID: 9852
		public TorchTransfer torch;

		// Token: 0x0400267D RID: 9853
		public double initialGravwellDuration_s;

		// Token: 0x0400267E RID: 9854
		public double finalGravwellDuration_s;

		// Token: 0x0400267F RID: 9855
		public double fleetAcceleration_mps;

		// Token: 0x04002680 RID: 9856
		public Vector3d initialGlobalVelocity_mps;

		// Token: 0x04002681 RID: 9857
		public Vector3d finalGlobalVelocity_mps;
	}
}
