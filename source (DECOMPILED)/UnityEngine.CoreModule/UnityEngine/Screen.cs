using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine
{
	// Token: 0x02000113 RID: 275
	[StaticAccessor("GetScreenManager()", StaticAccessorType.Dot)]
	[NativeHeader("Runtime/Graphics/ScreenManager.h")]
	[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
	public sealed class Screen
	{
		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060007B0 RID: 1968
		public static extern int width
		{
			[NativeMethod(Name = "GetWidth", IsThreadSafe = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060007B1 RID: 1969
		public static extern int height
		{
			[NativeMethod(Name = "GetHeight", IsThreadSafe = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060007B2 RID: 1970
		public static extern float dpi
		{
			[NativeName("GetDPI")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x060007B3 RID: 1971
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void RequestOrientation(ScreenOrientation orient);

		// Token: 0x060007B4 RID: 1972
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern ScreenOrientation GetScreenOrientation();

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x0000BD54 File Offset: 0x00009F54
		// (set) Token: 0x060007B6 RID: 1974 RVA: 0x0000BD6C File Offset: 0x00009F6C
		public static ScreenOrientation orientation
		{
			get
			{
				return Screen.GetScreenOrientation();
			}
			set
			{
				bool flag = value == ScreenOrientation.Unknown;
				if (flag)
				{
					Debug.Log("ScreenOrientation.Unknown is deprecated. Please use ScreenOrientation.AutoRotation");
					value = ScreenOrientation.AutoRotation;
				}
				Screen.RequestOrientation(value);
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060007B7 RID: 1975
		// (set) Token: 0x060007B8 RID: 1976
		[NativeProperty("ScreenTimeout")]
		public static extern int sleepTimeout
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x060007B9 RID: 1977
		[NativeName("GetIsOrientationEnabled")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool IsOrientationEnabled(EnabledOrientation orient);

		// Token: 0x060007BA RID: 1978
		[NativeName("SetIsOrientationEnabled")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetOrientationEnabled(EnabledOrientation orient, bool enabled);

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x0000BD9C File Offset: 0x00009F9C
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x0000BDB4 File Offset: 0x00009FB4
		public static bool autorotateToPortrait
		{
			get
			{
				return Screen.IsOrientationEnabled(EnabledOrientation.kAutorotateToPortrait);
			}
			set
			{
				Screen.SetOrientationEnabled(EnabledOrientation.kAutorotateToPortrait, value);
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x0000BDC0 File Offset: 0x00009FC0
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x0000BDD8 File Offset: 0x00009FD8
		public static bool autorotateToPortraitUpsideDown
		{
			get
			{
				return Screen.IsOrientationEnabled(EnabledOrientation.kAutorotateToPortraitUpsideDown);
			}
			set
			{
				Screen.SetOrientationEnabled(EnabledOrientation.kAutorotateToPortraitUpsideDown, value);
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x0000BDE4 File Offset: 0x00009FE4
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x0000BDFC File Offset: 0x00009FFC
		public static bool autorotateToLandscapeLeft
		{
			get
			{
				return Screen.IsOrientationEnabled(EnabledOrientation.kAutorotateToLandscapeLeft);
			}
			set
			{
				Screen.SetOrientationEnabled(EnabledOrientation.kAutorotateToLandscapeLeft, value);
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x0000BE08 File Offset: 0x0000A008
		// (set) Token: 0x060007C2 RID: 1986 RVA: 0x0000BE20 File Offset: 0x0000A020
		public static bool autorotateToLandscapeRight
		{
			get
			{
				return Screen.IsOrientationEnabled(EnabledOrientation.kAutorotateToLandscapeRight);
			}
			set
			{
				Screen.SetOrientationEnabled(EnabledOrientation.kAutorotateToLandscapeRight, value);
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x0000BE2C File Offset: 0x0000A02C
		public static Resolution currentResolution
		{
			get
			{
				Resolution resolution;
				Screen.get_currentResolution_Injected(out resolution);
				return resolution;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060007C4 RID: 1988
		// (set) Token: 0x060007C5 RID: 1989
		public static extern bool fullScreen
		{
			[NativeName("IsFullscreen")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[NativeName("RequestSetFullscreenFromScript")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060007C6 RID: 1990
		// (set) Token: 0x060007C7 RID: 1991
		public static extern FullScreenMode fullScreenMode
		{
			[NativeName("GetFullscreenMode")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[NativeName("RequestSetFullscreenModeFromScript")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0000BE44 File Offset: 0x0000A044
		public static Rect safeArea
		{
			get
			{
				Rect rect;
				Screen.get_safeArea_Injected(out rect);
				return rect;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060007C9 RID: 1993
		public static extern Rect[] cutouts
		{
			[FreeFunction("ScreenScripting::GetCutouts")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x060007CA RID: 1994
		[NativeName("RequestResolution")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void SetResolution(int width, int height, FullScreenMode fullscreenMode, [UnityEngine.Internal.DefaultValue("0")] int preferredRefreshRate);

		// Token: 0x060007CB RID: 1995 RVA: 0x0000BE59 File Offset: 0x0000A059
		public static void SetResolution(int width, int height, FullScreenMode fullscreenMode)
		{
			Screen.SetResolution(width, height, fullscreenMode, 0);
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0000BE66 File Offset: 0x0000A066
		public static void SetResolution(int width, int height, bool fullscreen, [UnityEngine.Internal.DefaultValue("0")] int preferredRefreshRate)
		{
			Screen.SetResolution(width, height, fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed, preferredRefreshRate);
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0000BE79 File Offset: 0x0000A079
		public static void SetResolution(int width, int height, bool fullscreen)
		{
			Screen.SetResolution(width, height, fullscreen, 0);
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060007CE RID: 1998
		public static extern Resolution[] resolutions
		{
			[FreeFunction("ScreenScripting::GetResolutions")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060007CF RID: 1999
		// (set) Token: 0x060007D0 RID: 2000
		public static extern float brightness
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x0000BE88 File Offset: 0x0000A088
		// (set) Token: 0x060007D2 RID: 2002 RVA: 0x0000BEA4 File Offset: 0x0000A0A4
		[Obsolete("Use Cursor.lockState and Cursor.visible instead.", false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool lockCursor
		{
			get
			{
				return CursorLockMode.Locked == Cursor.lockState;
			}
			set
			{
				if (value)
				{
					Cursor.visible = false;
					Cursor.lockState = CursorLockMode.Locked;
				}
				else
				{
					Cursor.lockState = CursorLockMode.None;
					Cursor.visible = true;
				}
			}
		}

		// Token: 0x060007D4 RID: 2004
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_currentResolution_Injected(out Resolution ret);

		// Token: 0x060007D5 RID: 2005
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_safeArea_Injected(out Rect ret);
	}
}
