using System;
using System.Collections;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000561 RID: 1377
	public class EarthSunBlendTESTER : MonoBehaviour
	{
		// Token: 0x0600249F RID: 9375 RVA: 0x000C5309 File Offset: 0x000C3509
		private void Awake()
		{
			Shader.SetGlobalInt("_ShowEarthLights", 1);
			this.earthMeshRenderer = base.GetComponent<MeshRenderer>();
			this._materialBlock = new MaterialPropertyBlock();
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x000C5330 File Offset: 0x000C3530
		private void Start()
		{
			int num = this.numMapRegions;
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
			this.oilList = new float[this.numOilRegions + 1];
			this.oilAnimationList = new float[this.numOilRegions + 1];
			this.oilDisplayList = new float[this.numOilRegions + 1];
			for (int j = 0; j <= this.numOilRegions; j++)
			{
				this.oilList[j] = 0f;
				this.oilAnimationList[j] = 1f;
				this.oilDisplayList[j] = this.oilList[j] * this.oilAnimationList[j];
			}
			this.UpdateRegionGDPValues();
			this.UpdateRegionAlienControlValues(false);
			this.UpdateRegionOilValues();
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x000C5458 File Offset: 0x000C3658
		private void Update()
		{
			Vector3 normalized = (this.SunTransform.position - this.EarthTransform.position).normalized;
			this._materialBlock.SetVector("_SunNormal", normalized);
			if (this.earthMeshRenderer != null)
			{
				this.earthMeshRenderer.SetPropertyBlock(this._materialBlock);
			}
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x000C54C0 File Offset: 0x000C36C0
		public void UpdateRegionGDPValues()
		{
			Log.Warn("UPDATE REGION GDP VALUES", Array.Empty<object>());
			for (int i = 1; i < this.numMapRegions + 1; i++)
			{
				this.gdpList[i] = (this.uniformGDP ? this.normalizedGDP : global::UnityEngine.Random.Range(0f, this.normalizedGDP));
				this.gdpDisplayList[i] = this.gdpList[i] * this.gdpAnimationList[i];
			}
			this.UpdateShader();
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x000C5538 File Offset: 0x000C3738
		public void UpdateRegionAlienControlValues(bool alienControl)
		{
			Log.Warn("UPDATE REGION GDP VALUES", Array.Empty<object>());
			for (int i = 1; i < this.numMapRegions + 1; i++)
			{
				this.alienControlList[i] = (alienControl ? 1f : 0f);
			}
			this.UpdateShader();
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x000C5584 File Offset: 0x000C3784
		public void UpdateRegionOilValues()
		{
			Log.Warn("UPDATE Oil VALUES", Array.Empty<object>());
			for (int i = 1; i < this.numOilRegions + 1; i++)
			{
				this.oilList[i] = (this.uniformOil ? this.normalizedOil : global::UnityEngine.Random.Range(0f, this.normalizedOil));
				this.oilDisplayList[i] = this.oilList[i] * this.oilAnimationList[i];
			}
			this.UpdateShader();
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x000C55FC File Offset: 0x000C37FC
		public void UpdateSpecificGDP()
		{
			this.gdpList[this.targetVisualID] = this.targetNormalizedGDP;
			this.gdpDisplayList[this.targetVisualID] = this.gdpList[this.targetVisualID] * this.gdpAnimationList[this.targetVisualID];
			this.UpdateShader();
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x000C564A File Offset: 0x000C384A
		public void UpdateSpecificAlienControl()
		{
			this.alienControlList[this.targetVisualID] = this.targetAlienControl;
			this.UpdateShader();
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x000C5668 File Offset: 0x000C3868
		public void UpdateSpecificOil()
		{
			this.oilList[this.targetOilID] = this.targetOil;
			this.oilDisplayList[this.targetOilID] = this.oilList[this.targetOilID] * this.oilAnimationList[this.targetOilID];
			this.UpdateShader();
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x000C56B8 File Offset: 0x000C38B8
		private void UpdateShader()
		{
			this._materialBlock.SetFloatArray("_RegionGDP", this.gdpDisplayList);
			this._materialBlock.SetFloatArray("_RegionAlienControl", this.alienControlList);
			this._materialBlock.SetFloatArray("_RegionOil", this.oilDisplayList);
			if (this.earthMeshRenderer != null)
			{
				this.earthMeshRenderer.SetPropertyBlock(this._materialBlock);
			}
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x000C5728 File Offset: 0x000C3928
		private void UpdateSpecificRegionLightValues(int visualID, int oilID, bool sendToShader = true)
		{
			this.gdpList[visualID] = this.normalizedGDP;
			this.gdpDisplayList[visualID] = this.gdpList[visualID] * this.gdpAnimationList[visualID];
			this.oilList[oilID] = this.targetOil;
			this.oilDisplayList[oilID] = this.oilList[oilID] * this.oilAnimationList[oilID];
			if (sendToShader)
			{
				this._materialBlock.SetFloatArray("_RegionGDP", this.gdpDisplayList);
				this._materialBlock.SetFloatArray("_RegionAlienControl", this.alienControlList);
				this._materialBlock.SetFloatArray("_RegionOil", this.oilDisplayList);
				this.earthMeshRenderer.SetPropertyBlock(this._materialBlock);
			}
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x000C57D9 File Offset: 0x000C39D9
		public void HandleNukeRegion()
		{
			Debug.Log("HandleNukeRegion");
			base.StartCoroutine(this.NukeRegion(this.targetVisualID, this.targetOilID));
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000C57FE File Offset: 0x000C39FE
		private IEnumerator NukeRegion(int visualID, int oilID)
		{
			float nukeAnimationLength = this.nukeAnimation.keys[this.nukeAnimation.keys.Length - 1].time;
			float count = 0f;
			Debug.Log(string.Format("NukeRegion {0}", nukeAnimationLength));
			while (count < nukeAnimationLength)
			{
				Debug.Log(string.Format("Nuke animation: {0}, {1}", count, this.nukeAnimation.Evaluate(count)));
				this.gdpAnimationList[visualID] = this.nukeAnimation.Evaluate(count);
				this.oilAnimationList[oilID] = this.nukeAnimation.Evaluate(count);
				this.UpdateSpecificRegionLightValues(visualID, oilID, true);
				count += Time.deltaTime;
				yield return null;
			}
			this.gdpAnimationList[visualID] = this.nukeAnimation.Evaluate(nukeAnimationLength);
			this.oilAnimationList[oilID] = this.nukeAnimation.Evaluate(nukeAnimationLength);
			this.UpdateSpecificRegionLightValues(visualID, oilID, true);
			yield break;
		}

		// Token: 0x04001B3F RID: 6975
		private MeshRenderer earthMeshRenderer;

		// Token: 0x04001B40 RID: 6976
		public Transform SunTransform;

		// Token: 0x04001B41 RID: 6977
		public Transform EarthTransform;

		// Token: 0x04001B42 RID: 6978
		[Header("Region GDP Testing")]
		public bool uniformGDP = true;

		// Token: 0x04001B43 RID: 6979
		private int numMapRegions = 363;

		// Token: 0x04001B44 RID: 6980
		private float[] gdpList;

		// Token: 0x04001B45 RID: 6981
		private float[] gdpAnimationList;

		// Token: 0x04001B46 RID: 6982
		private float[] gdpDisplayList;

		// Token: 0x04001B47 RID: 6983
		private float[] alienControlList;

		// Token: 0x04001B48 RID: 6984
		[Range(0f, 5f)]
		public float normalizedGDP = 3f;

		// Token: 0x04001B49 RID: 6985
		public int targetVisualID;

		// Token: 0x04001B4A RID: 6986
		[Range(0f, 5f)]
		public float targetNormalizedGDP = 3f;

		// Token: 0x04001B4B RID: 6987
		public float targetAlienControl;

		// Token: 0x04001B4C RID: 6988
		[Header("Oil Light Testing")]
		public bool uniformOil = true;

		// Token: 0x04001B4D RID: 6989
		private int numOilRegions = 37;

		// Token: 0x04001B4E RID: 6990
		private float[] oilList;

		// Token: 0x04001B4F RID: 6991
		private float[] oilAnimationList;

		// Token: 0x04001B50 RID: 6992
		private float[] oilDisplayList;

		// Token: 0x04001B51 RID: 6993
		[Range(0f, 50f)]
		public float normalizedOil = 3f;

		// Token: 0x04001B52 RID: 6994
		public int targetOilID;

		// Token: 0x04001B53 RID: 6995
		[Range(0f, 5f)]
		public float targetOil;

		// Token: 0x04001B54 RID: 6996
		[Header("Nuke Animation")]
		[SerializeField]
		private AnimationCurve nukeAnimation;

		// Token: 0x04001B55 RID: 6997
		private MaterialPropertyBlock _materialBlock;
	}
}
