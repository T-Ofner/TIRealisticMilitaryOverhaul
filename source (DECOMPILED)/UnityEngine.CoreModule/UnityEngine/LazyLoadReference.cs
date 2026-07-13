using System;

namespace UnityEngine
{
	// Token: 0x020001EA RID: 490
	[Serializable]
	public struct LazyLoadReference<T> where T : Object
	{
		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001577 RID: 5495 RVA: 0x000227F7 File Offset: 0x000209F7
		public bool isSet
		{
			get
			{
				return this.m_InstanceID != 0;
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x00022802 File Offset: 0x00020A02
		public bool isBroken
		{
			get
			{
				return this.m_InstanceID != 0 && !Object.DoesObjectWithInstanceIDExist(this.m_InstanceID);
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06001579 RID: 5497 RVA: 0x00022820 File Offset: 0x00020A20
		// (set) Token: 0x0600157A RID: 5498 RVA: 0x00022860 File Offset: 0x00020A60
		public T asset
		{
			get
			{
				bool flag = this.m_InstanceID == 0;
				T t;
				if (flag)
				{
					t = default(T);
				}
				else
				{
					t = (T)((object)Object.ForceLoadFromInstanceID(this.m_InstanceID));
				}
				return t;
			}
			set
			{
				bool flag = value == null;
				if (flag)
				{
					this.m_InstanceID = 0;
				}
				else
				{
					bool flag2 = !Object.IsPersistent(value);
					if (flag2)
					{
						throw new ArgumentException("Object that does not belong to a persisted asset cannot be set as the target of a LazyLoadReference.");
					}
					this.m_InstanceID = value.GetInstanceID();
				}
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x0600157B RID: 5499 RVA: 0x000228BA File Offset: 0x00020ABA
		// (set) Token: 0x0600157C RID: 5500 RVA: 0x000228C2 File Offset: 0x00020AC2
		public int instanceID
		{
			get
			{
				return this.m_InstanceID;
			}
			set
			{
				this.m_InstanceID = value;
			}
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x000228CC File Offset: 0x00020ACC
		public LazyLoadReference(T asset)
		{
			bool flag = asset == null;
			if (flag)
			{
				this.m_InstanceID = 0;
			}
			else
			{
				bool flag2 = !Object.IsPersistent(asset);
				if (flag2)
				{
					throw new ArgumentException("Object that does not belong to a persisted asset cannot be set as the target of a LazyLoadReference.");
				}
				this.m_InstanceID = asset.GetInstanceID();
			}
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x00022926 File Offset: 0x00020B26
		public LazyLoadReference(int instanceID)
		{
			this.m_InstanceID = instanceID;
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x00022930 File Offset: 0x00020B30
		public static implicit operator LazyLoadReference<T>(T asset)
		{
			return new LazyLoadReference<T>
			{
				asset = asset
			};
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x00022954 File Offset: 0x00020B54
		public static implicit operator LazyLoadReference<T>(int instanceID)
		{
			return new LazyLoadReference<T>
			{
				instanceID = instanceID
			};
		}

		// Token: 0x04000759 RID: 1881
		private const int kInstanceID_None = 0;

		// Token: 0x0400075A RID: 1882
		[SerializeField]
		private int m_InstanceID;
	}
}
