using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200010E RID: 270
	[UsedByNativeCode]
	[NativeHeader("Runtime/Graphics/DisplayManager.h")]
	public class Display
	{
		// Token: 0x06000788 RID: 1928 RVA: 0x0000B9AB File Offset: 0x00009BAB
		internal Display()
		{
			this.nativeDisplay = new IntPtr(0);
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x0000B9C1 File Offset: 0x00009BC1
		internal Display(IntPtr nativeDisplay)
		{
			this.nativeDisplay = nativeDisplay;
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x0000B9D4 File Offset: 0x00009BD4
		public int renderingWidth
		{
			get
			{
				int num = 0;
				int num2 = 0;
				Display.GetRenderingExtImpl(this.nativeDisplay, out num, out num2);
				return num;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x0000B9FC File Offset: 0x00009BFC
		public int renderingHeight
		{
			get
			{
				int num = 0;
				int num2 = 0;
				Display.GetRenderingExtImpl(this.nativeDisplay, out num, out num2);
				return num2;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x0000BA24 File Offset: 0x00009C24
		public int systemWidth
		{
			get
			{
				int num = 0;
				int num2 = 0;
				Display.GetSystemExtImpl(this.nativeDisplay, out num, out num2);
				return num;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x0000BA4C File Offset: 0x00009C4C
		public int systemHeight
		{
			get
			{
				int num = 0;
				int num2 = 0;
				Display.GetSystemExtImpl(this.nativeDisplay, out num, out num2);
				return num2;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x0000BA74 File Offset: 0x00009C74
		public RenderBuffer colorBuffer
		{
			get
			{
				RenderBuffer renderBuffer;
				RenderBuffer renderBuffer2;
				Display.GetRenderingBuffersImpl(this.nativeDisplay, out renderBuffer, out renderBuffer2);
				return renderBuffer;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x0000BA98 File Offset: 0x00009C98
		public RenderBuffer depthBuffer
		{
			get
			{
				RenderBuffer renderBuffer;
				RenderBuffer renderBuffer2;
				Display.GetRenderingBuffersImpl(this.nativeDisplay, out renderBuffer, out renderBuffer2);
				return renderBuffer2;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0000BABC File Offset: 0x00009CBC
		public bool active
		{
			get
			{
				return Display.GetActiveImpl(this.nativeDisplay);
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x0000BADC File Offset: 0x00009CDC
		public bool requiresBlitToBackbuffer
		{
			get
			{
				int num = this.nativeDisplay.ToInt32();
				bool flag = num < HDROutputSettings.displays.Length;
				if (flag)
				{
					bool flag2 = HDROutputSettings.displays[num].available && HDROutputSettings.displays[num].active;
					bool flag3 = flag2;
					if (flag3)
					{
						return true;
					}
				}
				return Display.RequiresBlitToBackbufferImpl(this.nativeDisplay);
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x0000BB40 File Offset: 0x00009D40
		public bool requiresSrgbBlitToBackbuffer
		{
			get
			{
				return Display.RequiresSrgbBlitToBackbufferImpl(this.nativeDisplay);
			}
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0000BB5D File Offset: 0x00009D5D
		public void Activate()
		{
			Display.ActivateDisplayImpl(this.nativeDisplay, 0, 0, 60);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0000BB70 File Offset: 0x00009D70
		public void Activate(int width, int height, int refreshRate)
		{
			Display.ActivateDisplayImpl(this.nativeDisplay, width, height, refreshRate);
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x0000BB82 File Offset: 0x00009D82
		public void SetParams(int width, int height, int x, int y)
		{
			Display.SetParamsImpl(this.nativeDisplay, width, height, x, y);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0000BB96 File Offset: 0x00009D96
		public void SetRenderingResolution(int w, int h)
		{
			Display.SetRenderingResolutionImpl(this.nativeDisplay, w, h);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0000BBA8 File Offset: 0x00009DA8
		[Obsolete("MultiDisplayLicense has been deprecated.", false)]
		public static bool MultiDisplayLicense()
		{
			return true;
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0000BBBC File Offset: 0x00009DBC
		public static Vector3 RelativeMouseAt(Vector3 inputMouseCoordinates)
		{
			int num = 0;
			int num2 = 0;
			int num3 = (int)inputMouseCoordinates.x;
			int num4 = (int)inputMouseCoordinates.y;
			Vector3 vector;
			vector.z = (float)Display.RelativeMouseAtImpl(num3, num4, out num, out num2);
			vector.x = (float)num;
			vector.y = (float)num2;
			return vector;
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x0000BC0C File Offset: 0x00009E0C
		public static Display main
		{
			get
			{
				return Display._mainDisplay;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0000BC24 File Offset: 0x00009E24
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x0000BC3B File Offset: 0x00009E3B
		public static int activeEditorGameViewTarget
		{
			get
			{
				return Display.m_ActiveEditorGameViewTarget;
			}
			internal set
			{
				Display.m_ActiveEditorGameViewTarget = value;
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0000BC44 File Offset: 0x00009E44
		[RequiredByNativeCode]
		private static void RecreateDisplayList(IntPtr[] nativeDisplay)
		{
			bool flag = nativeDisplay.Length == 0;
			if (!flag)
			{
				Display.displays = new Display[nativeDisplay.Length];
				for (int i = 0; i < nativeDisplay.Length; i++)
				{
					Display.displays[i] = new Display(nativeDisplay[i]);
				}
				Display._mainDisplay = Display.displays[0];
			}
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x0000BC98 File Offset: 0x00009E98
		[RequiredByNativeCode]
		private static void FireDisplaysUpdated()
		{
			bool flag = Display.onDisplaysUpdated != null;
			if (flag)
			{
				Display.onDisplaysUpdated();
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x0600079E RID: 1950 RVA: 0x0000BCC0 File Offset: 0x00009EC0
		// (remove) Token: 0x0600079F RID: 1951 RVA: 0x0000BCF4 File Offset: 0x00009EF4
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Display.DisplaysUpdatedDelegate onDisplaysUpdated;

		// Token: 0x060007A0 RID: 1952
		[FreeFunction("UnityDisplayManager_DisplaySystemResolution")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void GetSystemExtImpl(IntPtr nativeDisplay, out int w, out int h);

		// Token: 0x060007A1 RID: 1953
		[FreeFunction("UnityDisplayManager_DisplayRenderingResolution")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void GetRenderingExtImpl(IntPtr nativeDisplay, out int w, out int h);

		// Token: 0x060007A2 RID: 1954
		[FreeFunction("UnityDisplayManager_GetRenderingBuffersWrapper")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void GetRenderingBuffersImpl(IntPtr nativeDisplay, out RenderBuffer color, out RenderBuffer depth);

		// Token: 0x060007A3 RID: 1955
		[FreeFunction("UnityDisplayManager_SetRenderingResolution")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetRenderingResolutionImpl(IntPtr nativeDisplay, int w, int h);

		// Token: 0x060007A4 RID: 1956
		[FreeFunction("UnityDisplayManager_ActivateDisplay")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void ActivateDisplayImpl(IntPtr nativeDisplay, int width, int height, int refreshRate);

		// Token: 0x060007A5 RID: 1957
		[FreeFunction("UnityDisplayManager_SetDisplayParam")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetParamsImpl(IntPtr nativeDisplay, int width, int height, int x, int y);

		// Token: 0x060007A6 RID: 1958
		[FreeFunction("UnityDisplayManager_RelativeMouseAt")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int RelativeMouseAtImpl(int x, int y, out int rx, out int ry);

		// Token: 0x060007A7 RID: 1959
		[FreeFunction("UnityDisplayManager_DisplayActive")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool GetActiveImpl(IntPtr nativeDisplay);

		// Token: 0x060007A8 RID: 1960
		[FreeFunction("UnityDisplayManager_RequiresBlitToBackbuffer")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool RequiresBlitToBackbufferImpl(IntPtr nativeDisplay);

		// Token: 0x060007A9 RID: 1961
		[FreeFunction("UnityDisplayManager_RequiresSRGBBlitToBackbuffer")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool RequiresSrgbBlitToBackbufferImpl(IntPtr nativeDisplay);

		// Token: 0x060007AA RID: 1962 RVA: 0x0000BD27 File Offset: 0x00009F27
		// Note: this type is marked as 'beforefieldinit'.
		static Display()
		{
			Display.onDisplaysUpdated = null;
		}

		// Token: 0x04000351 RID: 849
		internal IntPtr nativeDisplay;

		// Token: 0x04000352 RID: 850
		public static Display[] displays = new Display[]
		{
			new Display()
		};

		// Token: 0x04000353 RID: 851
		private static Display _mainDisplay = Display.displays[0];

		// Token: 0x04000354 RID: 852
		private static int m_ActiveEditorGameViewTarget = -1;

		// Token: 0x0200010F RID: 271
		// (Invoke) Token: 0x060007AC RID: 1964
		public delegate void DisplaysUpdatedDelegate();
	}
}
