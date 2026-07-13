using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x02000254 RID: 596
	[Serializable]
	public sealed class WeakReference<T> : ISerializable where T : class
	{
		// Token: 0x06001BA9 RID: 7081 RVA: 0x00068B78 File Offset: 0x00066D78
		public WeakReference(T target)
			: this(target, false)
		{
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x00068B84 File Offset: 0x00066D84
		public WeakReference(T target, bool trackResurrection)
		{
			this.trackResurrection = trackResurrection;
			GCHandleType gchandleType = (trackResurrection ? GCHandleType.WeakTrackResurrection : GCHandleType.Weak);
			this.handle = GCHandle.Alloc(target, gchandleType);
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x00068BB8 File Offset: 0x00066DB8
		private WeakReference(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.trackResurrection = info.GetBoolean("TrackResurrection");
			object value = info.GetValue("TrackedObject", typeof(T));
			GCHandleType gchandleType = (this.trackResurrection ? GCHandleType.WeakTrackResurrection : GCHandleType.Weak);
			this.handle = GCHandle.Alloc(value, gchandleType);
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x00068C1C File Offset: 0x00066E1C
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("TrackResurrection", this.trackResurrection);
			if (this.handle.IsAllocated)
			{
				info.AddValue("TrackedObject", this.handle.Target);
				return;
			}
			info.AddValue("TrackedObject", null);
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x00068C78 File Offset: 0x00066E78
		public void SetTarget(T target)
		{
			this.handle.Target = target;
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x00068C8B File Offset: 0x00066E8B
		public bool TryGetTarget(out T target)
		{
			if (!this.handle.IsAllocated)
			{
				target = default(T);
				return false;
			}
			target = (T)((object)this.handle.Target);
			return target != null;
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x00068CC8 File Offset: 0x00066EC8
		~WeakReference()
		{
			this.handle.Free();
		}

		// Token: 0x04000F86 RID: 3974
		private GCHandle handle;

		// Token: 0x04000F87 RID: 3975
		private bool trackResurrection;
	}
}
