using System;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Runtime
{
	// Token: 0x02000487 RID: 1159
	[NullableContext(2)]
	[Nullable(0)]
	internal struct DependentHandle : IDisposable
	{
		// Token: 0x0600196A RID: 6506 RVA: 0x00053AC4 File Offset: 0x00051CC4
		public DependentHandle(object target, object dependent)
		{
			GCHandle gchandle = GCHandle.Alloc(target, GCHandleType.WeakTrackResurrection);
			this.dependentHandle = DependentHandle.AllocDepHolder(gchandle, dependent);
			GC.KeepAlive(target);
			this.allocated = true;
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x00053AF5 File Offset: 0x00051CF5
		private static GCHandle AllocDepHolder(GCHandle targetHandle, object dependent)
		{
			return GCHandle.Alloc((dependent != null) ? new DependentHandle.DependentHolder(targetHandle, dependent) : null, GCHandleType.WeakTrackResurrection);
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x0600196C RID: 6508 RVA: 0x00053B0A File Offset: 0x00051D0A
		public bool IsAllocated
		{
			get
			{
				return this.allocated;
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x00053B14 File Offset: 0x00051D14
		// (set) Token: 0x0600196E RID: 6510 RVA: 0x00053B2C File Offset: 0x00051D2C
		public object Target
		{
			get
			{
				if (!this.allocated)
				{
					throw new InvalidOperationException();
				}
				return this.UnsafeGetTarget();
			}
			set
			{
				if (!this.allocated || value != null)
				{
					throw new InvalidOperationException();
				}
				this.UnsafeSetTargetToNull();
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x0600196F RID: 6511 RVA: 0x00053B47 File Offset: 0x00051D47
		// (set) Token: 0x06001970 RID: 6512 RVA: 0x00053B6A File Offset: 0x00051D6A
		public object Dependent
		{
			get
			{
				if (!this.allocated)
				{
					throw new InvalidOperationException();
				}
				DependentHandle.DependentHolder dependentHolder = this.UnsafeGetHolder();
				if (dependentHolder == null)
				{
					return null;
				}
				return dependentHolder.Dependent;
			}
			set
			{
				if (!this.allocated)
				{
					throw new InvalidOperationException();
				}
				this.UnsafeSetDependent(value);
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001971 RID: 6513 RVA: 0x00053B83 File Offset: 0x00051D83
		[TupleElementNames(new string[] { "Target", "Dependent" })]
		[Nullable(new byte[] { 0, 2, 2 })]
		public ValueTuple<object, object> TargetAndDependent
		{
			[return: TupleElementNames(new string[] { "Target", "Dependent" })]
			[return: Nullable(new byte[] { 0, 2, 2 })]
			get
			{
				if (!this.allocated)
				{
					throw new InvalidOperationException();
				}
				return new ValueTuple<object, object>(this.UnsafeGetTarget(), this.Dependent);
			}
		}

		// Token: 0x06001972 RID: 6514 RVA: 0x00053BA6 File Offset: 0x00051DA6
		private DependentHandle.DependentHolder UnsafeGetHolder()
		{
			return Unsafe.As<DependentHandle.DependentHolder>(this.dependentHandle.Target);
		}

		// Token: 0x06001973 RID: 6515 RVA: 0x00053BB8 File Offset: 0x00051DB8
		internal object UnsafeGetTarget()
		{
			DependentHandle.DependentHolder dependentHolder = this.UnsafeGetHolder();
			if (dependentHolder == null)
			{
				return null;
			}
			return dependentHolder.TargetHandle.Target;
		}

		// Token: 0x06001974 RID: 6516 RVA: 0x00053BD0 File Offset: 0x00051DD0
		internal object UnsafeGetTargetAndDependent(out object dependent)
		{
			dependent = null;
			DependentHandle.DependentHolder dependentHolder = this.UnsafeGetHolder();
			if (dependentHolder == null)
			{
				return null;
			}
			object target = dependentHolder.TargetHandle.Target;
			if (target == null)
			{
				return null;
			}
			dependent = dependentHolder.Dependent;
			return target;
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x00053C06 File Offset: 0x00051E06
		internal void UnsafeSetTargetToNull()
		{
			this.Free();
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x00053C10 File Offset: 0x00051E10
		internal void UnsafeSetDependent(object value)
		{
			DependentHandle.DependentHolder dependentHolder = this.UnsafeGetHolder();
			if (dependentHolder == null)
			{
				return;
			}
			if (!dependentHolder.TargetHandle.IsAllocated)
			{
				this.Free();
				return;
			}
			dependentHolder.Dependent = value;
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x00053C43 File Offset: 0x00051E43
		private void FreeDependentHandle()
		{
			if (this.allocated)
			{
				DependentHandle.DependentHolder dependentHolder = this.UnsafeGetHolder();
				if (dependentHolder != null)
				{
					dependentHolder.TargetHandle.Free();
				}
				this.dependentHandle.Free();
			}
			this.allocated = false;
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x00053C79 File Offset: 0x00051E79
		private void Free()
		{
			this.FreeDependentHandle();
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x00053C81 File Offset: 0x00051E81
		public void Dispose()
		{
			this.Free();
			this.allocated = false;
		}

		// Token: 0x0400107B RID: 4219
		private GCHandle dependentHandle;

		// Token: 0x0400107C RID: 4220
		private volatile bool allocated;

		// Token: 0x02000488 RID: 1160
		[Nullable(0)]
		private sealed class DependentHolder : CriticalFinalizerObject
		{
			// Token: 0x170005B0 RID: 1456
			// (get) Token: 0x0600197A RID: 6522 RVA: 0x00053C94 File Offset: 0x00051E94
			// (set) Token: 0x0600197B RID: 6523 RVA: 0x00053CB4 File Offset: 0x00051EB4
			public object Dependent
			{
				get
				{
					return GCHandle.FromIntPtr(this.dependent).Target;
				}
				set
				{
					IntPtr intPtr = GCHandle.ToIntPtr(GCHandle.Alloc(value, GCHandleType.Normal));
					IntPtr intPtr2;
					do
					{
						intPtr2 = this.dependent;
					}
					while (Interlocked.CompareExchange(ref this.dependent, intPtr, intPtr2) == intPtr2);
					GCHandle.FromIntPtr(intPtr2).Free();
				}
			}

			// Token: 0x0600197C RID: 6524 RVA: 0x00053CF8 File Offset: 0x00051EF8
			[NullableContext(1)]
			public DependentHolder(GCHandle targetHandle, object dependent)
			{
				this.TargetHandle = targetHandle;
				this.dependent = GCHandle.ToIntPtr(GCHandle.Alloc(dependent, GCHandleType.Normal));
			}

			// Token: 0x0600197D RID: 6525 RVA: 0x00053D1C File Offset: 0x00051F1C
			~DependentHolder()
			{
				if (!AppDomain.CurrentDomain.IsFinalizingForUnload() && !Environment.HasShutdownStarted && this.TargetHandle.IsAllocated && this.TargetHandle.Target != null)
				{
					GC.ReRegisterForFinalize(this);
				}
				else
				{
					GCHandle.FromIntPtr(this.dependent).Free();
				}
			}

			// Token: 0x0400107D RID: 4221
			public GCHandle TargetHandle;

			// Token: 0x0400107E RID: 4222
			private IntPtr dependent;
		}
	}
}
