using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

// Token: 0x02000021 RID: 33
[ExecuteInEditMode]
public class BlitEffect : MonoBehaviour
{
	// Token: 0x060000DF RID: 223 RVA: 0x00007A0F File Offset: 0x00005C0F
	private void Start()
	{
		this._camera.depthTextureMode = DepthTextureMode.DepthNormals;
		this._camera.forceIntoRenderTexture = false;
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00007A29 File Offset: 0x00005C29
	private void OnPreRender()
	{
		this._tempRenderTexture = RenderTexture.GetTemporary(Screen.width, Screen.height, 32, GraphicsFormat.R32G32B32A32_SFloat);
		this._camera.targetTexture = this._tempRenderTexture;
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00007A58 File Offset: 0x00005C58
	private void OnPostRender()
	{
		this._camera.targetTexture = null;
		this._postProcessingMat.SetTexture("_MainTex", this._tempRenderTexture);
		this._postProcessingMat.SetVector("_Point", this._target.position);
		this._postProcessingMat.SetVector("_Direction", this._target.forward);
		Vector3 vector = this._camera.WorldToScreenPoint(this._target.position);
		vector.y *= -1f;
		vector.y += (float)Screen.height;
		this._postProcessingMat.SetVector("_ScreenPoint", vector);
		Graphics.Blit(this._tempRenderTexture, null, this._postProcessingMat);
		RenderTexture.ReleaseTemporary(this._tempRenderTexture);
	}

	// Token: 0x040000CC RID: 204
	public Transform _target;

	// Token: 0x040000CD RID: 205
	public Camera _camera;

	// Token: 0x040000CE RID: 206
	public Material _postProcessingMat;

	// Token: 0x040000CF RID: 207
	private RenderTexture _tempRenderTexture;
}
