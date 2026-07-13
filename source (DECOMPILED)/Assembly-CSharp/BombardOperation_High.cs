using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000326 RID: 806
public class BombardOperation_High : BombardOperation
{
	// Token: 0x06000D77 RID: 3447 RVA: 0x000434B0 File Offset: 0x000416B0
	public override int SortOrder()
	{
		return 1;
	}

	// Token: 0x06000D78 RID: 3448 RVA: 0x000434B3 File Offset: 0x000416B3
	public override float bombardmentAltitude_km(TISpaceBodyState targetBody)
	{
		return BombardOperation_High.alt_km;
	}

	// Token: 0x04000E66 RID: 3686
	public static readonly float alt_km = TemplateManager.global.highBombardmentAltitude_km;
}
