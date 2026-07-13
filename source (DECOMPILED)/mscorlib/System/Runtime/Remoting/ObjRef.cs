using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Channels;
using System.Runtime.Serialization;
using System.Security;

namespace System.Runtime.Remoting
{
	// Token: 0x02000752 RID: 1874
	[ComVisible(true)]
	[Serializable]
	public class ObjRef : IObjectReference, ISerializable
	{
		// Token: 0x06004D60 RID: 19808 RVA: 0x00117231 File Offset: 0x00115431
		public ObjRef()
		{
			this.UpdateChannelInfo();
		}

		// Token: 0x06004D61 RID: 19809 RVA: 0x0011723F File Offset: 0x0011543F
		internal ObjRef(string uri, IChannelInfo cinfo)
		{
			this.uri = uri;
			this.channel_info = cinfo;
		}

		// Token: 0x06004D62 RID: 19810 RVA: 0x00117258 File Offset: 0x00115458
		internal ObjRef DeserializeInTheCurrentDomain(int domainId, byte[] tInfo)
		{
			string text = string.Copy(this.uri);
			ChannelInfo channelInfo = new ChannelInfo(new CrossAppDomainData(domainId));
			ObjRef objRef = new ObjRef(text, channelInfo);
			IRemotingTypeInfo remotingTypeInfo = (IRemotingTypeInfo)CADSerializer.DeserializeObjectSafe(tInfo);
			objRef.typeInfo = remotingTypeInfo;
			return objRef;
		}

		// Token: 0x06004D63 RID: 19811 RVA: 0x00117295 File Offset: 0x00115495
		internal byte[] SerializeType()
		{
			if (this.typeInfo == null)
			{
				throw new Exception("Attempt to serialize a null TypeInfo.");
			}
			return CADSerializer.SerializeObject(this.typeInfo).GetBuffer();
		}

		// Token: 0x06004D64 RID: 19812 RVA: 0x001172BC File Offset: 0x001154BC
		internal ObjRef(ObjRef o, bool unmarshalAsProxy)
		{
			this.channel_info = o.channel_info;
			this.uri = o.uri;
			this.typeInfo = o.typeInfo;
			this.envoyInfo = o.envoyInfo;
			this.flags = o.flags;
			if (unmarshalAsProxy)
			{
				this.flags |= ObjRef.MarshalledObjectRef;
			}
		}

		// Token: 0x06004D65 RID: 19813 RVA: 0x00117320 File Offset: 0x00115520
		public ObjRef(MarshalByRefObject o, Type requestedType)
		{
			if (o == null)
			{
				throw new ArgumentNullException("o");
			}
			if (requestedType == null)
			{
				throw new ArgumentNullException("requestedType");
			}
			this.uri = RemotingServices.GetObjectUri(o);
			this.typeInfo = new TypeInfo(requestedType);
			if (!requestedType.IsInstanceOfType(o))
			{
				throw new RemotingException("The server object type cannot be cast to the requested type " + requestedType.FullName);
			}
			this.UpdateChannelInfo();
		}

		// Token: 0x06004D66 RID: 19814 RVA: 0x00117392 File Offset: 0x00115592
		internal ObjRef(Type type, string url, object remoteChannelData)
		{
			this.uri = url;
			this.typeInfo = new TypeInfo(type);
			if (remoteChannelData != null)
			{
				this.channel_info = new ChannelInfo(remoteChannelData);
			}
			this.flags |= ObjRef.WellKnowObjectRef;
		}

		// Token: 0x06004D67 RID: 19815 RVA: 0x001173D0 File Offset: 0x001155D0
		protected ObjRef(SerializationInfo info, StreamingContext context)
		{
			SerializationInfoEnumerator enumerator = info.GetEnumerator();
			bool flag = true;
			while (enumerator.MoveNext())
			{
				string name = enumerator.Name;
				if (!(name == "uri"))
				{
					if (!(name == "typeInfo"))
					{
						if (!(name == "channelInfo"))
						{
							if (!(name == "envoyInfo"))
							{
								if (!(name == "fIsMarshalled"))
								{
									if (!(name == "objrefFlags"))
									{
										throw new NotSupportedException();
									}
									this.flags = Convert.ToInt32(enumerator.Value);
								}
								else
								{
									object value = enumerator.Value;
									int num;
									if (value is string)
									{
										num = ((IConvertible)value).ToInt32(null);
									}
									else
									{
										num = (int)value;
									}
									if (num == 0)
									{
										flag = false;
									}
								}
							}
							else
							{
								this.envoyInfo = (IEnvoyInfo)enumerator.Value;
							}
						}
						else
						{
							this.channel_info = (IChannelInfo)enumerator.Value;
						}
					}
					else
					{
						this.typeInfo = (IRemotingTypeInfo)enumerator.Value;
					}
				}
				else
				{
					this.uri = (string)enumerator.Value;
				}
			}
			if (flag)
			{
				this.flags |= ObjRef.MarshalledObjectRef;
			}
		}

