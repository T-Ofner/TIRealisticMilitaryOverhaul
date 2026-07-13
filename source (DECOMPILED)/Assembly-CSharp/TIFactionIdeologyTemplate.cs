using System;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200017B RID: 379
public class TIFactionIdeologyTemplate : TIDataTemplate
{
	// Token: 0x170000BA RID: 186
	// (get) Token: 0x06000597 RID: 1431 RVA: 0x0001A332 File Offset: 0x00018532
	public bool human
	{
		get
		{
			return !this.alien;
		}
	}

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x06000598 RID: 1432 RVA: 0x0001A33D File Offset: 0x0001853D
	public bool proAlien
	{
		get
		{
			return this.ideologyCoordinates.x < 0f;
		}
	}

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x06000599 RID: 1433 RVA: 0x0001A351 File Offset: 0x00018551
	public bool antiAlien
	{
		get
		{
			return this.ideologyCoordinates.x > 0f;
		}
	}

	// Token: 0x170000BD RID: 189
	// (get) Token: 0x0600059A RID: 1434 RVA: 0x0001A365 File Offset: 0x00018565
	public bool idealistic
	{
		get
		{
			return this.ideologyCoordinates.y > 0f;
		}
	}

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x0600059B RID: 1435 RVA: 0x0001A379 File Offset: 0x00018579
	public bool cynical
	{
		get
		{
			return this.ideologyCoordinates.y < 0f;
		}
	}

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x0600059C RID: 1436 RVA: 0x0001A38D File Offset: 0x0001858D
	public bool fanatic
	{
		get
		{
			return Mathf.Abs(this.ideologyCoordinates.x) >= 2f;
		}
	}

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x0600059D RID: 1437 RVA: 0x0001A3A9 File Offset: 0x000185A9
	public string ideologyStr
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionIdeologyTemplate.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x0600059E RID: 1438 RVA: 0x0001A3CA File Offset: 0x000185CA
	public string ideologyStrGeneric
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionIdeologyTemplate.").Append(base.dataName).Append("Generic").ToString());
		}
	}

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x0600059F RID: 1439 RVA: 0x0001A3F5 File Offset: 0x000185F5
	public string ideologyStrPublicOpinion
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionIdeologyTemplate.").Append(base.dataName).Append(".public").ToString());
		}
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x0001A420 File Offset: 0x00018620
	public static TIFactionIdeologyTemplate GetIdeologyTemplate(FactionIdeology ideology)
	{
		return TIGlobalValuesState.GlobalValues.ideologyTemplateLookup[ideology];
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x0001A434 File Offset: 0x00018634
	public static TIFactionState GetFactionByIdeology(FactionIdeology ideology)
	{
		return GameStateManager.AllFactions().FirstOrDefault<TIFactionState>((TIFactionState x) => x.ideology.ideology == ideology);
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x0001A464 File Offset: 0x00018664
	public static TIFactionState GetFactionByIdeologyTemplate(TIFactionIdeologyTemplate template)
	{
		return GameStateManager.AllFactions().FirstOrDefault<TIFactionState>((TIFactionState x) => x.ideology == template);
	}

	// Token: 0x04000589 RID: 1417
	public bool alien;

	// Token: 0x0400058A RID: 1418
	public bool undecided;

	// Token: 0x0400058B RID: 1419
	public int sortOrder;

	// Token: 0x0400058C RID: 1420
	public int willProxy;

	// Token: 0x0400058D RID: 1421
	public int willAppease;

	// Token: 0x0400058E RID: 1422
	public int initialReactionGroup;

	// Token: 0x0400058F RID: 1423
	public FactionIdeology ideology;

	// Token: 0x04000590 RID: 1424
	public Vector3 ideologyCoordinates;
}
