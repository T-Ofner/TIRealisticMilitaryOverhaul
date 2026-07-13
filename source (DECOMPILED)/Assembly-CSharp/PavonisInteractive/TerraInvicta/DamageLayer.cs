using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005A2 RID: 1442
	public class DamageLayer : MonoBehaviour
	{
		// Token: 0x06002730 RID: 10032 RVA: 0x000D6A8B File Offset: 0x000D4C8B
		private void Start()
		{
			ShipModelController component = base.GetComponent<ShipModelController>();
			this.refShipState = ((component != null) ? component.GetRefShipState() : null);
		}

		// Token: 0x06002731 RID: 10033 RVA: 0x000D6AA8 File Offset: 0x000D4CA8
		private void OnEnable()
		{
			this.SyncDamageVisualizations();
			foreach (Renderer renderer in this._shipRenderers)
			{
				Material[] materials = renderer.materials;
				this._originalMaterials[renderer] = materials;
				List<Material> list = new List<Material>();
				list.AddRange(materials);
				Material material = new Material(this._shipDamageMaterial);
				this._damageMaterials.Add(material);
				list.Add(material);
				renderer.materials = list.ToArray();
			}
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x000D6B28 File Offset: 0x000D4D28
		private void OnDisable()
		{
			foreach (Renderer renderer in this._shipRenderers)
			{
				renderer.materials = this._originalMaterials[renderer];
			}
			for (int j = this._damageMaterials.Count - 1; j >= 0; j--)
			{
				global::UnityEngine.Object.Destroy(this._damageMaterials[j]);
			}
			this._damageMaterials.Clear();
		}

		// Token: 0x06002733 RID: 10035 RVA: 0x000D6B94 File Offset: 0x000D4D94
		private void LateUpdate()
		{
			Vector4[] array = new Vector4[8];
			for (int i = 0; i < 8; i++)
			{
				if (i < this._damagePoints.Count)
				{
					array[i] = this._damagePoints[i];
				}
				else
				{
					array[i] = Vector4.zero;
				}
			}
			foreach (Material material in this._damageMaterials)
			{
				material.SetInt(DamageLayer.s_uDamagePointArrayLength, this._damagePoints.Count);
				material.SetVectorArray(DamageLayer.s_uDamagePointArray, array);
			}
			if (this._clearDamageOnUpdate)
			{
				this.ClearDamagePoints();
			}
		}

		// Token: 0x06002734 RID: 10036 RVA: 0x000D6C50 File Offset: 0x000D4E50
		public void AddDamagePoint(Vector3 hitPosition, float radius, DamageType damageType)
		{
			if (!TIGameState.Valid(this.refShipState))
			{
				return;
			}
			this.refShipState.SyncDamageVisuals();
			radius = Mathf.Clamp(radius * ((float)(this._damagePoints.Count + 1) * 1.02f), 1f, 50f);
			float num = Mathf.Min(0.99f, (float)damageType / 2f);
			float packedFloat = DamageLayer.GetPackedFloat(Mathf.Min(50.1f, radius / 50.1f), num);
			this._damagePoints.Add(new Vector4(hitPosition.x, hitPosition.y, hitPosition.z, packedFloat));
			if (this._damagePoints.Count > 8)
			{
				this._damagePoints = this._damagePoints.OrderByDescending<Vector4, float>((Vector4 o) => o.w).ToList<Vector4>();
				this._damagePoints.RemoveAt(this._damagePoints.Count - 1);
			}
		}

		// Token: 0x06002735 RID: 10037 RVA: 0x000D6D48 File Offset: 0x000D4F48
		public static Vector4 AddDamagePointInternal(Vector3 hitPosition, float radius, DamageType damageType)
		{
			float num = Mathf.Min(0.99f, (float)damageType / 2f);
			float packedFloat = DamageLayer.GetPackedFloat(Mathf.Min(50.1f, radius / 50.1f), num);
			return new Vector4(hitPosition.x, hitPosition.y, hitPosition.z, packedFloat);
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x000D6D98 File Offset: 0x000D4F98
		public List<Vector4> GetDamagePoints()
		{
			return this._damagePoints;
		}

		// Token: 0x06002737 RID: 10039 RVA: 0x000D6DA0 File Offset: 0x000D4FA0
		public void LoadDamagePoints(List<Vector4> damagePoints)
		{
			this._damagePoints = damagePoints;
		}

		// Token: 0x06002738 RID: 10040 RVA: 0x000D6DA9 File Offset: 0x000D4FA9
		public void SyncDamageVisualizations()
		{
			if (this.refShipState != null)
			{
				this._damagePoints = this.refShipState.damagePoints;
			}
		}

		// Token: 0x06002739 RID: 10041 RVA: 0x000D6DCA File Offset: 0x000D4FCA
		public void ClearDamagePoints()
		{
			this._damagePoints.Clear();
		}

		// Token: 0x0600273A RID: 10042 RVA: 0x000D6DD8 File Offset: 0x000D4FD8
		private static float GetPackedFloat(float a, float b)
		{
			uint num = (uint)(a * 65535f);
			uint num2 = (uint)(b * 65535f);
			return (num << 16) | (num2 & 65535U);
		}

		// Token: 0x0600273B RID: 10043 RVA: 0x000D6E04 File Offset: 0x000D5004
		private static ValueTuple<float, float> GetUnpackedFloat(float f)
		{
			uint num = (uint)f;
			float num2 = (num >> 16) / 65535f;
			float num3 = (num & 65535U) / 65535f;
			return new ValueTuple<float, float>(num2, num3);
		}

		// Token: 0x04001CDA RID: 7386
		private static readonly int s_uDamagePointArray = Shader.PropertyToID("_DamagePointArray");

		// Token: 0x04001CDB RID: 7387
		private static readonly int s_uDamagePointArrayLength = Shader.PropertyToID("_DamagePointArrayLength");

		// Token: 0x04001CDC RID: 7388
		[SerializeField]
		private Material _shipDamageMaterial;

		// Token: 0x04001CDD RID: 7389
		[SerializeField]
		private Renderer[] _shipRenderers;

		// Token: 0x04001CDE RID: 7390
		[SerializeField]
		private bool _clearDamageOnUpdate;

		// Token: 0x04001CDF RID: 7391
		private Dictionary<Renderer, Material[]> _originalMaterials = new Dictionary<Renderer, Material[]>();

		// Token: 0x04001CE0 RID: 7392
		private List<Material> _damageMaterials = new List<Material>();

		// Token: 0x04001CE1 RID: 7393
		private List<Vector4> _damagePoints = new List<Vector4>();

		// Token: 0x04001CE2 RID: 7394
		private TISpaceShipState refShipState;
	}
}
