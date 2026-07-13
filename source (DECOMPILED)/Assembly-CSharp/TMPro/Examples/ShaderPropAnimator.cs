using System;
using System.Collections;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x020004FB RID: 1275
	public class ShaderPropAnimator : MonoBehaviour
	{
		// Token: 0x06001F89 RID: 8073 RVA: 0x000A3F18 File Offset: 0x000A2118
		private void Awake()
		{
			this.m_Renderer = base.GetComponent<Renderer>();
			this.m_Material = this.m_Renderer.material;
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x000A3F37 File Offset: 0x000A2137
		private void Start()
		{
			base.StartCoroutine(this.AnimateProperties());
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x000A3F46 File Offset: 0x000A2146
		private IEnumerator AnimateProperties()
		{
			this.m_frame = global::UnityEngine.Random.Range(0f, 1f);
			for (;;)
			{
				float num = this.GlowCurve.Evaluate(this.m_frame);
				this.m_Material.SetFloat(ShaderUtilities.ID_GlowPower, num);
				this.m_frame += Time.deltaTime * global::UnityEngine.Random.Range(0.2f, 0.3f);
				yield return new WaitForEndOfFrame();
			}
			yield break;
		}

		// Token: 0x040017FD RID: 6141
		private Renderer m_Renderer;

		// Token: 0x040017FE RID: 6142
		private Material m_Material;

		// Token: 0x040017FF RID: 6143
		public AnimationCurve GlowCurve;

		// Token: 0x04001800 RID: 6144
		public float m_frame;
	}
}
