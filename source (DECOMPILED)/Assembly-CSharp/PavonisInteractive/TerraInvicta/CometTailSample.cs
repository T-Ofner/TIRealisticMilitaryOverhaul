using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200058F RID: 1423
	public abstract class CometTailSample
	{
		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060025EA RID: 9706 RVA: 0x000CD9DF File Offset: 0x000CBBDF
		// (set) Token: 0x060025EB RID: 9707 RVA: 0x000CD9E7 File Offset: 0x000CBBE7
		public TIDateTime SpawnDate { get; private set; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x060025EC RID: 9708 RVA: 0x000CD9F0 File Offset: 0x000CBBF0
		// (set) Token: 0x060025ED RID: 9709 RVA: 0x000CD9F8 File Offset: 0x000CBBF8
		public Vector3d SpawnPosition { get; private set; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060025EE RID: 9710 RVA: 0x000CDA01 File Offset: 0x000CBC01
		// (set) Token: 0x060025EF RID: 9711 RVA: 0x000CDA09 File Offset: 0x000CBC09
		public Vector3d SpawnVelocity { get; private set; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x060025F0 RID: 9712 RVA: 0x000CDA12 File Offset: 0x000CBC12
		// (set) Token: 0x060025F1 RID: 9713 RVA: 0x000CDA1A File Offset: 0x000CBC1A
		public double SpawnRadius_m { get; private set; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x060025F2 RID: 9714 RVA: 0x000CDA23 File Offset: 0x000CBC23
		// (set) Token: 0x060025F3 RID: 9715 RVA: 0x000CDA2B File Offset: 0x000CBC2B
		public double SpawnOpacity { get; private set; }

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x060025F4 RID: 9716 RVA: 0x000CDA34 File Offset: 0x000CBC34
		// (set) Token: 0x060025F5 RID: 9717 RVA: 0x000CDA3C File Offset: 0x000CBC3C
		public double ExpansionVelocity_mps { get; private set; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x060025F6 RID: 9718 RVA: 0x000CDA48 File Offset: 0x000CBC48
		public double Age_s
		{
			get
			{
				return (TITimeState.Now() - this.SpawnDate).TotalSeconds;
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060025F7 RID: 9719 RVA: 0x000CDA6D File Offset: 0x000CBC6D
		public double Radius_m
		{
			get
			{
				return this.SpawnRadius_m + this.ExpansionVelocity_mps * this.Age_s;
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060025F8 RID: 9720 RVA: 0x000CDA83 File Offset: 0x000CBC83
		public double RelativeDensity
		{
			get
			{
				return Mathd.Pow(this.SpawnRadius_m / this.Radius_m, 3.0);
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x060025F9 RID: 9721 RVA: 0x000CDAA0 File Offset: 0x000CBCA0
		public double Opacity
		{
			get
			{
				return this.SpawnOpacity * this.SpawnRadius_m / this.Radius_m;
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x060025FA RID: 9722 RVA: 0x000CDAB8 File Offset: 0x000CBCB8
		public Vector3d Position_m
		{
			get
			{
				TIDateTime tidateTime = TITimeState.Now();
				if (this.cachedNow == null || this.cachedNow != tidateTime)
				{
					this.CalculatePositionAndVelocity(tidateTime, out this.cachedPosition_m, out this.cachedVelocity_mps, 10);
					this.cachedNow = tidateTime;
				}
				return this.cachedPosition_m;
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060025FB RID: 9723 RVA: 0x000CDB0C File Offset: 0x000CBD0C
		public Vector3d Velocity_mps
		{
			get
			{
				TIDateTime tidateTime = TITimeState.Now();
				if (this.cachedNow == null || this.cachedNow != tidateTime)
				{
					this.CalculatePositionAndVelocity(tidateTime, out this.cachedPosition_m, out this.cachedVelocity_mps, 10);
					this.cachedNow = tidateTime;
				}
				return this.cachedVelocity_mps;
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060025FC RID: 9724
		public abstract Color Color { get; }

		// Token: 0x060025FD RID: 9725 RVA: 0x000CDB60 File Offset: 0x000CBD60
		public virtual void CalculatePositionAndVelocity(TIDateTime time, out Vector3d position_m, out Vector3d velocity_mps, int resolution = 10)
		{
			position_m = this.SpawnPosition;
			velocity_mps = this.SpawnVelocity;
			double num = (time - this.SpawnDate).TotalSeconds / (double)resolution;
			for (int i = 0; i < resolution; i++)
			{
				position_m += velocity_mps * num;
				velocity_mps += this.GetAccelerationVector_mps2(position_m);
			}
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x000CDBE5 File Offset: 0x000CBDE5
		public virtual Vector3d GetAccelerationVector_mps2(Vector3d position_m)
		{
			return Vector3d.zero;
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x000CDBEC File Offset: 0x000CBDEC
		public CometTailSample(TIDateTime date, Vector3d position, Vector3d velocity, double radius_m, double opacity, double expansionVelocity_mps)
		{
			this.SpawnDate = date;
			this.SpawnPosition = position;
			this.SpawnVelocity = velocity;
			this.SpawnRadius_m = radius_m;
			this.SpawnOpacity = opacity;
			this.ExpansionVelocity_mps = expansionVelocity_mps;
		}

		// Token: 0x04001BF6 RID: 7158
		private TIDateTime cachedNow;

		// Token: 0x04001BF7 RID: 7159
		private Vector3d cachedPosition_m;

		// Token: 0x04001BF8 RID: 7160
		private Vector3d cachedVelocity_mps;
	}
}
