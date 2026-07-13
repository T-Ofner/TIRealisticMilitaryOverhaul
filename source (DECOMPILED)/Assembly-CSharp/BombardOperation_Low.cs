using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000328 RID: 808
public class BombardOperation_Low : BombardOperation
{
	// Token: 0x06000D7F RID: 3455 RVA: 0x000434F6 File Offset: 0x000416F6
	public override int SortOrder()
	{
		return 3;
	}

	// Token: 0x06000D80 RID: 3456 RVA: 0x000434F9 File Offset: 0x000416F9
	public override float bombardmentAltitude_km(TISpaceBodyState targetBody)
	{
		return BombardOperation_Low.alt_km;
	}

	// Token: 0x04000E68 RID: 3688
	public static readonly float alt_km = TemplateManager.global.lowBombardmentAltitude_km;
}
