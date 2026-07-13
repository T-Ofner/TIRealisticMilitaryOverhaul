using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000147 RID: 327
public struct DesiredShipClass
{
	// Token: 0x17000099 RID: 153
	// (get) Token: 0x06000507 RID: 1287 RVA: 0x000162B5 File Offset: 0x000144B5
	public TISpaceShipTemplate shipClass
	{
		get
		{
			return TemplateManager.Find<TISpaceShipTemplate>(this.shipDataName, false);
		}
	}

	// Token: 0x06000508 RID: 1288 RVA: 0x000162C4 File Offset: 0x000144C4
	public DesiredShipClass(FactionGoal_Fleet associatedFactionGoal, TISpaceShipTemplate ship)
	{
		this.shipDataName = ship.dataName;
		this.associatedFactionGoal = associatedFactionGoal;
		TISpaceFleetState tispaceFleetState;
		if ((tispaceFleetState = associatedFactionGoal.assignedFleet) == null)
		{
			TIGameState tigameState = associatedFactionGoal.target();
			tispaceFleetState = ((tigameState != null) ? tigameState.ref_spaceObject : null) ?? associatedFactionGoal.location();
		}
		this.destination = tispaceFleetState;
	}

	// Token: 0x0400022F RID: 559
	public string shipDataName;

	// Token: 0x04000230 RID: 560
	public TIGameState destination;

	// Token: 0x04000231 RID: 561
	public FactionGoal_Fleet associatedFactionGoal;
}
