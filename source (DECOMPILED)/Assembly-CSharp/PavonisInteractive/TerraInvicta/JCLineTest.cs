using System;
using Shapes;
using UnityEngine;
using UnityEngine.Rendering;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007F5 RID: 2037
	public class JCLineTest : MonoBehaviour
	{
		// Token: 0x060049C4 RID: 18884 RVA: 0x001EE099 File Offset: 0x001EC299
		private void Start()
		{
		}

		// Token: 0x060049C5 RID: 18885 RVA: 0x001EE09B File Offset: 0x001EC29B
		private void Update()
		{
		}

		// Token: 0x060049C6 RID: 18886 RVA: 0x001EE09D File Offset: 0x001EC29D
		public virtual void DrawShapes(Camera cam)
		{
		}

		// Token: 0x060049C7 RID: 18887 RVA: 0x001EE0A0 File Offset: 0x001EC2A0
		private void OnCameraPreRender(Camera cam)
		{
			CameraType cameraType = cam.cameraType;
			if (cameraType == CameraType.Preview || cameraType == CameraType.Reflection)
			{
				return;
			}
			if (this.useCullingMasks && (cam.cullingMask & (1 << base.gameObject.layer)) == 0)
			{
				return;
			}
			this.DrawShapesTest(cam);
		}

		// Token: 0x060049C8 RID: 18888 RVA: 0x001EE0E8 File Offset: 0x001EC2E8
		public void DrawShapesTest(Camera cam)
		{
			using (Draw.Command(cam, CameraEvent.BeforeImageEffects))
			{
				Draw.BlendMode = ShapesBlendMode.Opaque;
				Draw.Thickness = 1f;
				Draw.LineGeometry = LineGeometry.Billboard;
				Draw.ThicknessSpace = ThicknessSpace.Pixels;
				Draw.Color = Color.green;
				global::UnityEngine.Random.InitState(this.seed);
				new PolylinePath();
				for (int i = 0; i < this.lineCount; i++)
				{
					Draw.Line(Vector3.zero, new Vector3(global::UnityEngine.Random.Range(-2f, 2f), global::UnityEngine.Random.Range(-2f, 2f), global::UnityEngine.Random.Range(-2f, 2f)));
				}
			}
		}

		// Token: 0x060049C9 RID: 18889 RVA: 0x001EE1A0 File Offset: 0x001EC3A0
		private void DrawLineTest()
		{
		}

		// Token: 0x060049CA RID: 18890 RVA: 0x001EE1A2 File Offset: 0x001EC3A2
		public virtual void OnEnable()
		{
			Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(this.OnCameraPreRender));
		}

		// Token: 0x060049CB RID: 18891 RVA: 0x001EE1C4 File Offset: 0x001EC3C4
		public virtual void OnDisable()
		{
			Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(this.OnCameraPreRender));
		}

		// Token: 0x04002A8D RID: 10893
		public bool useCullingMasks = true;

		// Token: 0x04002A8E RID: 10894
		[Header("Settings")]
		public int seed;

		// Token: 0x04002A8F RID: 10895
		[Range(1f, 4000f)]
		public int lineCount = 1000;

		// Token: 0x04002A90 RID: 10896
		[Range(1f, 4000f)]
		public int polyLineCount = 180;

		// Token: 0x04002A91 RID: 10897
		public bool use3D;
	}
}
