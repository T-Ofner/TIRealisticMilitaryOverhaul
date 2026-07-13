using System;
using System.Collections.Generic;
using System.Linq;
using ModelShark;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000578 RID: 1400
	public class FleetVisController : SolarSysModelController
	{
		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x000C6DA9 File Offset: 0x000C4FA9
		// (set) Token: 0x060024E9 RID: 9449 RVA: 0x000C6DB1 File Offset: 0x000C4FB1
		public TISpaceFleetState fleetState { get; private set; }

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060024EA RID: 9450 RVA: 0x000C6DBA File Offset: 0x000C4FBA
		// (set) Token: 0x060024EB RID: 9451 RVA: 0x000C6DC2 File Offset: 0x000C4FC2
		public List<GameObject> shipStratControllerObjects { get; private set; }

		// Token: 0x060024EC RID: 9452 RVA: 0x000C6DCC File Offset: 0x000C4FCC
		public override void InitializeModel(SpaceObjectController container)
		{
			this.shipStratControllerObjects = new List<GameObject>();
			base.InitializeModel(container);
			base.name = container.name + " Container";
			this.fleetState = container.spaceObjectState as TISpaceFleetState;
			foreach (TISpaceShipState tispaceShipState in this.fleetState.ships)
			{
				GameObject gameObject = new GameObject(tispaceShipState.ID.ToString() + " Strategy Controller");
				gameObject.transform.SetParent(base.transform);
				gameObject.AddComponent<StrategyShipController>().Initialize(this.shipPrefab, tispaceShipState, this, false);
				this.shipStratControllerObjects.Add(gameObject);
			}
			GameControl.eventManager.AddListener<FleetDisbanded>(new EventManager.EventDelegate<FleetDisbanded>(this.OnFleetDisbanded), null, this.fleetState, false, false);
			base.SetShadowBehavior();
			this.init = true;
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x000C6ED8 File Offset: 0x000C50D8
		public void InitializeForUIAppearanceOnly(TISpaceFleetState fleet)
		{
			this.fleetState = fleet;
			ShipVisController[] componentsInChildren = base.transform.GetComponentsInChildren<ShipVisController>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				ShipVisController shipVisController = componentsInChildren[i];
				shipVisController.SetAsUIVisualization(fleet.ships.SingleOrDefault<TISpaceShipState>((TISpaceShipState x) => x.ID.ToString() == shipVisController.name), true);
			}
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x000C6F3C File Offset: 0x000C513C
		private void OnFleetDisbanded(FleetDisbanded e)
		{
			GameControl.eventManager.RemoveListener<FleetDisbanded>(new EventManager.EventDelegate<FleetDisbanded>(this.OnFleetDisbanded), null);
			if (this != null)
			{
				SpaceObjectController componentInParent = base.GetComponentInParent<SpaceObjectController>();
				componentInParent.symbolController.enabled = false;
				componentInParent.symbolLink.SetActive(false);
				SolarSysModelController modelController = componentInParent.modelController;
				if (modelController != null)
				{
					GameObject gameObject = modelController.gameObject;
					if (gameObject != null)
					{
						gameObject.SetActive(false);
					}
				}
				componentInParent.enabled = false;
				base.enabled = false;
				if (TooltipManager.Instance.TooltipContainer.transform.IsChildOf(componentInParent.transform))
				{
					TooltipManager.Instance.MoveContainerToDummyCanvas(false);
				}
				componentInParent.Invoke("DestroyThis", 15f);
			}
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x000C6FF0 File Offset: 0x000C51F0
		private void OnDisable()
		{
			if (!this.init)
			{
				return;
			}
			foreach (GameObject gameObject in this.shipStratControllerObjects)
			{
				gameObject.GetComponent<StrategyShipController>().ModelController.StopThrusterAudio();
			}
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x000C7054 File Offset: 0x000C5254
		private void OnEnable()
		{
			if (!this.init)
			{
				return;
			}
			foreach (GameObject gameObject in this.shipStratControllerObjects)
			{
				gameObject.GetComponent<StrategyShipController>().SetDirty();
			}
		}

		// Token: 0x04001B56 RID: 6998
		public GameObject shipPrefab;

		// Token: 0x04001B59 RID: 7001
		private bool init;
	}
}
