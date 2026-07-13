using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x02000253 RID: 595
	[ComVisible(true)]
	[Serializable]
	public class WeakReference : ISerializable
	{
		// Token: 0x06001B9F RID: 7071 RVA: 0x00068A10 File Offset: 0x00066C10
		private void AllocateHandle(object target)
		{
			if (this.isLongReference)
			{
				this.gcHandle = GCHandle.Alloc(target, GCHandleType.WeakTrackResurrection);
				return;
			}
			this.gcHandle = GCHandle.Alloc(target, GCHandleType.Weak);
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x00068A35 File Offset: 0x00066C35
		public WeakReference(object target)
			: this(target, false)
		{
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x00068A3F File Offset: 0x00066C3F
		public WeakReference(object target, bool trackResurrection)
		{
			this.isLongReference = trackResurrection;
			this.AllocateHandle(target);
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x00068A58 File Offset: 0x00066C58
		protected WeakReference(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.isLongReference = info.GetBoolean("TrackResurrection");
			object value = info.GetValue("TrackedObject", typeof(object));
			this.AllocateHandle(value);
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06001BA3 RID: 7075 RVA: 0x00068AA7 File Offset: 0x00066CA7
		public virtual bool IsAlive
		{
			get
			{
				return this.Target != null;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06001BA4 RID: 7076 RVA: 0x00068AB2 File Offset: 0x00066CB2
		// (set) Token: 0x06001BA5 RID: 7077 RVA: 0x00068ACE File Offset: 0x00066CCE
		public virtual object Target
		{
			get
			{
				if (!this.gcHandle.IsAllocated)
				{
					return null;
				}
				return this.gcHandle.Target;
			}
			set
			{
				this.gcHandle.Target = value;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x00068ADC File Offset: 0x00066CDC
		public virtual bool TrackResurrection
		{
			get
			{
				return this.isLongReference;
			}
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x00068AE4 File Offset: 0x00066CE4
		~WeakReference()
		{
			this.gcHandle.Free();
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x00068B18 File Offset: 0x00066D18
		[SecurityCritical]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("TrackResurrection", this.TrackResurrection);
			try
			{
				info.AddValue("TrackedObject", this.Target);
			}
			catch (Exception)
			{
				info.AddValue("TrackedObject", null);
			}
		}

		// Token: 0x04000F84 RID: 3972
		private bool isLongReference;

		// Token: 0x04000F85 RID: 3973
		private GCHandle gcHandle;
	}
}
