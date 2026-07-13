using System;
using UnityEngine;

// Token: 0x02000402 RID: 1026
public class RangeSphereController : MonoBehaviour
{
	// Token: 0x06001509 RID: 5385 RVA: 0x00067635 File Offset: 0x00065835
	private void Start()
	{
		if (this._Camera == null)
		{
			this._Camera = Camera.main.transform;
		}
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x00067658 File Offset: 0x00065858
	private void LateUpdate()
	{
		if (this._material != null && this._Camera != null)
		{
			this._material.SetVector("_CameraDirection", this._Camera.forward);
			this._material.SetVector("_CameraPosition", this._Camera.position);
			this._material.SetVector("_ObjectPosition", base.transform.position);
			this._material.SetFloat("_ScaleOffset", base.transform.localScale.x);
		}
	}

	// Token: 0x04001248 RID: 4680
	[SerializeField]
	private Material _material;

	// Token: 0x04001249 RID: 4681
	[SerializeField]
	private Transform _Camera;
}
