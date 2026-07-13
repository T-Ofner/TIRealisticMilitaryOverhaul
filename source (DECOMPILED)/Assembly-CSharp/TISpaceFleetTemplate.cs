using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003E9 RID: 1001
public class TISpaceFleetTemplate : TISpaceAssetTemplate
{
	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x060013C6 RID: 5062 RVA: 0x0005CCFE File Offset: 0x0005AEFE
	public TIFactionTemplate factionTemplate
	{
		get
		{
			return TemplateManager.Find<TIFactionTemplate>(this.factionName, false);
		}
	}

	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x060013C7 RID: 5063 RVA: 0x0005CD0C File Offset: 0x0005AF0C
	public Formation defaultFormation
	{
		get
		{
			if (TemplateManager.Find<TIFormationTemplate>(this.formationName, false) == null)
			{
				this.formationName = "Convoy";
			}
			return new Formation(this.formationName, this.formationFocus, FormationSpacing.Loose, this.formationConcentration);
		}
	}

	// Token: 0x060013C8 RID: 5064 RVA: 0x0005CD40 File Offset: 0x0005AF40
	public override TIGameState CreateGameState()
	{
		this.objectType = SpaceObjectType.Fleet;
		this.modelResource = "ships/FleetContainer";
		this.modelScale = 1000f;
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TISpaceFleetState>();
		}
		return tigameState;
	}

	// Token: 0x060013C9 RID: 5065 RVA: 0x0005CD81 File Offset: 0x0005AF81
	public TISpaceFleetTemplate(string dataNameToSet)
	{
		base.dataName = dataNameToSet;
	}

	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x060013CA RID: 5066 RVA: 0x0005CD90 File Offset: 0x0005AF90
	public List<TISpaceFleetTemplate.ShipFleetDefinition> filteredShipsInFleet
	{
		get
		{
			return this.shipsInFleet.Where<TISpaceFleetTemplate.ShipFleetDefinition>((TISpaceFleetTemplate.ShipFleetDefinition x) => !string.IsNullOrEmpty(x.shipTemplateName)).ToList<TISpaceFleetTemplate.ShipFleetDefinition>();
		}
	}

	// Token: 0x0400119C RID: 4508
	public List<TISpaceFleetTemplate.ShipFleetDefinition> shipsInFleet;

	// Token: 0x0400119D RID: 4509
	public string factionName;

	// Token: 0x0400119E RID: 4510
	public FormationSpacing formationSpacing;

	// Token: 0x0400119F RID: 4511
	public string formationName;

	// Token: 0x040011A0 RID: 4512
	public FormationConcentration formationConcentration;

	// Token: 0x040011A1 RID: 4513
	public FormationFocus formationFocus;

	// Token: 0x02000BDD RID: 3037
	public struct ShipFleetDefinition
	{
		// Token: 0x06006A1E RID: 27166 RVA: 0x002F8188 File Offset: 0x002F6388
		public ShipFleetDefinition(string shipTemplateName)
		{
			this.shipTemplateName = shipTemplateName;
		}

		// Token: 0x04004BD5 RID: 19413
		public string shipTemplateName;
	}
}
