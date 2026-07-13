using System;
using System.Collections;
using TMPro;
using UnityEngine;

// Token: 0x0200041E RID: 1054
public class EnvMapAnimator : MonoBehaviour
{
	// Token: 0x060015F3 RID: 5619 RVA: 0x0006FB3E File Offset: 0x0006DD3E
	private void Awake()
	{
		this.m_textMeshPro = base.GetComponent<TMP_Text>();
		this.m_material = this.m_textMeshPro.fontSharedMaterial;
	}

	// Token: 0x060015F4 RID: 5620 RVA: 0x0006FB5D File Offset: 0x0006DD5D
	private IEnumerator Start()
	{
		Matrix4x4 matrix = default(Matrix4x4);
		for (;;)
		{
			matrix.SetTRS(Vector3.zero, Quaternion.Euler(Time.time * this.RotationSpeeds.x, Time.time * this.RotationSpeeds.y, Time.time * this.RotationSpeeds.z), Vector3.one);
			this.m_material.SetMatrix("_EnvMatrix", matrix);
			yield return null;
		}
		yield break;
	}

	// Token: 0x040013C6 RID: 5062
	public Vector3 RotationSpeeds;

	// Token: 0x040013C7 RID: 5063
	private TMP_Text m_textMeshPro;

	// Token: 0x040013C8 RID: 5064
	private Material m_material;
}
