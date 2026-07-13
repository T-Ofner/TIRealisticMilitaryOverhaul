using System;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x0200044D RID: 1101
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class Gen2GcCallback : CriticalFinalizerObject
	{
		// Token: 0x06001739 RID: 5945 RVA: 0x00049ED7 File Offset: 0x000480D7
		private Gen2GcCallback(Func<bool> callback)
		{
			this._callback0 = callback;
		}

		// Token: 0x0600173A RID: 5946 RVA: 0x00049EE6 File Offset: 0x000480E6
		private Gen2GcCallback(Func<object, bool> callback, object targetObj)
		{
			this._callback1 = callback;
			this._weakTargetObj = GCHandle.Alloc(targetObj, GCHandleType.Weak);
		}

		// Token: 0x0600173B RID: 5947 RVA: 0x00049F02 File Offset: 0x00048102
		public static void Register(Func<bool> callback)
		{
			new Gen2GcCallback(callback);
		}

		// Token: 0x0600173C RID: 5948 RVA: 0x00049F0B File Offset: 0x0004810B
		public static void Register(Func<object, bool> callback, object targetObj)
		{
			new Gen2GcCallback(callback, targetObj);
		}

		// Token: 0x0600173D RID: 5949 RVA: 0x00049F18 File Offset: 0x00048118
		protected override void Finalize()
		{
			try
			{
				if (this._weakTargetObj.IsAllocated)
				{
					object target = this._weakTargetObj.Target;
					if (target == null)
					{
						this._weakTargetObj.Free();
						return;
					}
					try
					{
						if (!this._callback1(target))
						{
							this._weakTargetObj.Free();
							return;
						}
						goto IL_005F;
					}
					catch
					{
						goto IL_005F;
					}
				}
				try
				{
					if (!this._callback0())
					{
						return;
					}
				}
				catch
				{
				}
				IL_005F:
				GC.ReRegisterForFinalize(this);
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x04000FEE RID: 4078
		[Nullable(2)]
		private readonly Func<bool> _callback0;

		// Token: 0x04000FEF RID: 4079
		[Nullable(new byte[] { 2, 1 })]
		private readonly Func<object, bool> _callback1;

		// Token: 0x04000FF0 RID: 4080
		private GCHandle _weakTargetObj;
	}
}
