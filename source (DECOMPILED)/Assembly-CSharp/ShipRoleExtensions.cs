using System;

// Token: 0x020003EE RID: 1006
public static class ShipRoleExtensions
{
	// Token: 0x060014AC RID: 5292 RVA: 0x000654F1 File Offset: 0x000636F1
	public static bool IsCombatantRole(this ShipRole role)
	{
		return role > ShipRole.CouncilorTransport;
	}

	// Token: 0x060014AD RID: 5293 RVA: 0x000654FC File Offset: 0x000636FC
	public static float GetExpectedCombatRange_km(this ShipRole role)
	{
		switch (role)
		{
		case ShipRole.LS_Penetrator:
		case ShipRole.MS_Strike:
		case ShipRole.SS_Interceptor:
			return 200f;
		case ShipRole.LL_Intruder:
		case ShipRole.LL_Bomber:
		case ShipRole.ML_Standoff:
		case ShipRole.SL_Defender:
			return 800f;
		}
		return 500f;
	}
}
