using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000306 RID: 774
	[ComVisible(true)]
	[Serializable]
	public abstract class TypeInfo : Type, IReflectableType
	{
		// Token: 0x06002156 RID: 8534 RVA: 0x0007F729 File Offset: 0x0007D929
		[FriendAccessAllowed]
		internal TypeInfo()
		{
		}

		// Token: 0x06002157 RID: 8535 RVA: 0x00002119 File Offset: 0x00000319
		TypeInfo IReflectableType.GetTypeInfo()
		{
			return this;
		}

		// Token: 0x06002158 RID: 8536 RVA: 0x00002119 File Offset: 0x00000319
		public virtual Type AsType()
		{
			return this;
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06002159 RID: 8537 RVA: 0x0007F731 File Offset: 0x0007D931
		public virtual Type[] GenericTypeParameters
		{
			get
			{
				if (this.IsGenericTypeDefinition)
				{
					return this.GetGenericArguments();
				}
				return Type.EmptyTypes;
			}
		}

		// Token: 0x0600215A RID: 8538 RVA: 0x0007F748 File Offset: 0x0007D948
		public virtual bool IsAssignableFrom(TypeInfo typeInfo)
		{
			if (typeInfo == null)
			{
				return false;
			}
			if (this == typeInfo)
			{
				return true;
			}
			if (typeInfo.IsSubclassOf(this))
			{
				return true;
			}
			if (base.IsInterface)
			{
				return typeInfo.ImplementInterface(this);
			}
			if (this.IsGenericParameter)
			{
				Type[] genericParameterConstraints = this.GetGenericParameterConstraints();
				for (int i = 0; i < genericParameterConstraints.Length; i++)
				{
					if (!genericParameterConstraints[i].IsAssignableFrom(typeInfo))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x0007F7B3 File Offset: 0x0007D9B3
		public virtual EventInfo GetDeclaredEvent(string name)
		{
			return this.GetEvent(name, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x0600215C RID: 8540 RVA: 0x0007F7BE File Offset: 0x0007D9BE
		public virtual FieldInfo GetDeclaredField(string name)
		{
			return this.GetField(name, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x0600215D RID: 8541 RVA: 0x0007F7C9 File Offset: 0x0007D9C9
		public virtual MethodInfo GetDeclaredMethod(string name)
		{
			return base.GetMethod(name, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x0600215E RID: 8542 RVA: 0x0007F7D4 File Offset: 0x0007D9D4
		public virtual IEnumerable<MethodInfo> GetDeclaredMethods(string name)
		{
			foreach (MethodInfo methodInfo in this.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
			{
				if (methodInfo.Name == name)
				{
					yield return methodInfo;
				}
			}
			MethodInfo[] array = null;
			yield break;
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x0007F7EC File Offset: 0x0007D9EC
		public virtual TypeInfo GetDeclaredNestedType(string name)
		{
			Type nestedType = this.GetNestedType(name, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (nestedType == null)
			{
				return null;
			}
			return nestedType.GetTypeInfo();
		}

		// Token: 0x06002160 RID: 8544 RVA: 0x0007F814 File Offset: 0x0007DA14
		public virtual PropertyInfo GetDeclaredProperty(string name)
		{
			return base.GetProperty(name, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x0007F81F File Offset: 0x0007DA1F
		public virtual IEnumerable<ConstructorInfo> DeclaredConstructors
		{
			get
			{
				return this.GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06002162 RID: 8546 RVA: 0x0007F829 File Offset: 0x0007DA29
		public virtual IEnumerable<EventInfo> DeclaredEvents
		{
			get
			{
				return this.GetEvents(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x0007F833 File Offset: 0x0007DA33
		public virtual IEnumerable<FieldInfo> DeclaredFields
		{
			get
			{
				return this.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x0007F83D File Offset: 0x0007DA3D
		public virtual IEnumerable<MemberInfo> DeclaredMembers
		{
			get
			{
				return this.GetMembers(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x0007F847 File Offset: 0x0007DA47
		public virtual IEnumerable<MethodInfo> DeclaredMethods
		{
			get
			{
				return this.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06002166 RID: 8550 RVA: 0x0007F851 File Offset: 0x0007DA51
		public virtual IEnumerable<TypeInfo> DeclaredNestedTypes
		{
			get
			{
				foreach (Type type in this.GetNestedTypes(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
				{
					yield return type.GetTypeInfo();
				}
				Type[] array = null;
				yield break;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06002167 RID: 8551 RVA: 0x0007F861 File Offset: 0x0007DA61
		public virtual IEnumerable<PropertyInfo> DeclaredProperties
		{
			get
			{
				return this.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06002168 RID: 8552 RVA: 0x0007F86B File Offset: 0x0007DA6B
		public virtual IEnumerable<Type> ImplementedInterfaces
		{
			get
			{
				return this.GetInterfaces();
			}
		}
	}
}
