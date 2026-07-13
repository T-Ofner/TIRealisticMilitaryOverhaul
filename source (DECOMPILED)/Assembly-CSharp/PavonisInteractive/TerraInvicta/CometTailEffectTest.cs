using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005A1 RID: 1441
	public class CometTailEffectTest : MonoBehaviour
	{
		// Token: 0x0600272C RID: 10028 RVA: 0x000D69BD File Offset: 0x000D4BBD
		private void Start()
		{
			this._particleSystems = this._cometTransform.GetComponentsInChildren<ParticleSystem>();
		}

		// Token: 0x0600272D RID: 10029 RVA: 0x000D69D0 File Offset: 0x000D4BD0
		private void Update()
		{
			this._cometTransform.position = this.GetPosition(Time.time);
		}

		// Token: 0x0600272E RID: 10030 RVA: 0x000D69E8 File Offset: 0x000D4BE8
		private Vector3 GetPosition(float time)
		{
			float num = this._a * Mathf.Cos(this._speed * time * 3.1415927f) + this._orbitTarget.position.x;
			float num2 = this._b * Mathf.Sin(this._speed * time * 3.1415927f) + this._orbitTarget.position.z;
			return new Vector3(num, this._orbitTarget.position.y, num2);
		}

		// Token: 0x04001CD4 RID: 7380
		[SerializeField]
		private Transform _cometTransform;

		// Token: 0x04001CD5 RID: 7381
		[SerializeField]
		private Transform _orbitTarget;

		// Token: 0x04001CD6 RID: 7382
		[SerializeField]
		private float _a = 5f;

		// Token: 0x04001CD7 RID: 7383
		[SerializeField]
		private float _b = 3f;

		// Token: 0x04001CD8 RID: 7384
		[SerializeField]
		private float _speed = 1f;

		// Token: 0x04001CD9 RID: 7385
		private ParticleSystem[] _particleSystems;
	}
}
