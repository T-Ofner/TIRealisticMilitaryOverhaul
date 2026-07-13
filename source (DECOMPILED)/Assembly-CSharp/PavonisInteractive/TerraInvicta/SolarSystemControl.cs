using System;
using PavonisInteractive.TerraInvicta.Systems.Bootstrap;
using PavonisInteractive.TerraInvicta.Systems.UI;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006E5 RID: 1765
	public class SolarSystemControl : MonoBehaviour
	{
		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x0600290E RID: 10510 RVA: 0x000DAF48 File Offset: 0x000D9148
		private GameObjectDictionary<string> container
		{
			get
			{
				GameObjectDictionary<string> gameObjectDictionary;
				if ((gameObjectDictionary = this._container) == null)
				{
					gameObjectDictionary = (this._container = new GameObjectDictionary<string>("Solar System Container"));
				}
				return gameObjectDictionary;
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x0600290F RID: 10511 RVA: 0x000DAF74 File Offset: 0x000D9174
		private GameObjectDictionary<string> orbitTrailContainer
		{
			get
			{
				GameObjectDictionary<string> gameObjectDictionary;
				if ((gameObjectDictionary = this._orbitTrailContainer) == null)
				{
					gameObjectDictionary = (this._orbitTrailContainer = new GameObjectDictionary<string>("Orbit Trail Container"));
				}
				return gameObjectDictionary;
			}
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x000DAF9E File Offset: 0x000D919E
		public void Awake()
		{
			this.mainCamera = Camera.main;
			this.storedMask = this.mainCamera.cullingMask;
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x000DAFBC File Offset: 0x000D91BC
		public void AddObject(GameObject newObject, bool worldPositionStays = true)
		{
			if (!this.container.Add(newObject.name, newObject, worldPositionStays, false))
			{
				Log.Error("Failed to add object, name already used: " + newObject.name, Array.Empty<object>());
			}
			newObject.layer = LayerMask.NameToLayer("Solar System");
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x000DB009 File Offset: 0x000D9209
		public void DestroySolarSystem()
		{
			GameObjectDictionary<string> container = this._container;
			if (container != null)
			{
				container.Clear(true);
			}
			GameObjectDictionary<string> orbitTrailContainer = this._orbitTrailContainer;
			if (orbitTrailContainer == null)
			{
				return;
			}
			orbitTrailContainer.Clear(true);
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x000DB02E File Offset: 0x000D922E
		public void AddOrbitTrailToContainer(GameObject orbitTrail)
		{
			this.orbitTrailContainer.Add(orbitTrail.name, orbitTrail, false, true);
			orbitTrail.layer = LayerMask.NameToLayer("Solar System");
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x000DB055 File Offset: 0x000D9255
		public void TurnOffOrbitTrails()
		{
			this.orbitTrailContainer.gameObject.SetActive(false);
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x000DB068 File Offset: 0x000D9268
		public void TurnOnOrbitTrails()
		{
			this.orbitTrailContainer.gameObject.SetActive(true);
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x000DB07B File Offset: 0x000D927B
		public void ToggleOrbitTrails()
		{
			this.orbitTrailContainer.gameObject.SetActive(!this.orbitTrailContainer.gameObject.activeSelf);
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x000DB0A0 File Offset: 0x000D92A0
		public void ToggleDistantSymbols()
		{
			this.showDistantSymbols = !this.showDistantSymbols;
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x000DB0B1 File Offset: 0x000D92B1
		public void ToggleProspectData()
		{
			this.showProspectData = !this.showProspectData;
			GameControl.eventManager.TriggerEvent(new ResetProspectSymbols(), null, Array.Empty<object>());
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x000DB0D7 File Offset: 0x000D92D7
		public void ToggleShowAllColonizedBodyNames()
		{
			this.showAllColonizedNames = !this.showAllColonizedNames;
			GameControl.eventManager.TriggerEvent(new ResetShowAllColonizedNames(), null, Array.Empty<object>());
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x000DB100 File Offset: 0x000D9300
		public Transform FindObject(string name)
		{
			GameObject gameObject;
			if (this.container.TryFind(name, out gameObject))
			{
				return gameObject.transform;
			}
			foreach (object obj in this.container.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.name == name)
				{
					return transform;
				}
			}
			return null;
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x000DB188 File Offset: 0x000D9388
		private void OnEnable()
		{
			if (this.isEnabled)
			{
				return;
			}
			this.isEnabled = true;
			this.mainCamera = Camera.main;
			this.orbitTrailContainer.gameObject.SetActive(true);
			this.container.gameObject.layer = LayerMask.NameToLayer("Solar System");
			this.mainCamera.cullingMask = this.storedMask;
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x000DB1EC File Offset: 0x000D93EC
		private void OnDisable()
		{
			if (!this.isEnabled)
			{
				return;
			}
			this.isEnabled = false;
			if (World.Active != null && !this.shuttingDown)
			{
				World.Active.GetExistingManager<CanvasManager>().HideStrategyLayerUIs();
				if (this.orbitTrailContainer != null)
				{
					this.orbitTrailContainer.gameObject.SetActive(false);
				}
				SpaceObjectController[] componentsInChildren = this.container.transform.GetComponentsInChildren<SpaceObjectController>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].TurnOffAmbientAudio();
				}
			}
			this.mainCamera = Camera.main;
			if (this.mainCamera != null)
			{
				this.storedMask = this.mainCamera.cullingMask;
				this.mainCamera.cullingMask &= ~(1 << LayerMask.NameToLayer("Solar System"));
			}
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x000DB2B3 File Offset: 0x000D94B3
		public void DisableSolarSystem()
		{
			this.OnDisable();
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x000DB2BC File Offset: 0x000D94BC
		public void DisableSolarSystemObjectsForSkirmishMode(IScenario scenario)
		{
			this.DisableSolarSystem();
			foreach (SpaceObjectController spaceObjectController in this.container.transform.GetComponentsInChildren<SpaceObjectController>())
			{
				SpaceObjectType objectType = spaceObjectController.spaceObjectState.objectType;
				if (objectType != SpaceObjectType.Star)
				{
					if (objectType != SpaceObjectType.Fleet)
					{
						if (objectType != SpaceObjectType.Hab)
						{
						}
						spaceObjectController.gameObject.SetActive(false);
					}
				}
				else
				{
					spaceObjectController.gameObject.transform.localPosition = new Vector3(5000f, 0f, 0f);
				}
			}
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x000DB33F File Offset: 0x000D953F
		private void OnDestroy()
		{
			this.shuttingDown = true;
		}

		// Token: 0x04001F3F RID: 7999
		[SerializeField]
		private GameObjectDictionary<string> _container;

		// Token: 0x04001F40 RID: 8000
		[SerializeField]
		private GameObjectDictionary<string> _orbitTrailContainer;

		// Token: 0x04001F41 RID: 8001
		private int storedMask;

		// Token: 0x04001F42 RID: 8002
		private bool shuttingDown;

		// Token: 0x04001F43 RID: 8003
		private bool isEnabled;

		// Token: 0x04001F44 RID: 8004
		public bool showDistantSymbols = true;

		// Token: 0x04001F45 RID: 8005
		public bool showProspectData;

		// Token: 0x04001F46 RID: 8006
		public bool showAllColonizedNames = true;

		// Token: 0x04001F47 RID: 8007
		public Camera mainCamera;
	}
}
