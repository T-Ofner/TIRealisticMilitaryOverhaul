using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Claims;

namespace System.Security.Principal
{
	// Token: 0x0200061E RID: 1566
	[ComVisible(true)]
	[Serializable]
	public class GenericIdentity : ClaimsIdentity
	{
		// Token: 0x0600442E RID: 17454 RVA: 0x000EFF8A File Offset: 0x000EE18A
		[SecuritySafeCritical]
		public GenericIdentity(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.m_name = name;
			this.m_type = "";
			this.AddNameClaim();
		}

		// Token: 0x0600442F RID: 17455 RVA: 0x000EFFB8 File Offset: 0x000EE1B8
		[SecuritySafeCritical]
		public GenericIdentity(string name, string type)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.m_name = name;
			this.m_type = type;
			this.AddNameClaim();
		}

		// Token: 0x06004430 RID: 17456 RVA: 0x000EFFF0 File Offset: 0x000EE1F0
		private GenericIdentity()
		{
		}

		// Token: 0x06004431 RID: 17457 RVA: 0x000EFFF8 File Offset: 0x000EE1F8
		protected GenericIdentity(GenericIdentity identity)
			: base(identity)
		{
			this.m_name = identity.m_name;
			this.m_type = identity.m_type;
		}

		// Token: 0x06004432 RID: 17458 RVA: 0x000F0019 File Offset: 0x000EE219
		public override ClaimsIdentity Clone()
		{
			return new GenericIdentity(this);
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06004433 RID: 17459 RVA: 0x000F0021 File Offset: 0x000EE221
		public override IEnumerable<Claim> Claims
		{
			get
			{
				return base.Claims;
			}
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06004434 RID: 17460 RVA: 0x000F0029 File Offset: 0x000EE229
		public override string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06004435 RID: 17461 RVA: 0x000F0031 File Offset: 0x000EE231
		public override string AuthenticationType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06004436 RID: 17462 RVA: 0x000F0039 File Offset: 0x000EE239
		public override bool IsAuthenticated
		{
			get
			{
				return !this.m_name.Equals("");
			}
		}

		// Token: 0x06004437 RID: 17463 RVA: 0x000F0050 File Offset: 0x000EE250
		[OnDeserialized]
		private void OnDeserializedMethod(StreamingContext context)
		{
			bool flag = false;
			using (IEnumerator<Claim> enumerator = base.Claims.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Claim claim = enumerator.Current;
					flag = true;
				}
			}
			if (!flag)
			{
				this.AddNameClaim();
			}
		}

		// Token: 0x06004438 RID: 17464 RVA: 0x000F00A8 File Offset: 0x000EE2A8
		[SecuritySafeCritical]
		private void AddNameClaim()
		{
			if (this.m_name != null)
			{
				base.AddClaim(new Claim(base.NameClaimType, this.m_name, "http://www.w3.org/2001/XMLSchema#string", "LOCAL AUTHORITY", "LOCAL AUTHORITY", this));
			}
		}

		// Token: 0x04002268 RID: 8808
		private string m_name;

		// Token: 0x04002269 RID: 8809
		private string m_type;
	}
}
