using System;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000962 RID: 2402
	public struct Facing : IEquatable<Facing>
	{
		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06005B72 RID: 23410 RVA: 0x002B4B94 File Offset: 0x002B2D94
		// (set) Token: 0x06005B73 RID: 23411 RVA: 0x002B4B9C File Offset: 0x002B2D9C
		public float facingAngle { readonly get; private set; }

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06005B74 RID: 23412 RVA: 0x002B4BA5 File Offset: 0x002B2DA5
		// (set) Token: 0x06005B75 RID: 23413 RVA: 0x002B4BAD File Offset: 0x002B2DAD
		public ArmorFacing armorFacing { readonly get; private set; }

		// Token: 0x06005B76 RID: 23414 RVA: 0x002B4BB6 File Offset: 0x002B2DB6
		public Facing(float facingAngle, ArmorFacing armorFacing)
		{
			this = new Facing(facingAngle, 180f, armorFacing);
		}

		// Token: 0x06005B77 RID: 23415 RVA: 0x002B4BC5 File Offset: 0x002B2DC5
		public Facing(float facingAngle, float bounds, ArmorFacing armorFacing)
		{
			this = new Facing(facingAngle, bounds, bounds, armorFacing);
		}

		// Token: 0x06005B78 RID: 23416 RVA: 0x002B4BD1 File Offset: 0x002B2DD1
		public Facing(float facingAngle, float minBound, float maxBound, ArmorFacing armorFacing)
		{
			this.facingAngle = facingAngle;
			this.armorFacing = armorFacing;
			this.minAngle = facingAngle - minBound;
			this.maxAngle = facingAngle + maxBound;
		}

		// Token: 0x06005B79 RID: 23417 RVA: 0x002B4BF4 File Offset: 0x002B2DF4
		public bool Equals(Facing other)
		{
			return this.facingAngle == other.facingAngle && this.minAngle == other.minAngle && this.maxAngle == other.maxAngle;
		}

		// Token: 0x06005B7A RID: 23418 RVA: 0x002B4C23 File Offset: 0x002B2E23
		public override bool Equals(object obj)
		{
			return obj != null && !(obj.GetType() != typeof(Facing)) && this.Equals((Facing)obj);
		}

		// Token: 0x06005B7B RID: 23419 RVA: 0x002B4C4F File Offset: 0x002B2E4F
		public override int GetHashCode()
		{
			return HashCode.Combine<float, float, float>(this.facingAngle, this.minAngle, this.maxAngle);
		}

		// Token: 0x06005B7C RID: 23420 RVA: 0x002B4C68 File Offset: 0x002B2E68
		public override string ToString()
		{
			return string.Format("{0} < {1} > {2}", this.minAngle, this.facingAngle, this.maxAngle);
		}

		// Token: 0x06005B7D RID: 23421 RVA: 0x002B4C98 File Offset: 0x002B2E98
		public bool Contains(float angle)
		{
			if (this.maxAngle > 180f)
			{
				return (angle >= this.minAngle && angle <= this.facingAngle) || angle + 360f < this.maxAngle;
			}
			if (this.minAngle <= -180f)
			{
				return (angle < this.maxAngle && angle >= this.facingAngle) || angle - 360f >= this.minAngle;
			}
			return angle >= this.minAngle && angle < this.maxAngle;
		}

		// Token: 0x04004126 RID: 16678
		private float minAngle;

		// Token: 0x04004127 RID: 16679
		private float maxAngle;
	}
}
