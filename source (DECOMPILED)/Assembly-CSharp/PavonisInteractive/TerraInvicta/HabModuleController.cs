using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000591 RID: 1425
	public class HabModuleController : MonoBehaviour
	{
		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06002615 RID: 9749 RVA: 0x000CE989 File Offset: 0x000CCB89
		// (set) Token: 0x06002616 RID: 9750 RVA: 0x000CE991 File Offset: 0x000CCB91
		public TIHabState hab { get; private set; }

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06002617 RID: 9751 RVA: 0x000CE99A File Offset: 0x000CCB9A
		// (set) Token: 0x06002618 RID: 9752 RVA: 0x000CE9A2 File Offset: 0x000CCBA2
		public List<MeshRenderer> renderers { get; private set; }

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06002619 RID: 9753 RVA: 0x000CE9AB File Offset: 0x000CCBAB
		// (set) Token: 0x0600261A RID: 9754 RVA: 0x000CE9B3 File Offset: 0x000CCBB3
		public HabModelController habModelController { get; private set; }

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x0600261B RID: 9755 RVA: 0x000CE9BC File Offset: 0x000CCBBC
		// (set) Token: 0x0600261C RID: 9756 RVA: 0x000CE9C4 File Offset: 0x000CCBC4
		public HabModuleUIElementController UIController { get; private set; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x0600261D RID: 9757 RVA: 0x000CE9CD File Offset: 0x000CCBCD
		// (set) Token: 0x0600261E RID: 9758 RVA: 0x000CE9D5 File Offset: 0x000CCBD5
		public bool fullVisualization { get; private set; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x0600261F RID: 9759 RVA: 0x000CE9DE File Offset: 0x000CCBDE
		private string ExodusConstructionID
		{
			get
			{
				return new StringBuilder("ExodusConstructionUpdate").Append(this.habModule.ID).ToString();
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06002620 RID: 9760 RVA: 0x000CEA04 File Offset: 0x000CCC04
		public TIHabModuleState habModule
		{
			get
			{
				if (this._habModuleState == null)
				{
					TIHabState hab = this.hab;
					this._habModuleState = ((hab != null) ? hab.GetModule(this.sector, this.moduleNum) : null) ?? null;
				}
				return this._habModuleState;
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06002621 RID: 9761 RVA: 0x000CEA44 File Offset: 0x000CCC44
		public CombatHabModuleController CombatHabModuleController
		{
			get
			{
				if (!this.habModule.isCombatModule)
				{
					return null;
				}
				CombatHabModuleController combatHabModuleController = base.GetComponent<CombatHabModuleController>();
				if (combatHabModuleController == null)
				{
					combatHabModuleController = base.gameObject.AddComponent<CombatHabModuleController>();
				}
				return combatHabModuleController;
			}
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x000CEA80 File Offset: 0x000CCC80
		public void Initialize(bool includingUIControllers)
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			this.renderers = base.GetComponentsInChildren<MeshRenderer>().ToList<MeshRenderer>();
			this.renderers.ForEach(delegate(MeshRenderer x)
			{
				this.SetNormalColor(x);
			});
			if (this.UIController == null && includingUIControllers)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(GameControl.assetLoader.LoadAsset<GameObject>("ui/StationModuleUI"), base.transform);
				this.UIController = gameObject.GetComponent<HabModuleUIElementController>();
				this.UIController.SetController(this);
			}
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x000CEB08 File Offset: 0x000CCD08
		public void SetHighlightColor(MeshRenderer rend)
		{
			if (this.fullVisualization)
			{
				rend.material.color = TIUtilities.UIHighlightColor;
			}
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x000CEB22 File Offset: 0x000CCD22
		public void SetNormalColor(MeshRenderer rend)
		{
			rend.material.color = Color.white;
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x000CEB34 File Offset: 0x000CCD34
		public void SetModuleValue(TIHabState hab, HabModelController habModelController, bool fullVisualization)
		{
			this.hab = hab;
			this.habModelController = habModelController;
			this.fullVisualization = fullVisualization;
			if (fullVisualization)
			{
				GameControl.eventManager.AddListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.OnHabModuleUpdated), null, this.habModule, false, false);
			}
			this.UIController.Initialize(this.habModule);
			this.highlighted = false;
			this.UpdateModuleData();
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x000CEB96 File Offset: 0x000CCD96
		private void OnHabModuleUpdated(HabModuleConstructionStatusChange e)
		{
			this.UpdateModuleData();
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x000CEBA0 File Offset: 0x000CCDA0
		public void CreateShipConstructionVisControllerObject()
		{
			if (this.shipVisObject == null)
			{
				this.shipVisObject = global::UnityEngine.Object.Instantiate<GameObject>(this.shipPrefab, this.shipContructionRootObject[this._habModuleState.tier - 1].transform);
				this.shipVisObject.transform.localPosition = Vector3.zero;
				this.shipVisObject.transform.localScale = Vector3.one;
				this.shipVisObject.SetActive(true);
			}
			if (this.shipConstructionVisController == null)
			{
				this.shipConstructionVisController = this.shipVisObject.GetComponent<ShipConstructionVisController>();
			}
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x000CEC3C File Offset: 0x000CCE3C
		public void UpdateModuleData()
		{
			if (base.isActiveAndEnabled)
			{
				if (TIGameState.Valid(this.habModule))
				{
					if (this.habModule.moduleTemplate != this.initializedModuleTemplate)
					{
						this.initializedModuleTemplate = this.habModule.moduleTemplate;
						if (this.habModule.hasModule)
						{
							if (!this.projectExodusStarted && this.habModule.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.InterstellarLaunchModule))
							{
								this.shipyard = false;
								this.projectExodusStarted = true;
								this.exodusConstructionTimeEvent = TITimeState.Now();
								double totalDays = (this.habModule.completionDate - this.exodusConstructionTimeEvent.ExportTime()).TotalDays;
								TIDateTime tidateTime = this.exodusConstructionTimeEvent;
								string exodusConstructionID = this.ExodusConstructionID;
								TITimeEvent.CreateNewTimeEvent(tidateTime, this.habModule, null, null, exodusConstructionID, false, false, TITimeQueueRepeatType.Day, 1, true, false);
								GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.UpdateShipConstructionAssets), this.ExodusConstructionID, null, true, false);
								this.CreateShipConstructionVisControllerObject();
								this.shipConstructionVisController.TrackExodusShipConstruction(this.ExodusShipRootObject, this.exodusConstructionTimeEvent, totalDays);
							}
							else
							{
								if (this.projectExodusStarted && !this.habModule.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.InterstellarLaunchModule))
								{
									this.exodusConstructionTimeEvent = null;
									this.ExodusShipRootObject = null;
									GameControl.eventManager.RemoveListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.UpdateShipConstructionAssets), this.ExodusConstructionID);
								}
								bool flag = this.shipyard;
								this.shipyard = this.habModule.moduleTemplate.allowsShipConstruction;
								if (!flag && this.shipyard)
								{
									this.CreateShipConstructionVisControllerObject();
									this.AddListeners();
								}
								else if (flag && !this.shipyard)
								{
									if (this.shipConstructionVisController.showingShipBuilding)
									{
										this.shipConstructionVisController.EndShipConstruction();
									}
									this.RemoveListeners();
								}
							}
						}
						else if (this.projectExodusStarted)
						{
							this.projectExodusStarted = false;
							this.exodusConstructionTimeEvent = null;
							this.ExodusShipRootObject = null;
							GameControl.eventManager.RemoveListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.UpdateShipConstructionAssets), this.ExodusConstructionID);
							if (this.shipConstructionVisController.showingShipBuilding)
							{
								this.shipConstructionVisController.EndShipConstruction();
							}
						}
						else if (this.shipyard)
						{
							this.shipyard = false;
							this.shipConstructionVisController.EndShipConstruction();
						}
					}
					if (this.projectExodusStarted)
					{
						if (this.shipConstructionVisController.UpdateShipProgress() >= 1.0)
						{
							this.projectExodusStarted = false;
							this.exodusConstructionTimeEvent = null;
							this.ExodusShipRootObject = null;
							GameControl.eventManager.RemoveListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.UpdateShipConstructionAssets), this.ExodusConstructionID);
							if (this.shipConstructionVisController.showingShipBuilding)
							{
								this.shipConstructionVisController.EndShipConstruction();
							}
							this.gameTime.CancelTimeEvent(this.ExodusConstructionID, this.habModule, null, null, this.exodusConstructionTimeEvent);
							return;
						}
					}
					else if (this.shipyard)
					{
						if (this.habModule.buildingShip)
						{
							ShipConstructionQueueItem currentShipConstructionQueueItem = this.habModule.currentShipConstructionQueueItem;
							if (this.shipConstructionVisController.shipItem != currentShipConstructionQueueItem || this.shipConstructionVisController.shipTemplate == null)
							{
								if (currentShipConstructionQueueItem != null)
								{
									this.shipConstructionVisController.SetNewShipConstruction(currentShipConstructionQueueItem, currentShipConstructionQueueItem.shipDesign.hullTemplate.shipyardyOffset[this.habModule.moduleTemplate.tier - 1]);
								}
								else
								{
									this.shipConstructionVisController.EndShipConstruction();
								}
							}
							this.shipConstructionVisController.UpdateShipProgress();
							return;
						}
						if (this.shipConstructionVisController.showingShipBuilding)
						{
							this.shipConstructionVisController.EndShipConstruction();
							return;
						}
					}
				}
				else
				{
					this.projectExodusStarted = false;
					this.exodusConstructionTimeEvent = null;
					this.ExodusShipRootObject = null;
					this.shipyard = false;
				}
			}
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x000CEFD8 File Offset: 0x000CD1D8
		public void DuplicateMaterialsForUIDisplay()
		{
			foreach (MeshRenderer meshRenderer in this.renderers)
			{
				int num = 0;
				Material[] materials = meshRenderer.materials;
				for (int i = 0; i < materials.Length; i++)
				{
					Material material = new Material(materials[i]);
					meshRenderer.materials[num++] = material;
				}
				this.SetNormalColor(meshRenderer);
			}
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x000CF060 File Offset: 0x000CD260
		private void AddListeners()
		{
			if (this.shipyard || this.projectExodusStarted)
			{
				GameControl.eventManager.AddListener<ShipConstructionUpdated>(new EventManager.EventDelegate<ShipConstructionUpdated>(this.UpdateShipConstructionAssets), null, this.habModule, false, false);
				GameControl.eventManager.AddListener<ShipConstructionCompleted>(new EventManager.EventDelegate<ShipConstructionCompleted>(this.ShipConstructionCompleted), null, this.habModule, false, false);
			}
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x000CF0BB File Offset: 0x000CD2BB
		private void RemoveListeners()
		{
			GameControl.eventManager.RemoveListener<ShipConstructionUpdated>(new EventManager.EventDelegate<ShipConstructionUpdated>(this.UpdateShipConstructionAssets), null);
			GameControl.eventManager.RemoveListener<ShipConstructionCompleted>(new EventManager.EventDelegate<ShipConstructionCompleted>(this.ShipConstructionCompleted), null);
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x000CF0EB File Offset: 0x000CD2EB
		private void ShipConstructionCompleted(ShipConstructionCompleted e)
		{
			this.UpdateModuleData();
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x000CF0F3 File Offset: 0x000CD2F3
		private void UpdateShipConstructionAssets(TimeEventStart e)
		{
			this.UpdateModuleData();
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x000CF0FB File Offset: 0x000CD2FB
		private void UpdateShipConstructionAssets(ShipConstructionUpdated e)
		{
			this.UpdateModuleData();
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x000CF104 File Offset: 0x000CD304
		public void DestroyHabModule(TIFactionState destroyer)
		{
			GameObject gameObject;
			AssetCacheManager.destructionSequencePrefabs.TryGetValue(this._habModuleState.moduleTemplate.stationDestructionResource, out gameObject);
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, base.transform);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			base.StartCoroutine(this.DestroyModuleDelayed(destroyer, 1.9f));
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x000CF16C File Offset: 0x000CD36C
		private IEnumerator DestroyModuleDelayed(TIFactionState destroyer, float delay)
		{
			yield return delay;
			this._habModuleState.hab.DestroyModule(destroyer, this._habModuleState, false, false, true, 0f, true, false);
			yield break;
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x000CF189 File Offset: 0x000CD389
		private void OnEnable()
		{
			this.UpdateModuleData();
			this.AddListeners();
			if (this.fullVisualization && this.UIController != null)
			{
				this.UIController.gameObject.SetActive(true);
			}
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x000CF1C0 File Offset: 0x000CD3C0
		private void OnDisable()
		{
			List<MeshRenderer> renderers = this.renderers;
			if (renderers != null)
			{
				renderers.ForEach(delegate(MeshRenderer x)
				{
					this.SetNormalColor(x);
				});
			}
			if (this.UIController != null)
			{
				this.UIController.gameObject.SetActive(false);
			}
			this.highlighted = false;
			this.RemoveListeners();
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x000CF218 File Offset: 0x000CD418
		public void OnDestroy()
		{
			this.RemoveListeners();
			if (this.projectExodusStarted && this.habModule != null)
			{
				GameControl.eventManager.RemoveListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.UpdateShipConstructionAssets), this.ExodusConstructionID);
			}
			this._habModuleState = null;
			GameControl.eventManager.RemoveListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.OnHabModuleUpdated), null);
			if (!this.fullVisualization)
			{
				foreach (MeshRenderer meshRenderer in this.renderers)
				{
					Material[] materials = meshRenderer.materials;
					for (int i = 0; i < materials.Length; i++)
					{
						global::UnityEngine.Object.Destroy(materials[i]);
					}
				}
			}
		}

		// Token: 0x04001C07 RID: 7175
		public int sector;

		// Token: 0x04001C08 RID: 7176
		public int moduleNum;

		// Token: 0x04001C09 RID: 7177
		public bool highlighted;

		// Token: 0x04001C0F RID: 7183
		private TIHabModuleState _habModuleState;

		// Token: 0x04001C10 RID: 7184
		private TIHabModuleTemplate initializedModuleTemplate;

		// Token: 0x04001C11 RID: 7185
		public Transform ExodusShipRootObject;

		// Token: 0x04001C12 RID: 7186
		public Transform[] shipContructionRootObject;

		// Token: 0x04001C13 RID: 7187
		public GameObject shipPrefab;

		// Token: 0x04001C14 RID: 7188
		private bool shipyard;

		// Token: 0x04001C15 RID: 7189
		private bool projectExodusStarted;

		// Token: 0x04001C16 RID: 7190
		private GameObject shipVisObject;

		// Token: 0x04001C17 RID: 7191
		private ShipConstructionVisController shipConstructionVisController;

		// Token: 0x04001C18 RID: 7192
		private GameTimeManager gameTime;

		// Token: 0x04001C19 RID: 7193
		private TIDateTime exodusConstructionTimeEvent;
	}
}
