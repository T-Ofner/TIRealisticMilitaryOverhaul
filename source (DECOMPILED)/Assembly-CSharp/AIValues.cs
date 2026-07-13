using System;

// Token: 0x0200017E RID: 382
public struct AIValues
{
	// Token: 0x060005C2 RID: 1474 RVA: 0x0001AC11 File Offset: 0x00018E11
	public float AIValueFromString(string variableName)
	{
		if (!string.IsNullOrEmpty(variableName))
		{
			return (float)base.GetType().GetField(variableName).GetValue(this);
		}
		return 1f;
	}

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0001AC4C File Offset: 0x00018E4C
	public static AIValues Zero
	{
		get
		{
			return new AIValues
			{
				proAlien = 0f,
				antiAlien = 0f,
				protectHumanLife = 0f,
				protectAlienLife = 0f,
				dirtyTricks = 0f,
				riskAversion = 0f,
				protectCouncilors = 0f,
				wantEarthWarCapability = 0f,
				wantSpaceFacilities = 0f,
				wantSpaceWarCapability = 0f,
				wantPopularity = 0f,
				gatherMoney = 0f,
				gatherInfluence = 0f,
				gatherOps = 0f,
				gatherScience = 0f,
				energyTechs = 0f,
				materialsTechs = 0f,
				informationTechs = 0f,
				lifeTechs = 0f,
				militaryTechs = 0f,
				socialTechs = 0f,
				spaceTechs = 0f,
				preserveLife = 0f
			};
		}
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x0001AD78 File Offset: 0x00018F78
	public static AIValues operator *(AIValues a, AIValues b)
	{
		AIValues aivalues = a;
		aivalues.proAlien *= b.proAlien;
		aivalues.antiAlien *= b.antiAlien;
		aivalues.protectHumanLife *= b.protectHumanLife;
		aivalues.protectAlienLife *= b.protectAlienLife;
		aivalues.dirtyTricks *= b.dirtyTricks;
		aivalues.riskAversion *= b.riskAversion;
		aivalues.protectCouncilors *= b.protectCouncilors;
		aivalues.wantEarthWarCapability *= b.wantEarthWarCapability;
		aivalues.wantSpaceFacilities *= b.wantSpaceFacilities;
		aivalues.wantSpaceWarCapability *= b.wantSpaceWarCapability;
		aivalues.wantPopularity *= b.wantPopularity;
		aivalues.gatherMoney *= b.gatherMoney;
		aivalues.gatherInfluence *= b.gatherInfluence;
		aivalues.gatherOps *= b.gatherOps;
		aivalues.gatherScience *= b.gatherScience;
		aivalues.energyTechs *= b.energyTechs;
		aivalues.materialsTechs *= b.materialsTechs;
		aivalues.informationTechs *= b.informationTechs;
		aivalues.lifeTechs *= b.lifeTechs;
		aivalues.militaryTechs *= b.militaryTechs;
		aivalues.socialTechs *= b.socialTechs;
		aivalues.spaceTechs *= b.spaceTechs;
		aivalues.preserveLife *= b.preserveLife;
		return aivalues;
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x0001AF10 File Offset: 0x00019110
	public static AIValues operator +(AIValues a, AIValues b)
	{
		AIValues aivalues = a;
		aivalues.proAlien += b.proAlien;
		aivalues.antiAlien += b.antiAlien;
		aivalues.protectHumanLife += b.protectHumanLife;
		aivalues.protectAlienLife += b.protectAlienLife;
		aivalues.dirtyTricks += b.dirtyTricks;
		aivalues.riskAversion += b.riskAversion;
		aivalues.protectCouncilors += b.protectCouncilors;
		aivalues.wantEarthWarCapability += b.wantEarthWarCapability;
		aivalues.wantSpaceFacilities += b.wantSpaceFacilities;
		aivalues.wantSpaceWarCapability += b.wantSpaceWarCapability;
		aivalues.wantPopularity += b.wantPopularity;
		aivalues.gatherMoney += b.gatherMoney;
		aivalues.gatherInfluence += b.gatherInfluence;
		aivalues.gatherOps += b.gatherOps;
		aivalues.gatherScience += b.gatherScience;
		aivalues.energyTechs += b.energyTechs;
		aivalues.materialsTechs += b.materialsTechs;
		aivalues.informationTechs += b.informationTechs;
		aivalues.lifeTechs += b.lifeTechs;
		aivalues.militaryTechs += b.militaryTechs;
		aivalues.socialTechs += b.socialTechs;
		aivalues.spaceTechs += b.spaceTechs;
		aivalues.preserveLife += b.preserveLife;
		return aivalues;
	}

	// Token: 0x040005DB RID: 1499
	public float proAlien;

	// Token: 0x040005DC RID: 1500
	public float antiAlien;

	// Token: 0x040005DD RID: 1501
	public float protectHumanLife;

	// Token: 0x040005DE RID: 1502
	public float protectAlienLife;

	// Token: 0x040005DF RID: 1503
	public float dirtyTricks;

	// Token: 0x040005E0 RID: 1504
	public float riskAversion;

	// Token: 0x040005E1 RID: 1505
	public float protectCouncilors;

	// Token: 0x040005E2 RID: 1506
	public float wantEarthWarCapability;

	// Token: 0x040005E3 RID: 1507
	public float wantSpaceFacilities;

	// Token: 0x040005E4 RID: 1508
	public float wantSpaceWarCapability;

	// Token: 0x040005E5 RID: 1509
	public float wantPopularity;

	// Token: 0x040005E6 RID: 1510
	public float gatherMoney;

	// Token: 0x040005E7 RID: 1511
	public float gatherInfluence;

	// Token: 0x040005E8 RID: 1512
	public float gatherOps;

	// Token: 0x040005E9 RID: 1513
	public float gatherScience;

	// Token: 0x040005EA RID: 1514
	public float energyTechs;

	// Token: 0x040005EB RID: 1515
	public float materialsTechs;

	// Token: 0x040005EC RID: 1516
	public float informationTechs;

	// Token: 0x040005ED RID: 1517
	public float lifeTechs;

	// Token: 0x040005EE RID: 1518
	public float militaryTechs;

	// Token: 0x040005EF RID: 1519
	public float socialTechs;

	// Token: 0x040005F0 RID: 1520
	public float spaceTechs;

	// Token: 0x040005F1 RID: 1521
	public float preserveLife;

	// Token: 0x040005F2 RID: 1522
	public float fleetSmalls;

	// Token: 0x040005F3 RID: 1523
	public float fleetMediums;
}