		// Token: 0x06004D68 RID: 19816 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal bool IsPossibleToCAD()
		{
			return false;
		}

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06004D69 RID: 19817 RVA: 0x00117506 File Offset: 0x00115706
		internal bool IsReferenceToWellKnow
		{
			get
			{
				return (this.flags & ObjRef.WellKnowObjectRef) > 0;
			}
		}

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06004D6A RID: 19818 RVA: 0x00117517 File Offset: 0x00115717
		// (set) Token: 0x06004D6B RID: 19819 RVA: 0x0011751F File Offset: 0x0011571F
		public virtual IChannelInfo ChannelInfo
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get
			{
				return this.channel_info;
			}
			set
			{
				this.channel_info = value;
			}
		}

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06004D6C RID: 19820 RVA: 0x00117528 File Offset: 0x00115728
		// (set) Token: 0x06004D6D RID: 19821 RVA: 0x00117530 File Offset: 0x00115730
		public virtual IEnvoyInfo EnvoyInfo
		{
			get
			{
				return this.envoyInfo;
			}
			set
			{
				this.envoyInfo = value;
			}
		}

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06004D6E RID: 19822 RVA: 0x00117539 File Offset: 0x00115739
		// (set) Token: 0x06004D6F RID: 19823 RVA: 0x00117541 File Offset: 0x00115741
		public virtual IRemotingTypeInfo TypeInfo
		{
			get
			{
				return this.typeInfo;
			}
			set
			{
				this.typeInfo = value;
			}
		}

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06004D70 RID: 19824 RVA: 0x0011754A File Offset: 0x0011574A
		// (set) Token: 0x06004D71 RID: 19825 RVA: 0x00117552 File Offset: 0x00115752
		public virtual string URI
		{
			get
			{
				return this.uri;
			}
			set
			{
				this.uri = value;
			}
		}

		// Token: 0x06004D72 RID: 19826 RVA: 0x0011755C File Offset: 0x0011575C
		[SecurityCritical]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(base.GetType());
			info.AddValue("uri", this.uri);
			info.AddValue("typeInfo", this.typeInfo, typeof(IRemotingTypeInfo));
			info.AddValue("envoyInfo", this.envoyInfo, typeof(IEnvoyInfo));
			info.AddValue("channelInfo", this.channel_info, typeof(IChannelInfo));
			info.AddValue("objrefFlags", this.flags);
		}

		// Token: 0x06004D73 RID: 19827 RVA: 0x001175E8 File Offset: 0x001157E8
		[SecurityCritical]
		public virtual object GetRealObject(StreamingContext context)
		{
			if ((this.flags & ObjRef.MarshalledObjectRef) > 0)
			{
				return RemotingServices.Unmarshal(this);
			}
			return this;
		}

		// Token: 0x06004D74 RID: 19828 RVA: 0x00117604 File Offset: 0x00115804
		public bool IsFromThisAppDomain()
		{
			Identity identityForUri = RemotingServices.GetIdentityForUri(this.uri);
			return identityForUri != null && identityForUri.IsFromThisAppDomain;
		}

		// Token: 0x06004D75 RID: 19829 RVA: 0x00117628 File Offset: 0x00115828
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public bool IsFromThisProcess()
		{
			foreach (object obj in this.channel_info.ChannelData)
			{
				if (obj is CrossAppDomainData)
				{
					return ((CrossAppDomainData)obj).ProcessID == RemotingConfiguration.ProcessId;
				}
			}
			return true;
		}

		// Token: 0x06004D76 RID: 19830 RVA: 0x00117672 File Offset: 0x00115872
		internal void UpdateChannelInfo()
		{
			this.channel_info = new ChannelInfo();
		}

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06004D77 RID: 19831 RVA: 0x0011767F File Offset: 0x0011587F
		internal Type ServerType
		{
			get
			{
				if (this._serverType == null)
				{
					this._serverType = Type.GetType(this.typeInfo.TypeName);
				}
				return this._serverType;
			}
		}

		// Token: 0x06004D78 RID: 19832 RVA: 0x00002194 File Offset: 0x00000394
		internal void SetDomainID(int id)
		{
		}

		// Token: 0x0400299D RID: 10653
		private IChannelInfo channel_info;

		// Token: 0x0400299E RID: 10654
		private string uri;

		// Token: 0x0400299F RID: 10655
		private IRemotingTypeInfo typeInfo;

		// Token: 0x040029A0 RID: 10656
		private IEnvoyInfo envoyInfo;

		// Token: 0x040029A1 RID: 10657
		private int flags;

		// Token: 0x040029A2 RID: 10658
		private Type _serverType;

		// Token: 0x040029A3 RID: 10659
		private static int MarshalledObjectRef = 1;

		// Token: 0x040029A4 RID: 10660
		private static int WellKnowObjectRef = 2;
	}
}
