using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000557 RID: 1367
	public class NationController : MonoBehaviour
	{
		// Token: 0x06002422 RID: 9250 RVA: 0x000BFCE8 File Offset: 0x000BDEE8
		public void Initialize(TIGameState gamestate, MapController mapVis)
		{
			if (SceneManager.GetActiveScene().name == "RegionVisualizerTestScene")
			{
				if (!this.is3D)
				{
					GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.gameObject);
					gameObject.GetComponent<NationController>().is3D = true;
					gameObject.GetComponent<NationController>().Initialize(gamestate, mapVis);
				}
			}
			else
			{
				this.is3D = true;
			}
			this.nationState = gamestate as TINationState;
			base.gameObject.name = this.nationState.templateName;
			this.mapVisualizer = mapVis;
			base.transform.position = Vector3.zero;
			using (List<TIRegionState>.Enumerator enumerator = this.nationState.regions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIRegionState regionState = enumerator.Current;
					Log.Time("<color=#00cc00>LoadTime:</color> MapController InitializeRegion " + regionState.displayName, delegate
					{
						RegionController component = global::UnityEngine.Object.Instantiate<GameObject>(this.regionControllerPrefab, this.transform).GetComponent<RegionController>();
						if (component != null)
						{
							component.Initialize(regionState, this);
							this.regionVisualizers.Add(component);
						}
					}, false, true);
				}
			}
			GameControl.eventManager.AddListener<NationFlashEvent>(new EventManager.EventDelegate<NationFlashEvent>(this.FlashNation), null, this.nationState, true, false);
			GameControl.eventManager.AddListener<NationStateSelected>(new EventManager.EventDelegate<NationStateSelected>(this.OnNationSelected), null, this.nationState, true, false);
			GameControl.eventManager.AddListener<CurrentOtherStateDeselected>(new EventManager.EventDelegate<CurrentOtherStateDeselected>(this.OnNationDeselected), null, this.nationState, true, false);
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x000BFE58 File Offset: 0x000BE058
		public void SetOutlineWidth(float newWidth)
		{
			foreach (RegionController regionController in this.regionVisualizers)
			{
				regionController.SetWidth(newWidth);
			}
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x000BFEAC File Offset: 0x000BE0AC
		public void SetLiftValue(float newLift)
		{
			foreach (RegionController regionController in this.regionVisualizers)
			{
				regionController.SetLiftValue(newLift);
			}
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x000BFF00 File Offset: 0x000BE100
		public void UpdateRegionsTextures()
		{
			foreach (RegionController regionController in this.regionVisualizers)
			{
				if (regionController.isActiveAndEnabled)
				{
					regionController.RestoreRegionTexture();
				}
			}
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x000BFF5C File Offset: 0x000BE15C
		public void FlashNation(NationFlashEvent e)
		{
			foreach (RegionController regionController in this.regionVisualizers)
			{
				if (regionController.isActiveAndEnabled)
				{
					base.StartCoroutine(regionController.FlashRegion());
				}
			}
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x000BFFC0 File Offset: 0x000BE1C0
		public void OnNationSelected(NationStateSelected e)
		{
			this.UpdateRegionsTextures();
		}

		// Token: 0x06002428 RID: 9256 RVA: 0x000BFFC8 File Offset: 0x000BE1C8
		public void OnNationDeselected(CurrentOtherStateDeselected e)
		{
			this.UpdateRegionsTextures();
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x000BFFD0 File Offset: 0x000BE1D0
		public bool GetCouncilorLocation(TIRegionState region, out Vector3 location)
		{
			foreach (RegionController regionController in this.regionVisualizers)
			{
				if (regionController.region == region && regionController.GetCouncilorLocation(out location))
				{
					return true;
				}
			}
			location = Vector3.zero;
			return false;
		}

		// Token: 0x04001AE4 RID: 6884
		public GameObject regionControllerPrefab;

		// Token: 0x04001AE5 RID: 6885
		public GameStateID nationStateID;

		// Token: 0x04001AE6 RID: 6886
		public TINationState nationState;

		// Token: 0x04001AE7 RID: 6887
		public MapController mapVisualizer;

		// Token: 0x04001AE8 RID: 6888
		public List<RegionController> regionVisualizers;

		// Token: 0x04001AE9 RID: 6889
		public bool is3D;
	}
}
