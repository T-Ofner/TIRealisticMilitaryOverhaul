using System;

// Token: 0x020003DC RID: 988
public struct DamageBreakdown
{
	// Token: 0x060013B6 RID: 5046 RVA: 0x0005CB07 File Offset: 0x0005AD07
	public DamageBreakdown(float directDamage_Points, float chippingDamage_Points)
	{
		this.directDamage_Points = directDamage_Points;
		this.chippingDamage_Points = chippingDamage_Points;
	}

	// Token: 0x0400113E RID: 4414
	public float directDamage_Points;

	// Token: 0x0400113F RID: 4415
	public float chippingDamage_Points;
}
