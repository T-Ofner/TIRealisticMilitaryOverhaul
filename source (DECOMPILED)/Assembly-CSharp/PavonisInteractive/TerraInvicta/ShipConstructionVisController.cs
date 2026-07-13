using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200057E RID: 1406
	public class ShipConstructionVisController : MonoBehaviour
	{
		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x060024FE RID: 9470 RVA: 0x000C72F3 File Offset: 0x000C54F3
		// (set) Token: 0x060024FF RID: 9471 RVA: 0x000C72FB File Offset: 0x000C54FB
		public ShipConstructionQueueItem shipItem { get; private set; }

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06002500 RID: 9472 RVA: 0x000C7304 File Offset: 0x000C5504
		// (set) Token: 0x06002501 RID: 9473 RVA: 0x000C730C File Offset: 0x000C550C
		public TISpaceShipTemplate shipTemplate { get; private set; }

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06002502 RID: 9474 RVA: 0x000C7315 File Offset: 0x000C5515
		// (set) Token: 0x06002503 RID: 9475 RVA: 0x000C731D File Offset: 0x000C551D
		public bool showingShipBuilding { get; private set; }

		// Token: 0x06002504 RID: 9476 RVA: 0x000C7326 File Offset: 0x000C5526
		public void TrackExodusShipConstruction(Transform root, TIDateTime startDate, double daysToCompletion)
		{
			this.daysToCompletion = daysToCompletion;
			this.startDate = startDate;
			this.visRootObject = base.transform;
			this.showingShipBuilding = true;
			this.isExodusProjectModule = true;
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x000C7350 File Offset: 0x000C5550
		public void SetNewShipConstruction(ShipConstructionQueueItem item, float yOffset)
		{
			this.EndShipConstruction();
			this.daysToCompletion = (double)item.daysToCompletion;
			this.startDate = item.startDate;
			this.shipItem = item;
			this.visRootObject = base.transform;
			this.constructionProgress = 0.0;
			this.shipTemplate = item.shipDesign;
			this.yOffset = yOffset;
			this.isExodusProjectModule = false;
			this.showingShipBuilding = true;
			if (base.gameObject.activeInHierarchy)
			{
				this.modelPending = true;
				base.StartCoroutine(this.InitializeShipModelWithDelay());
			}
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x000C73E0 File Offset: 0x000C55E0
		private IEnumerator InitializeShipModelWithDelay()
		{
			yield return null;
			if (TIGameState.Valid(this.shipItem.shipyard))
			{
				this.InitializeShipModel();
			}
			else
			{
				this.showingShipBuilding = false;
			}
			this.modelPending = false;
			yield break;
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x000C73F0 File Offset: 0x000C55F0
		private void InitializeShipModel()
		{
			if (this.shipVisController != null && this.shipTemplate != null)
			{
				this.shipVisController.InitializeModelOnly(this.shipTemplate);
				this.modelShip = base.transform.GetChild(0).gameObject;
				this.modelShip.transform.localPosition = new Vector3(0f, this.yOffset, 0f);
				this.modelShip.transform.localScale = Vector3.one;
				this.modelShip.transform.localRotation = Quaternion.identity;
				this.shipModelController = this.modelShip.GetComponent<ShipModelController>();
				if (this.shipModelController == null)
				{
					this.DestroyParticleEffects();
					global::UnityEngine.Object.Destroy(this.modelShip);
					this.showingShipBuilding = false;
					return;
				}
				this.shipModelController.BuildShip(this.shipVisController, this.shipItem.shipDesign, null, false);
				this.shipModelController.thrusterModel.SetActive(false);
				this.shipModelController.SetRadiatorsActive(this.shipItem.shipDesign, false);
				this.shipModelController.SetWeaponsActive(false);
				this.InstantiateParticleEffects(this.modelShip.transform, this.shipTemplate.isAlien);
				this.showingShipBuilding = true;
			}
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x000C7540 File Offset: 0x000C5740
		public void EndShipConstruction()
		{
			this.daysToCompletion = 0.0;
			this.startDate = null;
			this.DestroyParticleEffects();
			global::UnityEngine.Object.Destroy(this.modelShip);
			this.shipModelController = null;
			this.shipTemplate = null;
			this.yOffset = 0f;
			this.constructionProgress = 0.0;
			this.instantiatedshipPhase = -1;
			this.lastCheckedPercentage = -1.0;
			this.showingShipBuilding = false;
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x000C75BC File Offset: 0x000C57BC
		public double UpdateShipProgress()
		{
			if (base.gameObject.activeInHierarchy)
			{
				if (this.isExodusProjectModule)
				{
					this.constructionProgress = (TITimeState.Now() - this.startDate).TotalDays / this.daysToCompletion;
					if (this.lastCheckedPercentage < this.constructionProgress)
					{
						if (this.constructionProgress < 0.33000001311302185 && this.instantiatedshipPhase < 0)
						{
							this.instantiatedshipPhase = 0;
							if (this.modelShip != null)
							{
								global::UnityEngine.Object.Destroy(this.modelShip);
							}
							this.modelShip = global::UnityEngine.Object.Instantiate<GameObject>(this.projectExodusShipPrefabs[this.instantiatedshipPhase], this.visRootObject);
							this.modelShip.transform.localScale = Vector3.one;
							this.modelShip.transform.localPosition = Vector3.zero;
							this.modelShip.transform.localRotation = Quaternion.identity;
							this.InstantiateParticleEffects(this.modelShip.transform, false);
						}
						else if (this.constructionProgress < 0.6600000262260437 && this.instantiatedshipPhase < 1)
						{
							this.instantiatedshipPhase = 1;
							this.DestroyParticleEffects();
							if (this.modelShip != null)
							{
								global::UnityEngine.Object.Destroy(this.modelShip);
							}
							this.modelShip = global::UnityEngine.Object.Instantiate<GameObject>(this.projectExodusShipPrefabs[this.instantiatedshipPhase], this.visRootObject);
							this.modelShip.transform.localScale = Vector3.one;
							this.modelShip.transform.localPosition = Vector3.zero;
							this.modelShip.transform.localRotation = Quaternion.identity;
							this.InstantiateParticleEffects(this.modelShip.transform, false);
						}
						else if (this.instantiatedshipPhase < 2)
						{
							this.instantiatedshipPhase = 2;
							this.DestroyParticleEffects();
							if (this.modelShip != null)
							{
								global::UnityEngine.Object.Destroy(this.modelShip);
							}
							this.modelShip = global::UnityEngine.Object.Instantiate<GameObject>(this.projectExodusShipPrefabs[this.instantiatedshipPhase], this.visRootObject);
							this.modelShip.transform.localScale = Vector3.one;
							this.modelShip.transform.localPosition = Vector3.zero;
							this.modelShip.transform.localRotation = Quaternion.identity;
							this.InstantiateParticleEffects(this.modelShip.transform, false);
						}
					}
				}
				else
				{
					if (this.modelShip == null && !this.modelPending)
					{
						this.InitializeShipModel();
					}
					if (this.shipModelController != null)
					{
						int num = (int)((double)this.shipModelController.MaxShipBuildSteps * this.constructionProgress);
						if (this.currentBuildStep != num)
						{
							for (int i = 0; i <= num; i++)
							{
								switch (num)
								{
								case 1:
									this.shipModelController.thrusterModel.SetActive(true);
									break;
								case 2:
									this.shipModelController.SetRadiatorsActive(this.shipItem.shipDesign, true);
									break;
								case 3:
									this.shipModelController.SetWeaponsActive(true);
									break;
								}
							}
							this.currentBuildStep = num;
						}
					}
				}
			}
			this.lastCheckedPercentage = this.constructionProgress;
			return this.constructionProgress;
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x000C78EC File Offset: 0x000C5AEC
		private void InstantiateParticleEffects(Transform modelInstance, bool isAlien = false)
		{
			GameObject gameObject = (isAlien ? this.alienConstructionSparkParticlePrefab : this.humanConstructionSparkParticlePrefab);
			MeshRenderer[] componentsInChildren = modelInstance.GetComponentsInChildren<MeshRenderer>();
			this.constructionSparkParticleInstances = new List<GameObject>();
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, meshRenderer.transform.position, meshRenderer.transform.rotation, meshRenderer.transform);
				gameObject2.GetComponent<ParticleSystem>().shape.meshRenderer = meshRenderer;
				this.constructionSparkParticleInstances.Add(gameObject2);
			}
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x000C7978 File Offset: 0x000C5B78
		private void DestroyParticleEffects()
		{
			if (this.constructionSparkParticleInstances == null)
			{
				return;
			}
			for (int i = 0; i < this.constructionSparkParticleInstances.Count; i++)
			{
				global::UnityEngine.Object.Destroy(this.constructionSparkParticleInstances[i]);
			}
			this.constructionSparkParticleInstances.Clear();
		}

		// Token: 0x04001B5C RID: 7004
		private int currentBuildStep;

		// Token: 0x04001B5D RID: 7005
		private double daysToCompletion;

		// Token: 0x04001B5E RID: 7006
		private double lastCheckedPercentage = -1.0;

		// Token: 0x04001B5F RID: 7007
		private TIDateTime startDate;

		// Token: 0x04001B60 RID: 7008
		private GameObject modelShip;

		// Token: 0x04001B61 RID: 7009
		private ShipModelController shipModelController;

		// Token: 0x04001B63 RID: 7011
		private List<GameObject> constructionSparkParticleInstances;

		// Token: 0x04001B64 RID: 7012
		[SerializeField]
		private GameObject[] projectExodusShipPrefabs;

		// Token: 0x04001B65 RID: 7013
		private int instantiatedshipPhase = -1;

		// Token: 0x04001B66 RID: 7014
		private Transform visRootObject;

		// Token: 0x04001B67 RID: 7015
		[SerializeField]
		private ShipVisController shipVisController;

		// Token: 0x04001B68 RID: 7016
		[SerializeField]
		private GameObject humanConstructionSparkParticlePrefab;

		// Token: 0x04001B69 RID: 7017
		[SerializeField]
		private GameObject alienConstructionSparkParticlePrefab;

		// Token: 0x04001B6B RID: 7019
		private float yOffset;

		// Token: 0x04001B6C RID: 7020
		private bool isExodusProjectModule;

		// Token: 0x04001B6D RID: 7021
		private double constructionProgress;

		// Token: 0x04001B6E RID: 7022
		public bool modelPending;
	}
}
