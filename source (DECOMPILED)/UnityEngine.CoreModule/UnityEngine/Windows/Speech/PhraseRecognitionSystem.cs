using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000263 RID: 611
	public static class PhraseRecognitionSystem
	{
		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06001A4C RID: 6732
		public static extern bool isSupported
		{
			[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
			[ThreadSafe]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06001A4D RID: 6733
		public static extern SpeechSystemStatus Status
		{
			[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06001A4E RID: 6734
		[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Restart();

		// Token: 0x06001A4F RID: 6735
		[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Shutdown();

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06001A50 RID: 6736 RVA: 0x0002A104 File Offset: 0x00028304
		// (remove) Token: 0x06001A51 RID: 6737 RVA: 0x0002A138 File Offset: 0x00028338
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event PhraseRecognitionSystem.ErrorDelegate OnError;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06001A52 RID: 6738 RVA: 0x0002A16C File Offset: 0x0002836C
		// (remove) Token: 0x06001A53 RID: 6739 RVA: 0x0002A1A0 File Offset: 0x000283A0
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event PhraseRecognitionSystem.StatusDelegate OnStatusChanged;

		// Token: 0x06001A54 RID: 6740 RVA: 0x0002A1D4 File Offset: 0x000283D4
		[RequiredByNativeCode]
		private static void PhraseRecognitionSystem_InvokeErrorEvent(SpeechError errorCode)
		{
			PhraseRecognitionSystem.ErrorDelegate onError = PhraseRecognitionSystem.OnError;
			bool flag = onError != null;
			if (flag)
			{
				onError(errorCode);
			}
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x0002A1F8 File Offset: 0x000283F8
		[RequiredByNativeCode]
		private static void PhraseRecognitionSystem_InvokeStatusChangedEvent(SpeechSystemStatus status)
		{
			PhraseRecognitionSystem.StatusDelegate onStatusChanged = PhraseRecognitionSystem.OnStatusChanged;
			bool flag = onStatusChanged != null;
			if (flag)
			{
				onStatusChanged(status);
			}
		}

		// Token: 0x02000264 RID: 612
		// (Invoke) Token: 0x06001A57 RID: 6743
		public delegate void ErrorDelegate(SpeechError errorCode);

		// Token: 0x02000265 RID: 613
		// (Invoke) Token: 0x06001A5B RID: 6747
		public delegate void StatusDelegate(SpeechSystemStatus status);
	}
}
