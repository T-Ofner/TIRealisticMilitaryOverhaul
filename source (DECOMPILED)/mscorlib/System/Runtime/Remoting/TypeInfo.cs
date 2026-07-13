using System;

namespace System.Runtime.Remoting
{
	// Token: 0x02000766 RID: 1894
	[Serializable]
	internal class TypeInfo : IRemotingTypeInfo
	{
		// Token: 0x06004E4F RID: 20047 RVA: 0x0011B18C File Offset: 0x0011938C
		public TypeInfo(Type type)
		{
			if (type.IsInterface)
			{
				this.serverType = typeof(MarshalByRefObject).AssemblyQualifiedName;
				this.serverHierarchy = new string[0];
				this.interfacesImplemented = new string[] { type.AssemblyQualifiedName };
				return;
			}
			this.serverType = type.AssemblyQualifiedName;
			int num = 0;
			Type type2 = type.BaseType;
			while (type2 != typeof(MarshalByRefObject) && type2 != null)
			{
				type2 = type2.BaseType;
				num++;
			}
			this.serverHierarchy = new string[num];
			type2 = type.BaseType;
			for (int i = 0; i < num; i++)
			{
				this.serverHierarchy[i] = type2.AssemblyQualifiedName;
				type2 = type2.BaseType;
			}
			Type[] interfaces = type.GetInterfaces();
			this.interfacesImplemented = new string[interfaces.Length];
			for (int j = 0; j < interfaces.Length; j++)
			{
				this.interfacesImplemented[j] = interfaces[j].AssemblyQualifiedName;
			}
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06004E50 RID: 20048 RVA: 0x0011B288 File Offset: 0x00119488
		// (set) Token: 0x06004E51 RID: 20049 RVA: 0x0011B290 File Offset: 0x00119490
		public string TypeName
		{
			get
			{
				return this.serverType;
			}
			set
			{
				this.serverType = value;
			}
		}

		// Token: 0x06004E52 RID: 20050 RVA: 0x0011B29C File Offset: 0x0011949C
		public bool CanCastTo(Type fromType, object o)
		{
			if (fromType == typeof(object))
			{
				return true;
			}
			if (fromType == typeof(MarshalByRefObject))
			{
				return true;
			}
			string text = fromType.AssemblyQualifiedName;
			int num = text.IndexOf(',');
			if (num != -1)
			{
				num = text.IndexOf(',', num + 1);
			}
			if (num != -1)
			{
				text = text.Substring(0, num + 1);
			}
			else
			{
				text += ",";
			}
			if ((this.serverType + ",").StartsWith(text))
			{
				return true;
			}
			if (this.serverHierarchy != null)
			{
				string[] array = this.serverHierarchy;
				for (int i = 0; i < array.Length; i++)
				{
					if ((array[i] + ",").StartsWith(text))
					{
						return true;
					}
				}
			}
			if (this.interfacesImplemented != null)
			{
				string[] array = this.interfacesImplemented;
				for (int i = 0; i < array.Length; i++)
				{
					if ((array[i] + ",").StartsWith(text))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x040029E3 RID: 10723
		private string serverType;

		// Token: 0x040029E4 RID: 10724
		private string[] serverHierarchy;

		// Token: 0x040029E5 RID: 10725
		private string[] interfacesImplemented;
	}
}
