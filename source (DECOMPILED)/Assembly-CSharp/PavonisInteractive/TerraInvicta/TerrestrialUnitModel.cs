using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000544 RID: 1348
	public class TerrestrialUnitModel : MonoBehaviour
	{
		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x0600228B RID: 8843 RVA: 0x000B3434 File Offset: 0x000B1634
		public Animator Animator
		{
			get
			{
				if (!this.animatorInitialized)
				{
					this.animator = base.GetComponent<Animator>();
					this.animatorInitialized = true;
				}
				return this.animator;
			}
		}

		// Token: 0x0600228C RID: 8844 RVA: 0x000B3457 File Offset: 0x000B1657
		private void Start()
		{
			this.OnFire = (TerrestrialUnitModel.OnFireDelegate)Delegate.Combine(this.OnFire, new TerrestrialUnitModel.OnFireDelegate(delegate
			{
				if (this.FireEffectPrefab == null)
				{
					return;
				}
				global::UnityEngine.Object.Instantiate<GameObject>(this.FireEffectPrefab, this.FirePosition).transform.localPosition = Vector3.zero;
			}));
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x000B347B File Offset: 0x000B167B
		public void AnimationEvent_Fire()
		{
			if (this != null && this.OnFire != null)
			{
				this.OnFire();
			}
		}

		// Token: 0x040019EA RID: 6634
		private Animator animator;

		// Token: 0x040019EB RID: 6635
		private bool animatorInitialized;

		// Token: 0x040019EC RID: 6636
		public Transform FirePosition;

		// Token: 0x040019ED RID: 6637
		public GameObject FireEffectPrefab;

		// Token: 0x040019EE RID: 6638
		private TerrestrialUnitModel.OnFireDelegate OnFire;

		// Token: 0x02000CB9 RID: 3257
		// (Invoke) Token: 0x06006D56 RID: 27990
		public delegate void OnFireDelegate();
	}
}
