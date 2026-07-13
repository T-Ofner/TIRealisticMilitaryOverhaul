using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000560 RID: 1376
	public class EarthNightLightShaderDriver : MonoBehaviour
	{
		// Token: 0x0600248C RID: 9356 RVA: 0x000C4CD4 File Offset: 0x000C2ED4
		private void Awake()
		{
			this.earthMeshRenderer = base.GetComponent<MeshRenderer>();
			this._materialBlock = new MaterialPropertyBlock();
			this.earthMeshRenderer.SetPropertyBlock(this._materialBlock);
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x000C4CFE File Offset: 0x000C2EFE
		private void Start()
		{
			this.Initialize();
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x000C4D08 File Offset: 0x000C2F08
		private void Update()
		{
			if (this.showEarthLights != TIPlayerProfileManager.showEarthLights)
			{
				this.showEarthLights = TIPlayerProfileManager.showEarthLights;
				this.UpdateRegionLightValues();
			}
			if (!this.showEarthLights && this.geoScapeActive)
			{
				return;
			}
			if (this.earthMeshRenderer == null)
			{
				return;
			}
			Vector3 normalized = (this.SunTransform.position - this.EarthTransform.position).normalized;
			this._materialBlock.SetVector("_SunNormal", normalized);
			this.earthMeshRenderer.SetPropertyBlock(this._materialBlock);
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x000C4D9E File Offset: 0x000C2F9E
		private void OnDisable()
		{
			this.UpdateShowEarthLights();
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x000C4DA6 File Offset: 0x000C2FA6
		public void OnRegionNuked(RegionNuked e)
		{
			this.HandleNukeRegion(e.region);
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x000C4DB4 File Offset: 0x000C2FB4
		public void OnRegionGDPLightsRecalculation(RegionGDPLightsRecalculation e)
		{
			this.UpdateSpecificRegionLightValues(e.region, true);
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x000C4DC3 File Offset: 0x000C2FC3
		public void OnCombatStarts(CombatStarts e)
		{
			this.UpdateShowEarthLights();
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x000C4DCB File Offset: 0x000C2FCB
		public void OnCombatEnds(CombatEnds e)
		{
			this.UpdateShowEarthLights();
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x000C4DD3 File Offset: 0x000C2FD3
		public void OnMapChanged(MapActivationChangedEvent e)
		{
			this.geoScapeActive = e.active;
			this.UpdateShowEarthLights();
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x000C4DE7 File Offset: 0x000C2FE7
		public void RegionChangedOwner(RegionControlChanged e)
		{
			this.UpdateSpecificRegionLightValues(e.region, true);
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x000C4DF8 File Offset: 0x000C2FF8
		public void Initialize()
		{
			if (Shader.GetGlobalFloat("_BlendSpace") != this.BlendSpace)
			{
				Shader.SetGlobalFloat("_BlendSpace", this.BlendSpace);
			}
			this.showEarthLights = TIPlayerProfileManager.showEarthLights;
			this.spaceCombatEnabled = TIGlobalValuesState.isSpaceCombatEnabled;
			this.geoScapeActive = true;
			this.SunTransform = GameStateManager.Sol().gameObjectLink.transform;
			this.EarthTransform = GameStateManager.Earth().gameObjectLink.transform;
			this.mapRegionTemplates = TemplateManager.GetAllTemplates<TIMapRegionTemplate>(true);
			int num = this.mapRegionTemplates.Length;
			this.gdpList = new float[num + 1];
			this.gdpAnimationList = new float[num + 1];
			this.gdpDisplayList = new float[num + 1];
			this.alienControlList = new float[num + 1];
			for (int i = 0; i <= num; i++)
			{
				this.gdpList[i] = 0f;
				this.gdpAnimationList[i] = 1f;
				this.gdpDisplayList[i] = this.gdpList[i] * this.gdpAnimationList[i];
				this.alienControlList[i] = 0f;
			}
			int count = this.mapRegionTemplates.Where<TIMapRegionTemplate>((TIMapRegionTemplate x) => x.oilId != 0).ToList<TIMapRegionTemplate>().Count;
			this.oilList = new float[count + 1];
			this.oilAnimationList = new float[count + 1];
			this.oilDisplayList = new float[count + 1];
			for (int j = 0; j <= count; j++)
			{
				this.oilList[j] = 0f;
				this.oilAnimationList[j] = 1f;
				this.oilDisplayList[j] = this.oilList[j] * this.oilAnimationList[j];
			}
			this.UpdateRegionLightValues();
			GameControl.eventManager.AddListener<RegionNuked>(new EventManager.EventDelegate<RegionNuked>(this.OnRegionNuked), null, null, true, false);
			GameControl.eventManager.AddListener<RegionGDPLightsRecalculation>(new EventManager.EventDelegate<RegionGDPLightsRecalculation>(this.OnRegionGDPLightsRecalculation), null, null, true, false);
			GameControl.eventManager.AddListener<CombatStarts>(new EventManager.EventDelegate<CombatStarts>(this.OnCombatStarts), null, null, true, false);
			GameControl.eventManager.AddListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.OnCombatEnds), null, null, true, false);
			GameControl.eventManager.AddListener<MapActivationChangedEvent>(new EventManager.EventDelegate<MapActivationChangedEvent>(this.OnMapChanged), null, null, false, false);
			GameControl.eventManager.AddListener<RegionControlChanged>(new EventManager.EventDelegate<RegionControlChanged>(this.RegionChangedOwner), null, null, true, false);
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x000C5048 File Offset: 0x000C3248
		public void UpdateRegionLightValues()
		{
			this.UpdateShowEarthLights();
			if (!this.showEarthLights)
			{
				return;
			}
			if (this.earthMeshRenderer == null)
			{
				return;
			}
			if (this.mapRegionTemplates != null)
			{
				for (int i = 1; i <= this.mapRegionTemplates.Length; i++)
				{
					TIRegionState tiregionState = GameStateManager.MapRegionLookup(this.mapRegionTemplates[i - 1].dataName);
					this.UpdateSpecificRegionLightValues(tiregionState, false);
				}
				this.UpdateShader();
			}
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x000C50B4 File Offset: 0x000C32B4
		private void UpdateSpecificRegionLightValues(TIRegionState currentRegion, bool sendToShader = true)
		{
			if (currentRegion != null)
			{
				float num = Mathf.Log10((float)currentRegion.regionalPerCapitaGDP);
				float num2 = Mathf.Pow(10f, 0.398f + 1.234f * num + -0.244f * (num * num));
				float num3 = (1f - num2 / 150f + 0.1f) * 4f - 1.2f;
				int visualId = currentRegion.mapRegionTemplate.visualId;
				this.gdpList[visualId] = num3;
				this.gdpDisplayList[visualId] = this.gdpList[visualId] * this.gdpAnimationList[visualId];
				this.alienControlList[visualId] = (currentRegion.nation.alienNation ? 1f : 0f);
				int oilId = currentRegion.mapRegionTemplate.oilId;
				if (oilId != 0)
				{
					this.oilList[oilId] = (currentRegion.oilRegion ? 1f : 0f);
					this.oilDisplayList[oilId] = this.oilList[oilId] * this.oilAnimationList[oilId];
				}
				if (sendToShader)
				{
					this.UpdateShader();
				}
			}
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x000C51C0 File Offset: 0x000C33C0
		private void UpdateShader()
		{
			this._materialBlock.SetFloatArray("_RegionGDP", this.gdpDisplayList);
			this._materialBlock.SetFloatArray("_RegionAlienControl", this.alienControlList);
			this._materialBlock.SetFloatArray("_RegionOil", this.oilDisplayList);
			this.earthMeshRenderer.SetPropertyBlock(this._materialBlock);
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x000C5220 File Offset: 0x000C3420
		private void UpdateShowEarthLights()
		{
			this.showEarthLights = TIPlayerProfileManager.showEarthLights;
			this.spaceCombatEnabled = GameControl.spaceCombat != null && TIGlobalValuesState.isSpaceCombatEnabled;
			int num = (this.spaceCombatEnabled ? 0 : (this.showEarthLights ? 1 : (this.geoScapeActive ? 0 : 1)));
			if (Shader.GetGlobalInt("_ShowEarthLights") != num)
			{
				Shader.SetGlobalInt("_ShowEarthLights", num);
			}
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x000C528E File Offset: 0x000C348E
		public void HandleNukeRegion(TIRegionState currentRegion)
		{
			base.StartCoroutine(this.NukeRegion(currentRegion));
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x000C529E File Offset: 0x000C349E
		private IEnumerator NukeRegion(TIRegionState currentRegion)
		{
			int visualID = currentRegion.mapRegionTemplate.visualId;
			int oilID = currentRegion.mapRegionTemplate.oilId;
			float nukeAnimationLength = this.nukeAnimation.keys[this.nukeAnimation.keys.Length - 1].time;
			float count = 0f;
			while (count < nukeAnimationLength)
			{
				this.<NukeRegion>g__UpdateRegionAnimations|33_0(currentRegion, visualID, oilID, count);
				count += Time.deltaTime;
				yield return null;
			}
			this.<NukeRegion>g__UpdateRegionAnimations|33_0(currentRegion, visualID, oilID, nukeAnimationLength);
			yield break;
		}

		// Token: 0x0600249E RID: 9374 RVA: 0x000C52D5 File Offset: 0x000C34D5
		[CompilerGenerated]
		private void <NukeRegion>g__UpdateRegionAnimations|33_0(TIRegionState currentRegion, int visualID, int oilID, float count)
		{
			this.gdpAnimationList[visualID] = this.nukeAnimation.Evaluate(count);
			this.oilAnimationList[oilID] = this.nukeAnimation.Evaluate(count);
			this.UpdateSpecificRegionLightValues(currentRegion, true);
		}

		// Token: 0x04001B2E RID: 6958
		[SerializeField]
		[Range(0.01f, 0.99f)]
		private float BlendSpace = 0.25f;

		// Token: 0x04001B2F RID: 6959
		[SerializeField]
		private AnimationCurve nukeAnimation;

		// Token: 0x04001B30 RID: 6960
		private MeshRenderer earthMeshRenderer;

		// Token: 0x04001B31 RID: 6961
		private Transform SunTransform;

		// Token: 0x04001B32 RID: 6962
		private Transform EarthTransform;

		// Token: 0x04001B33 RID: 6963
		private TIMapRegionTemplate[] mapRegionTemplates;

		// Token: 0x04001B34 RID: 6964
		private float[] gdpList;

		// Token: 0x04001B35 RID: 6965
		private float[] gdpAnimationList;

		// Token: 0x04001B36 RID: 6966
		private float[] gdpDisplayList;

		// Token: 0x04001B37 RID: 6967
		private float[] alienControlList;

		// Token: 0x04001B38 RID: 6968
		private float[] oilList;

		// Token: 0x04001B39 RID: 6969
		private float[] oilAnimationList;

		// Token: 0x04001B3A RID: 6970
		private float[] oilDisplayList;

		// Token: 0x04001B3B RID: 6971
		private MaterialPropertyBlock _materialBlock;

		// Token: 0x04001B3C RID: 6972
		private bool showEarthLights = true;

		// Token: 0x04001B3D RID: 6973
		private bool spaceCombatEnabled;

		// Token: 0x04001B3E RID: 6974
		private bool geoScapeActive = true;
	}
}
