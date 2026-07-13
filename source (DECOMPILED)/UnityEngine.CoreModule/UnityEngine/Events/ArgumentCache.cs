using System;
using UnityEngine.Serialization;

namespace UnityEngine.Events
{
	// Token: 0x02000290 RID: 656
	[Serializable]
	internal class ArgumentCache : ISerializationCallbackReceiver
	{
		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06001B3F RID: 6975 RVA: 0x0002B7D0 File Offset: 0x000299D0
		// (set) Token: 0x06001B40 RID: 6976 RVA: 0x0002B7E8 File Offset: 0x000299E8
		public Object unityObjectArgument
		{
			get
			{
				return this.m_ObjectArgument;
			}
			set
			{
				this.m_ObjectArgument = value;
				this.m_ObjectArgumentAssemblyTypeName = ((value != null) ? value.GetType().AssemblyQualifiedName : string.Empty);
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06001B41 RID: 6977 RVA: 0x0002B814 File Offset: 0x00029A14
		public string unityObjectArgumentAssemblyTypeName
		{
			get
			{
				return this.m_ObjectArgumentAssemblyTypeName;
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06001B42 RID: 6978 RVA: 0x0002B82C File Offset: 0x00029A2C
		// (set) Token: 0x06001B43 RID: 6979 RVA: 0x0002B844 File Offset: 0x00029A44
		public int intArgument
		{
			get
			{
				return this.m_IntArgument;
			}
			set
			{
				this.m_IntArgument = value;
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001B44 RID: 6980 RVA: 0x0002B850 File Offset: 0x00029A50
		// (set) Token: 0x06001B45 RID: 6981 RVA: 0x0002B868 File Offset: 0x00029A68
		public float floatArgument
		{
			get
			{
				return this.m_FloatArgument;
			}
			set
			{
				this.m_FloatArgument = value;
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001B46 RID: 6982 RVA: 0x0002B874 File Offset: 0x00029A74
		// (set) Token: 0x06001B47 RID: 6983 RVA: 0x0002B88C File Offset: 0x00029A8C
		public string stringArgument
		{
			get
			{
				return this.m_StringArgument;
			}
			set
			{
				this.m_StringArgument = value;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001B48 RID: 6984 RVA: 0x0002B898 File Offset: 0x00029A98
		// (set) Token: 0x06001B49 RID: 6985 RVA: 0x0002B8B0 File Offset: 0x00029AB0
		public bool boolArgument
		{
			get
			{
				return this.m_BoolArgument;
			}
			set
			{
				this.m_BoolArgument = value;
			}
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x0002B8BA File Offset: 0x00029ABA
		public void OnBeforeSerialize()
		{
			this.m_ObjectArgumentAssemblyTypeName = UnityEventTools.TidyAssemblyTypeName(this.m_ObjectArgumentAssemblyTypeName);
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x0002B8BA File Offset: 0x00029ABA
		public void OnAfterDeserialize()
		{
			this.m_ObjectArgumentAssemblyTypeName = UnityEventTools.TidyAssemblyTypeName(this.m_ObjectArgumentAssemblyTypeName);
		}

		// Token: 0x040008E5 RID: 2277
		[SerializeField]
		[FormerlySerializedAs("objectArgument")]
		private Object m_ObjectArgument;

		// Token: 0x040008E6 RID: 2278
		[SerializeField]
		[FormerlySerializedAs("objectArgumentAssemblyTypeName")]
		private string m_ObjectArgumentAssemblyTypeName;

		// Token: 0x040008E7 RID: 2279
		[SerializeField]
		[FormerlySerializedAs("intArgument")]
		private int m_IntArgument;

		// Token: 0x040008E8 RID: 2280
		[FormerlySerializedAs("floatArgument")]
		[SerializeField]
		private float m_FloatArgument;

		// Token: 0x040008E9 RID: 2281
		[SerializeField]
		[FormerlySerializedAs("stringArgument")]
		private string m_StringArgument;

		// Token: 0x040008EA RID: 2282
		[SerializeField]
		private bool m_BoolArgument;
	}
}
