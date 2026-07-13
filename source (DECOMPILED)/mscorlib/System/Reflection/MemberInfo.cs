using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Reflection
{
	// Token: 0x020002ED RID: 749
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_MemberInfo))]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public abstract class MemberInfo : ICustomAttributeProvider, _MemberInfo
	{
		// Token: 0x06002078 RID: 8312 RVA: 0x0002126B File Offset: 0x0001F46B
		internal virtual bool CacheEquals(object o)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06002079 RID: 8313
		public abstract MemberTypes MemberType { get; }

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x0600207A RID: 8314
		public abstract string Name { get; }

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x0600207B RID: 8315
		public abstract Type DeclaringType { get; }

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x0600207C RID: 8316
		public abstract Type ReflectedType { get; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x0600207D RID: 8317 RVA: 0x0007E3BC File Offset: 0x0007C5BC
		public virtual IEnumerable<CustomAttributeData> CustomAttributes
		{
			get
			{
				return this.GetCustomAttributesData();
			}
		}

		// Token: 0x0600207E RID: 8318
		public abstract object[] GetCustomAttributes(bool inherit);

		// Token: 0x0600207F RID: 8319
		public abstract object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x06002080 RID: 8320
		public abstract bool IsDefined(Type attributeType, bool inherit);

		// Token: 0x06002081 RID: 8321 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual IList<CustomAttributeData> GetCustomAttributesData()
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06002082 RID: 8322
		public virtual extern int MetadataToken
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06002083 RID: 8323 RVA: 0x0007E3C4 File Offset: 0x0007C5C4
		public virtual Module Module
		{
			get
			{
				if (this is Type)
				{
					return ((Type)this).Module;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x0007E3E0 File Offset: 0x0007C5E0
		public static bool operator ==(MemberInfo left, MemberInfo right)
		{
			if (left == right)
			{
				return true;
			}
			if (left == null || right == null)
			{
				return false;
			}
			Type type;
			Type type2;
			if ((type = left as Type) != null && (type2 = right as Type) != null)
			{
				return type == type2;
			}
			MethodBase methodBase;
			MethodBase methodBase2;
			if ((methodBase = left as MethodBase) != null && (methodBase2 = right as MethodBase) != null)
			{
				return methodBase == methodBase2;
			}
			FieldInfo fieldInfo;
			FieldInfo fieldInfo2;
			if ((fieldInfo = left as FieldInfo) != null && (fieldInfo2 = right as FieldInfo) != null)
			{
				return fieldInfo == fieldInfo2;
			}
			EventInfo eventInfo;
			EventInfo eventInfo2;
			if ((eventInfo = left as EventInfo) != null && (eventInfo2 = right as EventInfo) != null)
			{
				return eventInfo == eventInfo2;
			}
			PropertyInfo propertyInfo;
			PropertyInfo propertyInfo2;
			return (propertyInfo = left as PropertyInfo) != null && (propertyInfo2 = right as PropertyInfo) != null && propertyInfo == propertyInfo2;
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x0007E4D0 File Offset: 0x0007C6D0
		public static bool operator !=(MemberInfo left, MemberInfo right)
		{
			return !(left == right);
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x0007E4DC File Offset: 0x0007C6DC
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x0007E4E5 File Offset: 0x0007C6E5
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x00033A19 File Offset: 0x00031C19
		Type _MemberInfo.GetType()
		{
			return base.GetType();
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MemberInfo.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MemberInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MemberInfo.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MemberInfo.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}
	}
}
