using System;
using System.Linq;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Windows.WebCam
{
	// Token: 0x0200028C RID: 652
	[MovedFrom("UnityEngine.XR.WSA.WebCam")]
	[NativeHeader("PlatformDependent/Win/Webcam/CameraParameters.h")]
	[UsedByNativeCode]
	public struct CameraParameters
	{
		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001B2D RID: 6957 RVA: 0x0002B4FC File Offset: 0x000296FC
		// (set) Token: 0x06001B2E RID: 6958 RVA: 0x0002B514 File Offset: 0x00029714
		public float hologramOpacity
		{
			get
			{
				return this.m_HologramOpacity;
			}
			set
			{
				this.m_HologramOpacity = value;
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06001B2F RID: 6959 RVA: 0x0002B520 File Offset: 0x00029720
		// (set) Token: 0x06001B30 RID: 6960 RVA: 0x0002B538 File Offset: 0x00029738
		public float frameRate
		{
			get
			{
				return this.m_FrameRate;
			}
			set
			{
				this.m_FrameRate = value;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06001B31 RID: 6961 RVA: 0x0002B544 File Offset: 0x00029744
		// (set) Token: 0x06001B32 RID: 6962 RVA: 0x0002B55C File Offset: 0x0002975C
		public int cameraResolutionWidth
		{
			get
			{
				return this.m_CameraResolutionWidth;
			}
			set
			{
				this.m_CameraResolutionWidth = value;
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06001B33 RID: 6963 RVA: 0x0002B568 File Offset: 0x00029768
		// (set) Token: 0x06001B34 RID: 6964 RVA: 0x0002B580 File Offset: 0x00029780
		public int cameraResolutionHeight
		{
			get
			{
				return this.m_CameraResolutionHeight;
			}
			set
			{
				this.m_CameraResolutionHeight = value;
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06001B35 RID: 6965 RVA: 0x0002B58C File Offset: 0x0002978C
		// (set) Token: 0x06001B36 RID: 6966 RVA: 0x0002B5A4 File Offset: 0x000297A4
		public CapturePixelFormat pixelFormat
		{
			get
			{
				return this.m_PixelFormat;
			}
			set
			{
				this.m_PixelFormat = value;
			}
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x0002B5B0 File Offset: 0x000297B0
		public CameraParameters(WebCamMode webCamMode)
		{
			this.m_HologramOpacity = 1f;
			this.m_PixelFormat = CapturePixelFormat.BGRA32;
			this.m_FrameRate = 0f;
			this.m_CameraResolutionWidth = 0;
			this.m_CameraResolutionHeight = 0;
			bool flag = webCamMode == WebCamMode.PhotoMode;
			if (flag)
			{
				Resolution resolution = PhotoCapture.SupportedResolutions.OrderByDescending<Resolution, int>((Resolution res) => res.width * res.height).First<Resolution>();
				this.m_CameraResolutionWidth = resolution.width;
				this.m_CameraResolutionHeight = resolution.height;
			}
			else
			{
				bool flag2 = webCamMode == WebCamMode.VideoMode;
				if (flag2)
				{
					Resolution resolution2 = VideoCapture.SupportedResolutions.OrderByDescending<Resolution, int>((Resolution res) => res.width * res.height).First<Resolution>();
					float num = (from fps in VideoCapture.GetSupportedFrameRatesForResolution(resolution2)
						orderby fps descending
						select fps).First<float>();
					this.m_CameraResolutionWidth = resolution2.width;
					this.m_CameraResolutionHeight = resolution2.height;
					this.m_FrameRate = num;
				}
			}
		}

		// Token: 0x040008D4 RID: 2260
		private float m_HologramOpacity;

		// Token: 0x040008D5 RID: 2261
		private float m_FrameRate;

		// Token: 0x040008D6 RID: 2262
		private int m_CameraResolutionWidth;

		// Token: 0x040008D7 RID: 2263
		private int m_CameraResolutionHeight;

		// Token: 0x040008D8 RID: 2264
		private CapturePixelFormat m_PixelFormat;
	}
}
