using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000268 RID: 616
	public sealed class DictationRecognizer : IDisposable
	{
		// Token: 0x06001A73 RID: 6771
		[NativeThrows]
		[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr Create(object self, ConfidenceLevel minimumConfidence, DictationTopicConstraint topicConstraint);

		// Token: 0x06001A74 RID: 6772
		[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Start(IntPtr self);

		// Token: 0x06001A75 RID: 6773
		[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Stop(IntPtr self);

		// Token: 0x06001A76 RID: 6774
		[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Destroy(IntPtr self);

		// Token: 0x06001A77 RID: 6775
		[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void DestroyThreaded(IntPtr self);

		// Token: 0x06001A78 RID: 6776
		[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern SpeechSystemStatus GetStatus(IntPtr self);

		// Token: 0x06001A79 RID: 6777
		[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern float GetAutoSilenceTimeoutSeconds(IntPtr self);

		// Token: 0x06001A7A RID: 6778
		[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetAutoSilenceTimeoutSeconds(IntPtr self, float value);

		// Token: 0x06001A7B RID: 6779
		[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern float GetInitialSilenceTimeoutSeconds(IntPtr self);

		// Token: 0x06001A7C RID: 6780
		[NativeHeader("PlatformDependent/Win/Bindings/SpeechBindings.h")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetInitialSilenceTimeoutSeconds(IntPtr self, float value);

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06001A7D RID: 6781 RVA: 0x0002A4C4 File Offset: 0x000286C4
		// (remove) Token: 0x06001A7E RID: 6782 RVA: 0x0002A4FC File Offset: 0x000286FC
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event DictationRecognizer.DictationHypothesisDelegate DictationHypothesis;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06001A7F RID: 6783 RVA: 0x0002A534 File Offset: 0x00028734
		// (remove) Token: 0x06001A80 RID: 6784 RVA: 0x0002A56C File Offset: 0x0002876C
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event DictationRecognizer.DictationResultDelegate DictationResult;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06001A81 RID: 6785 RVA: 0x0002A5A4 File Offset: 0x000287A4
		// (remove) Token: 0x06001A82 RID: 6786 RVA: 0x0002A5DC File Offset: 0x000287DC
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event DictationRecognizer.DictationCompletedDelegate DictationComplete;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06001A83 RID: 6787 RVA: 0x0002A614 File Offset: 0x00028814
		// (remove) Token: 0x06001A84 RID: 6788 RVA: 0x0002A64C File Offset: 0x0002884C
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event DictationRecognizer.DictationErrorHandler DictationError;

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06001A85 RID: 6789 RVA: 0x0002A684 File Offset: 0x00028884
		public SpeechSystemStatus Status
		{
			get
			{
				return (this.m_Recognizer != IntPtr.Zero) ? DictationRecognizer.GetStatus(this.m_Recognizer) : SpeechSystemStatus.Stopped;
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001A86 RID: 6790 RVA: 0x0002A6B8 File Offset: 0x000288B8
		// (set) Token: 0x06001A87 RID: 6791 RVA: 0x0002A6F4 File Offset: 0x000288F4
		public float AutoSilenceTimeoutSeconds
		{
			get
			{
				bool flag = this.m_Recognizer == IntPtr.Zero;
				float num;
				if (flag)
				{
					num = 0f;
				}
				else
				{
					num = DictationRecognizer.GetAutoSilenceTimeoutSeconds(this.m_Recognizer);
				}
				return num;
			}
			set
			{
				bool flag = this.m_Recognizer == IntPtr.Zero;
				if (!flag)
				{
					DictationRecognizer.SetAutoSilenceTimeoutSeconds(this.m_Recognizer, value);
				}
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06001A88 RID: 6792 RVA: 0x0002A728 File Offset: 0x00028928
		// (set) Token: 0x06001A89 RID: 6793 RVA: 0x0002A764 File Offset: 0x00028964
		public float InitialSilenceTimeoutSeconds
		{
			get
			{
				bool flag = this.m_Recognizer == IntPtr.Zero;
				float num;
				if (flag)
				{
					num = 0f;
				}
				else
				{
					num = DictationRecognizer.GetInitialSilenceTimeoutSeconds(this.m_Recognizer);
				}
				return num;
			}
			set
			{
				bool flag = this.m_Recognizer == IntPtr.Zero;
				if (!flag)
				{
					DictationRecognizer.SetInitialSilenceTimeoutSeconds(this.m_Recognizer, value);
				}
			}
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x0002A795 File Offset: 0x00028995
		public DictationRecognizer()
			: this(ConfidenceLevel.Medium, DictationTopicConstraint.Dictation)
		{
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x0002A7A1 File Offset: 0x000289A1
		public DictationRecognizer(ConfidenceLevel confidenceLevel)
			: this(confidenceLevel, DictationTopicConstraint.Dictation)
		{
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x0002A7AD File Offset: 0x000289AD
		public DictationRecognizer(DictationTopicConstraint topic)
			: this(ConfidenceLevel.Medium, topic)
		{
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x0002A7B9 File Offset: 0x000289B9
		public DictationRecognizer(ConfidenceLevel minimumConfidence, DictationTopicConstraint topic)
		{
			this.m_Recognizer = DictationRecognizer.Create(this, minimumConfidence, topic);
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x0002A7D4 File Offset: 0x000289D4
		protected override void Finalize()
		{
			try
			{
				bool flag = this.m_Recognizer != IntPtr.Zero;
				if (flag)
				{
					DictationRecognizer.DestroyThreaded(this.m_Recognizer);
					this.m_Recognizer = IntPtr.Zero;
					GC.SuppressFinalize(this);
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x0002A834 File Offset: 0x00028A34
		public void Start()
		{
			bool flag = this.m_Recognizer == IntPtr.Zero;
			if (!flag)
			{
				DictationRecognizer.Start(this.m_Recognizer);
			}
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x0002A864 File Offset: 0x00028A64
		public void Stop()
		{
			bool flag = this.m_Recognizer == IntPtr.Zero;
			if (!flag)
			{
				DictationRecognizer.Stop(this.m_Recognizer);
			}
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x0002A894 File Offset: 0x00028A94
		public void Dispose()
		{
			bool flag = this.m_Recognizer != IntPtr.Zero;
			if (flag)
			{
				DictationRecognizer.Destroy(this.m_Recognizer);
				this.m_Recognizer = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x0002A8D8 File Offset: 0x00028AD8
		[RequiredByNativeCode]
		private void DictationRecognizer_InvokeHypothesisGeneratedEvent(string keyword)
		{
			DictationRecognizer.DictationHypothesisDelegate dictationHypothesis = this.DictationHypothesis;
			bool flag = dictationHypothesis != null;
			if (flag)
			{
				dictationHypothesis(keyword);
			}
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x0002A900 File Offset: 0x00028B00
		[RequiredByNativeCode]
		private void DictationRecognizer_InvokeResultGeneratedEvent(string keyword, ConfidenceLevel minimumConfidence)
		{
			DictationRecognizer.DictationResultDelegate dictationResult = this.DictationResult;
			bool flag = dictationResult != null;
			if (flag)
			{
				dictationResult(keyword, minimumConfidence);
			}
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x0002A928 File Offset: 0x00028B28
		[RequiredByNativeCode]
		private void DictationRecognizer_InvokeCompletedEvent(DictationCompletionCause cause)
		{
			DictationRecognizer.DictationCompletedDelegate dictationComplete = this.DictationComplete;
			bool flag = dictationComplete != null;
			if (flag)
			{
				dictationComplete(cause);
			}
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x0002A950 File Offset: 0x00028B50
		[RequiredByNativeCode]
		private void DictationRecognizer_InvokeErrorEvent(string error, int hresult)
		{
			DictationRecognizer.DictationErrorHandler dictationError = this.DictationError;
			bool flag = dictationError != null;
			if (flag)
			{
				dictationError(error, hresult);
			}
		}

		// Token: 0x04000880 RID: 2176
		private IntPtr m_Recognizer;

		// Token: 0x02000269 RID: 617
		// (Invoke) Token: 0x06001A97 RID: 6807
		public delegate void DictationHypothesisDelegate(string text);

		// Token: 0x0200026A RID: 618
		// (Invoke) Token: 0x06001A9B RID: 6811
		public delegate void DictationResultDelegate(string text, ConfidenceLevel confidence);

		// Token: 0x0200026B RID: 619
		// (Invoke) Token: 0x06001A9F RID: 6815
		public delegate void DictationCompletedDelegate(DictationCompletionCause cause);

		// Token: 0x0200026C RID: 620
		// (Invoke) Token: 0x06001AA3 RID: 6819
		public delegate void DictationErrorHandler(string error, int hresult);
	}
}
