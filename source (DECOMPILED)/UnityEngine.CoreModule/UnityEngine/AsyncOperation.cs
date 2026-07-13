using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001CF RID: 463
	[RequiredByNativeCode]
	[NativeHeader("Runtime/Export/Scripting/AsyncOperation.bindings.h")]
	[NativeHeader("Runtime/Misc/AsyncOperation.h")]
	[StructLayout(LayoutKind.Sequential)]
	public class AsyncOperation : YieldInstruction
	{
		// Token: 0x060014AE RID: 5294
		[StaticAccessor("AsyncOperationBindings", StaticAccessorType.DoubleColon)]
		[NativeMethod(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void InternalDestroy(IntPtr ptr);

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060014AF RID: 5295
		public extern bool isDone
		{
			[NativeMethod("IsDone")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060014B0 RID: 5296
		public extern float progress
		{
			[NativeMethod("GetProgress")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060014B1 RID: 5297
		// (set) Token: 0x060014B2 RID: 5298
		public extern int priority
		{
			[NativeMethod("GetPriority")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[NativeMethod("SetPriority")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060014B3 RID: 5299
		// (set) Token: 0x060014B4 RID: 5300
		public extern bool allowSceneActivation
		{
			[NativeMethod("GetAllowSceneActivation")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[NativeMethod("SetAllowSceneActivation")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x000217A4 File Offset: 0x0001F9A4
		~AsyncOperation()
		{
			AsyncOperation.InternalDestroy(this.m_Ptr);
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x000217DC File Offset: 0x0001F9DC
		[RequiredByNativeCode]
		internal void InvokeCompletionEvent()
		{
			bool flag = this.m_completeCallback != null;
			if (flag)
			{
				this.m_completeCallback(this);
				this.m_completeCallback = null;
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060014B7 RID: 5303 RVA: 0x00021810 File Offset: 0x0001FA10
		// (remove) Token: 0x060014B8 RID: 5304 RVA: 0x0002184D File Offset: 0x0001FA4D
		public event Action<AsyncOperation> completed
		{
			add
			{
				bool isDone = this.isDone;
				if (isDone)
				{
					value(this);
				}
				else
				{
					this.m_completeCallback = (Action<AsyncOperation>)Delegate.Combine(this.m_completeCallback, value);
				}
			}
			remove
			{
				this.m_completeCallback = (Action<AsyncOperation>)Delegate.Remove(this.m_completeCallback, value);
			}
		}

		// Token: 0x04000740 RID: 1856
		internal IntPtr m_Ptr;

		// Token: 0x04000741 RID: 1857
		private Action<AsyncOperation> m_completeCallback;
	}
}
