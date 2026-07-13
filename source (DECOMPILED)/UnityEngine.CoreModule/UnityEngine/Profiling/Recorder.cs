using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Profiling
{
	// Token: 0x02000254 RID: 596
	[NativeHeader("Runtime/Profiler/ScriptBindings/Recorder.bindings.h")]
	[NativeHeader("Runtime/Profiler/Recorder.h")]
	[UsedByNativeCode]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class Recorder
	{
		// Token: 0x060019C4 RID: 6596 RVA: 0x00018CE2 File Offset: 0x00016EE2
		internal Recorder()
		{
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x000294BD File Offset: 0x000276BD
		internal Recorder(IntPtr ptr)
		{
			this.m_Ptr = ptr;
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x000294D0 File Offset: 0x000276D0
		protected override void Finalize()
		{
			try
			{
				bool flag = this.m_Ptr != IntPtr.Zero;
				if (flag)
				{
					Recorder.DisposeNative(this.m_Ptr);
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x0002951C File Offset: 0x0002771C
		public static Recorder Get(string samplerName)
		{
			IntPtr @internal = Recorder.GetInternal(samplerName);
			bool flag = @internal == IntPtr.Zero;
			Recorder recorder;
			if (flag)
			{
				recorder = Recorder.s_InvalidRecorder;
			}
			else
			{
				recorder = new Recorder(@internal);
			}
			return recorder;
		}

		// Token: 0x060019C8 RID: 6600
		[NativeMethod(Name = "ProfilerBindings::GetRecorderInternal", IsFreeFunction = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetInternal(string samplerName);

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x00029554 File Offset: 0x00027754
		public bool isValid
		{
			get
			{
				return this.m_Ptr != IntPtr.Zero;
			}
		}

		// Token: 0x060019CA RID: 6602
		[NativeMethod(Name = "ProfilerBindings::DisposeNativeRecorder", IsFreeFunction = true, IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void DisposeNative(IntPtr ptr);

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060019CB RID: 6603 RVA: 0x00029578 File Offset: 0x00027778
		// (set) Token: 0x060019CC RID: 6604 RVA: 0x0002959C File Offset: 0x0002779C
		public bool enabled
		{
			get
			{
				return this.isValid && this.IsEnabled();
			}
			set
			{
				bool isValid = this.isValid;
				if (isValid)
				{
					this.SetEnabled(value);
				}
			}
		}

		// Token: 0x060019CD RID: 6605
		[NativeMethod(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern bool IsEnabled();

		// Token: 0x060019CE RID: 6606
		[NativeMethod(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void SetEnabled(bool enabled);

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x060019CF RID: 6607 RVA: 0x000295BC File Offset: 0x000277BC
		public long elapsedNanoseconds
		{
			get
			{
				return this.isValid ? this.GetElapsedNanoseconds() : 0L;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x060019D0 RID: 6608 RVA: 0x000295E0 File Offset: 0x000277E0
		public long gpuElapsedNanoseconds
		{
			get
			{
				return this.isValid ? this.GetGpuElapsedNanoseconds() : 0L;
			}
		}

		// Token: 0x060019D1 RID: 6609
		[NativeMethod(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern long GetElapsedNanoseconds();

		// Token: 0x060019D2 RID: 6610
		[NativeMethod(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern long GetGpuElapsedNanoseconds();

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x060019D3 RID: 6611 RVA: 0x00029604 File Offset: 0x00027804
		public int sampleBlockCount
		{
			get
			{
				return this.isValid ? this.GetSampleBlockCount() : 0;
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060019D4 RID: 6612 RVA: 0x00029628 File Offset: 0x00027828
		public int gpuSampleBlockCount
		{
			get
			{
				return this.isValid ? this.GetGpuSampleBlockCount() : 0;
			}
		}

		// Token: 0x060019D5 RID: 6613
		[NativeMethod(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern int GetSampleBlockCount();

		// Token: 0x060019D6 RID: 6614
		[NativeMethod(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern int GetGpuSampleBlockCount();

		// Token: 0x060019D7 RID: 6615
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void FilterToCurrentThread();

		// Token: 0x060019D8 RID: 6616
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void CollectFromAllThreads();

		// Token: 0x04000862 RID: 2146
		internal IntPtr m_Ptr;

		// Token: 0x04000863 RID: 2147
		internal static Recorder s_InvalidRecorder = new Recorder();
	}
}
