using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;

namespace System.Security
{
	// Token: 0x0200054C RID: 1356
	[ComVisible(true)]
	[Serializable]
	public class SecurityException : SystemException
	{
		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06003D0E RID: 15630 RVA: 0x000DC26C File Offset: 0x000DA46C
		// (set) Token: 0x06003D0F RID: 15631 RVA: 0x000DC274 File Offset: 0x000DA474
		[ComVisible(false)]
		public SecurityAction Action
		{
			get
			{
				return this._action;
			}
			set
			{
				this._action = value;
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06003D10 RID: 15632 RVA: 0x000DC27D File Offset: 0x000DA47D
		// (set) Token: 0x06003D11 RID: 15633 RVA: 0x000DC285 File Offset: 0x000DA485
		[ComVisible(false)]
		public object DenySetInstance
		{
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true, ControlPolicy = true)]
			get
			{
				return this._denyset;
			}
			set
			{
				this._denyset = value;
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06003D12 RID: 15634 RVA: 0x000DC28E File Offset: 0x000DA48E
		// (set) Token: 0x06003D13 RID: 15635 RVA: 0x000DC296 File Offset: 0x000DA496
		[ComVisible(false)]
		public AssemblyName FailedAssemblyInfo
		{
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true, ControlPolicy = true)]
			get
			{
				return this._assembly;
			}
			set
			{
				this._assembly = value;
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06003D14 RID: 15636 RVA: 0x000DC29F File Offset: 0x000DA49F
		// (set) Token: 0x06003D15 RID: 15637 RVA: 0x000DC2A7 File Offset: 0x000DA4A7
		[ComVisible(false)]
		public MethodInfo Method
		{
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true, ControlPolicy = true)]
			get
			{
				return this._method;
			}
			set
			{
				this._method = value;
			}
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06003D16 RID: 15638 RVA: 0x000DC2B0 File Offset: 0x000DA4B0
		// (set) Token: 0x06003D17 RID: 15639 RVA: 0x000DC2B8 File Offset: 0x000DA4B8
		[ComVisible(false)]
		public object PermitOnlySetInstance
		{
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true, ControlPolicy = true)]
			get
			{
				return this._permitset;
			}
			set
			{
				this._permitset = value;
			}
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06003D18 RID: 15640 RVA: 0x000DC2C1 File Offset: 0x000DA4C1
		// (set) Token: 0x06003D19 RID: 15641 RVA: 0x000DC2C9 File Offset: 0x000DA4C9
		public string Url
		{
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true, ControlPolicy = true)]
			get
			{
				return this._url;
			}
			set
			{
				this._url = value;
			}
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06003D1A RID: 15642 RVA: 0x000DC2D2 File Offset: 0x000DA4D2
		// (set) Token: 0x06003D1B RID: 15643 RVA: 0x000DC2DA File Offset: 0x000DA4DA
		public SecurityZone Zone
		{
			get
			{
				return this._zone;
			}
			set
			{
				this._zone = value;
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06003D1C RID: 15644 RVA: 0x000DC2E3 File Offset: 0x000DA4E3
		// (set) Token: 0x06003D1D RID: 15645 RVA: 0x000DC2EB File Offset: 0x000DA4EB
		[ComVisible(false)]
		public object Demanded
		{
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true, ControlPolicy = true)]
			get
			{
				return this._demanded;
			}
			set
			{
				this._demanded = value;
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06003D1E RID: 15646 RVA: 0x000DC2F4 File Offset: 0x000DA4F4
		// (set) Token: 0x06003D1F RID: 15647 RVA: 0x000DC2FC File Offset: 0x000DA4FC
		public IPermission FirstPermissionThatFailed
		{
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true, ControlPolicy = true)]
			get
			{
				return this._firstperm;
			}
			set
			{
				this._firstperm = value;
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06003D20 RID: 15648 RVA: 0x000DC305 File Offset: 0x000DA505
		// (set) Token: 0x06003D21 RID: 15649 RVA: 0x000DC30D File Offset: 0x000DA50D
		public string PermissionState
		{
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true, ControlPolicy = true)]
			get
			{
				return this.permissionState;
			}
			set
			{
				this.permissionState = value;
			}
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06003D22 RID: 15650 RVA: 0x000DC316 File Offset: 0x000DA516
		// (set) Token: 0x06003D23 RID: 15651 RVA: 0x000DC31E File Offset: 0x000DA51E
		public Type PermissionType
		{
			get
			{
				return this.permissionType;
			}
			set
			{
				this.permissionType = value;
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06003D24 RID: 15652 RVA: 0x000DC327 File Offset: 0x000DA527
		// (set) Token: 0x06003D25 RID: 15653 RVA: 0x000DC32F File Offset: 0x000DA52F
		public string GrantedSet
		{
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true, ControlPolicy = true)]
			get
			{
				return this._granted;
			}
			set
			{
				this._granted = value;
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06003D26 RID: 15654 RVA: 0x000DC338 File Offset: 0x000DA538
		// (set) Token: 0x06003D27 RID: 15655 RVA: 0x000DC340 File Offset: 0x000DA540
		public string RefusedSet
		{
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true, ControlPolicy = true)]
			get
			{
				return this._refused;
			}
			set
			{
				this._refused = value;
			}
		}

		// Token: 0x06003D28 RID: 15656 RVA: 0x000DC349 File Offset: 0x000DA549
		public SecurityException()
			: this(Locale.GetText("A security error has been detected."))
		{
		}

		// Token: 0x06003D29 RID: 15657 RVA: 0x000DC35B File Offset: 0x000DA55B
		public SecurityException(string message)
			: base(message)
		{
			base.HResult = -2146233078;
		}

		// Token: 0x06003D2A RID: 15658 RVA: 0x000DC370 File Offset: 0x000DA570
		protected SecurityException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			base.HResult = -2146233078;
			SerializationInfoEnumerator enumerator = info.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Name == "PermissionState")
				{
					this.permissionState = (string)enumerator.Value;
					return;
				}
			}
		}

		// Token: 0x06003D2B RID: 15659 RVA: 0x000DC3C5 File Offset: 0x000DA5C5
		public SecurityException(string message, Exception inner)
			: base(message, inner)
		{
			base.HResult = -2146233078;
		}

		// Token: 0x06003D2C RID: 15660 RVA: 0x000DC3DA File Offset: 0x000DA5DA
		public SecurityException(string message, Type type)
			: base(message)
		{
			base.HResult = -2146233078;
			this.permissionType = type;
		}

		// Token: 0x06003D2D RID: 15661 RVA: 0x000DC3F5 File Offset: 0x000DA5F5
		public SecurityException(string message, Type type, string state)
			: base(message)
		{
			base.HResult = -2146233078;
			this.permissionType = type;
			this.permissionState = state;
		}

		// Token: 0x06003D2E RID: 15662 RVA: 0x000DC417 File Offset: 0x000DA617
		internal SecurityException(string message, PermissionSet granted, PermissionSet refused)
			: base(message)
		{
			base.HResult = -2146233078;
			this._granted = granted.ToString();
			this._refused = refused.ToString();
		}

		// Token: 0x06003D2F RID: 15663 RVA: 0x000DC443 File Offset: 0x000DA643
		public SecurityException(string message, object deny, object permitOnly, MethodInfo method, object demanded, IPermission permThatFailed)
			: base(message)
		{
			base.HResult = -2146233078;
			this._denyset = deny;
			this._permitset = permitOnly;
			this._method = method;
			this._demanded = demanded;
			this._firstperm = permThatFailed;
		}

		// Token: 0x06003D30 RID: 15664 RVA: 0x000DC480 File Offset: 0x000DA680
		public SecurityException(string message, AssemblyName assemblyName, PermissionSet grant, PermissionSet refused, MethodInfo method, SecurityAction action, object demanded, IPermission permThatFailed, Evidence evidence)
			: base(message)
		{
			base.HResult = -2146233078;
			this._assembly = assemblyName;
			this._granted = ((grant == null) ? string.Empty : grant.ToString());
			this._refused = ((refused == null) ? string.Empty : refused.ToString());
			this._method = method;
			this._action = action;
			this._demanded = demanded;
			this._firstperm = permThatFailed;
			if (this._firstperm != null)
			{
				this.permissionType = this._firstperm.GetType();
			}
			this._evidence = evidence;
		}

		// Token: 0x06003D31 RID: 15665 RVA: 0x000DC518 File Offset: 0x000DA718
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			try
			{
				info.AddValue("PermissionState", this.permissionState);
			}
			catch (SecurityException)
			{
			}
		}

		// Token: 0x06003D32 RID: 15666 RVA: 0x000DC554 File Offset: 0x000DA754
		[SecuritySafeCritical]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(base.ToString());
			try
			{
				if (this.permissionType != null)
				{
					stringBuilder.AppendFormat("{0}Type: {1}", Environment.NewLine, this.PermissionType);
				}
				if (this._method != null)
				{
					string text = this._method.ToString();
					int num = text.IndexOf(" ") + 1;
					stringBuilder.AppendFormat("{0}Method: {1} {2}.{3}", new object[]
					{
						Environment.NewLine,
						this._method.ReturnType.Name,
						this._method.ReflectedType,
						text.Substring(num)
					});
				}
				if (this.permissionState != null)
				{
					stringBuilder.AppendFormat("{0}State: {1}", Environment.NewLine, this.PermissionState);
				}
				if (this._granted != null && this._granted.Length > 0)
				{
					stringBuilder.AppendFormat("{0}Granted: {1}", Environment.NewLine, this.GrantedSet);
				}
				if (this._refused != null && this._refused.Length > 0)
				{
					stringBuilder.AppendFormat("{0}Refused: {1}", Environment.NewLine, this.RefusedSet);
				}
				if (this._demanded != null)
				{
					stringBuilder.AppendFormat("{0}Demanded: {1}", Environment.NewLine, this.Demanded);
				}
				if (this._firstperm != null)
				{
					stringBuilder.AppendFormat("{0}Failed Permission: {1}", Environment.NewLine, this.FirstPermissionThatFailed);
				}
				if (this._evidence != null)
				{
					stringBuilder.AppendFormat("{0}Evidences:", Environment.NewLine);
					foreach (object obj in this._evidence)
					{
						if (!(obj is Hash))
						{
							stringBuilder.AppendFormat("{0}\t{1}", Environment.NewLine, obj);
						}
					}
				}
			}
			catch (SecurityException)
			{
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04001F74 RID: 8052
		private string permissionState;

		// Token: 0x04001F75 RID: 8053
		private Type permissionType;

		// Token: 0x04001F76 RID: 8054
		private string _granted;

		// Token: 0x04001F77 RID: 8055
		private string _refused;

		// Token: 0x04001F78 RID: 8056
		private object _demanded;

		// Token: 0x04001F79 RID: 8057
		private IPermission _firstperm;

		// Token: 0x04001F7A RID: 8058
		private MethodInfo _method;

		// Token: 0x04001F7B RID: 8059
		private Evidence _evidence;

		// Token: 0x04001F7C RID: 8060
		private SecurityAction _action;

		// Token: 0x04001F7D RID: 8061
		private object _denyset;

		// Token: 0x04001F7E RID: 8062
		private object _permitset;

		// Token: 0x04001F7F RID: 8063
		private AssemblyName _assembly;

		// Token: 0x04001F80 RID: 8064
		private string _url;

		// Token: 0x04001F81 RID: 8065
		private SecurityZone _zone;
	}
}
