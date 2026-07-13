using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000327 RID: 807
public class BombardOperation_Med : BombardOperation
{
	// Token: 0x06000D7B RID: 3451 RVA: 0x000434D3 File Offset: 0x000416D3
	public override int SortOrder()
	{
		return 2;
	}

	// Token: 0x06000D7C RID: 3452 RVA: 0x000434D6 File Offset: 0x000416D6
	public override float bombardmentAltitude_km(TISpaceBodyState targetBody)
	{
		return BombardOperation_Med.alt_km;
	}

	// Token: 0x04000E67 RID: 3687
	public static readonly float alt_km = TemplateManager.global.medBombardmentAltitude_km;
}
