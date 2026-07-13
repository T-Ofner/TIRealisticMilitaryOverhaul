using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200016E RID: 366
public static class SimulatedCombatExtensions
{
	// Token: 0x06000548 RID: 1352 RVA: 0x00017ACE File Offset: 0x00015CCE
	public static Vector3 GetSurfaceNormal(this ArmorFacing armorFacing)
	{
		switch (armorFacing)
		{
		case ArmorFacing.Right:
			return Vector3.right;
		case ArmorFacing.Left:
			return Vector3.left;
		case ArmorFacing.Tail:
			return Vector3.back;
		}
		return Vector3.forward;
	}

	// Token: 0x06000549 RID: 1353 RVA: 0x00017B08 File Offset: 0x00015D08
	public static float GenerateAngleOfIncidence_deg(this ArmorFacing armorFacing)
	{
		float num = TIUtilities.RandomFloatValue();
		num = 0.99f;
		switch (armorFacing)
		{
		case ArmorFacing.Right:
			num = Mathf.Pow(num, 0.5f);
			goto IL_0060;
		case ArmorFacing.Left:
			num = Mathf.Pow(num, 0.5f);
			goto IL_0060;
		case ArmorFacing.Tail:
			num = Mathf.Pow(num, 1f);
			goto IL_0060;
		}
		num = Mathf.Pow(num, 2f);
		IL_0060:
		return (float)((TIUtilities.RandomFloatValue() < 0.5f) ? 1 : (-1)) * num * 30f;
	}
}
