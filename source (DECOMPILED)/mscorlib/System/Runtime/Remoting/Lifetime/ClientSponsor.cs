using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x02000771 RID: 1905
	[ComVisible(true)]
	public class ClientSponsor : MarshalByRefObject, ISponsor
	{
		// Token: 0x06004EA1 RID: 20129 RVA: 0x0011C354 File Offset: 0x0011A554
		public ClientSponsor()
		{
			this.renewal_time = new TimeSpan(0, 2, 0);
		}

		// Token: 0x06004EA2 RID: 20130 RVA: 0x0011C375 File Offset: 0x0011A575
		public ClientSponsor(TimeSpan renewalTime)
		{
			this.renewal_time = renewalTime;
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06004EA3 RID: 20131 RVA: 0x0011C38F File Offset: 0x0011A58F
		// (set) Token: 0x06004EA4 RID: 20132 RVA: 0x0011C397 File Offset: 0x0011A597
		public TimeSpan RenewalTime
		{
			get
			{
				return this.renewal_time;
			}
			set
			{
				this.renewal_time = value;
			}
		}

		// Token: 0x06004EA5 RID: 20133 RVA: 0x0011C3A0 File Offset: 0x0011A5A0
		public void Close()
		{
			foreach (object obj in this.registered_objects.Values)
			{
				(((MarshalByRefObject)obj).GetLifetimeService() as ILease).Unregister(this);
			}
			this.registered_objects.Clear();
		}

		// Token: 0x06004EA6 RID: 20134 RVA: 0x0011C414 File Offset: 0x0011A614
		~ClientSponsor()
		{
			this.Close();
		}

		// Token: 0x06004EA7 RID: 20135 RVA: 0x001176C8 File Offset: 0x001158C8
		public override object InitializeLifetimeService()
		{
			return base.InitializeLifetimeService();
		}

		// Token: 0x06004EA8 RID: 20136 RVA: 0x0011C440 File Offset: 0x0011A640
		public bool Register(MarshalByRefObject obj)
		{
			if (this.registered_objects.ContainsKey(obj))
			{
				return false;
			}
			ILease lease = obj.GetLifetimeService() as ILease;
			if (lease == null)
			{
				return false;
			}
			lease.Register(this);
			this.registered_objects.Add(obj, obj);
			return true;
		}

		// Token: 0x06004EA9 RID: 20137 RVA: 0x0011C38F File Offset: 0x0011A58F
		[SecurityCritical]
		public TimeSpan Renewal(ILease lease)
		{
			return this.renewal_time;
		}

		// Token: 0x06004EAA RID: 20138 RVA: 0x0011C483 File Offset: 0x0011A683
		public void Unregister(MarshalByRefObject obj)
		{
			if (!this.registered_objects.ContainsKey(obj))
			{
				return;
			}
			(obj.GetLifetimeService() as ILease).Unregister(this);
			this.registered_objects.Remove(obj);
		}

		// Token: 0x04002A00 RID: 10752
		private TimeSpan renewal_time;

		// Token: 0x04002A01 RID: 10753
		private Hashtable registered_objects = new Hashtable();
	}
}
