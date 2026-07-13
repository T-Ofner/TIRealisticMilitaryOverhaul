using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Windows.WebCam
{
	// Token: 0x0200028B RID: 651
	[MovedFrom("UnityEngine.XR.WSA.WebCam")]
	[NativeHeader("PlatformDependent/Win/Webcam/WebCam.h")]
	[StaticAccessor("WebCam::GetInstance()", StaticAccessorType.Dot)]
	public class WebCam
	{
		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06001B2B RID: 6955
		public static extern WebCamMode Mode
		{
			[NativeName("GetWebCamMode")]
			[NativeConditional("(PLATFORM_WIN || PLATFORM_WINRT) && !PLATFORM_XBOXONE")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}
	}
}
