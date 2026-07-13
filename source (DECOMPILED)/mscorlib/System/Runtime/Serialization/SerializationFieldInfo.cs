using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.Remoting.Metadata;
using System.Security;
using System.Threading;

namespace System.Runtime.Serialization
{
	// Token: 0x020006EE RID: 1774
	internal sealed class SerializationFieldInfo : FieldInfo
	{
		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06004AAD RID: 19117 RVA: 0x0010B866 File Offset: 0x00109A66
		public override Module Module
		{
			get
			{
				return this.m_field.Module;
			}
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06004AAE RID: 19118 RVA: 0x0010B873 File Offset: 0x00109A73
		public override int MetadataToken
		{
			get
			{
				return this.m_field.MetadataToken;
			}
		}

		// Token: 0x06004AAF RID: 19119 RVA: 0x0010B880 File Offset: 0x00109A80
		internal SerializationFieldInfo(RuntimeFieldInfo field, string namePrefix)
		{
			this.m_field = field;
			this.m_serializationName = namePrefix + "+" + this.m_field.Name;
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06004AB0 RID: 19120 RVA: 0x0010B8AB File Offset: 0x00109AAB
		public override string Name
		{
			get
			{
				return this.m_serializationName;
			}
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06004AB1 RID: 19121 RVA: 0x0010B8B3 File Offset: 0x00109AB3
		public override Type DeclaringType
		{
			get
			{
				return this.m_field.DeclaringType;
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06004AB2 RID: 19122 RVA: 0x0010B8C0 File Offset: 0x00109AC0
		public override Type ReflectedType
		{
			get
			{
				return this.m_field.ReflectedType;
			}
		}

		// Token: 0x06004AB3 RID: 19123 RVA: 0x0010B8CD File Offset: 0x00109ACD
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.m_field.GetCustomAttributes(inherit);
		}

		// Token: 0x06004AB4 RID: 19124 RVA: 0x0010B8DB File Offset: 0x00109ADB
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.m_field.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x06004AB5 RID: 19125 RVA: 0x0010B8EA File Offset: 0x00109AEA
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.m_field.IsDefined(attributeType, inherit);
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06004AB6 RID: 19126 RVA: 0x0010B8F9 File Offset: 0x00109AF9
		public override Type FieldType
		{
			get
			{
				return this.m_field.FieldType;
			}
		}

		// Token: 0x06004AB7 RID: 19127 RVA: 0x0010B906 File Offset: 0x00109B06
		public override object GetValue(object obj)
		{
			return this.m_field.GetValue(obj);
		}

		// Token: 0x06004AB8 RID: 19128 RVA: 0x0010B914 File Offset: 0x00109B14
		[SecurityCritical]
		internal object InternalGetValue(object obj)
		{
			RtFieldInfo rtFieldInfo = this.m_field as RtFieldInfo;
			if (rtFieldInfo != null)
			{
				rtFieldInfo.CheckConsistency(obj);
				return rtFieldInfo.UnsafeGetValue(obj);
			}
			return this.m_field.GetValue(obj);
		}

		// Token: 0x06004AB9 RID: 19129 RVA: 0x0010B951 File Offset: 0x00109B51
		public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			this.m_field.SetValue(obj, value, invokeAttr, binder, culture);
		}

		// Token: 0x06004ABA RID: 19130 RVA: 0x0010B968 File Offset: 0x00109B68
		[SecurityCritical]
		internal void InternalSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			RtFieldInfo rtFieldInfo = this.m_field as RtFieldInfo;
			if (rtFieldInfo != null)
			{
				rtFieldInfo.CheckConsistency(obj);
				rtFieldInfo.UnsafeSetValue(obj, value, invokeAttr, binder, culture);
				return;
			}
			this.m_field.SetValue(obj, value, invokeAttr, binder, culture);
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06004ABB RID: 19131 RVA: 0x0010B9B1 File Offset: 0x00109BB1
		internal RuntimeFieldInfo FieldInfo
		{
			get
			{
				return this.m_field;
			}
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06004ABC RID: 19132 RVA: 0x0010B9B9 File Offset: 0x00109BB9
		public override RuntimeFieldHandle FieldHandle
		{
			get
			{
				return this.m_field.FieldHandle;
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06004ABD RID: 19133 RVA: 0x0010B9C6 File Offset: 0x00109BC6
		public override FieldAttributes Attributes
		{
			get
			{
				return this.m_field.Attributes;
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06004ABE RID: 19134 RVA: 0x0010B9D4 File Offset: 0x00109BD4
		internal RemotingFieldCachedData RemotingCache
		{
			get
			{
				RemotingFieldCachedData remotingFieldCachedData = this.m_cachedData;
				if (remotingFieldCachedData == null)
				{
					remotingFieldCachedData = new RemotingFieldCachedData(this);
					RemotingFieldCachedData remotingFieldCachedData2 = Interlocked.CompareExchange<RemotingFieldCachedData>(ref this.m_cachedData, remotingFieldCachedData, null);
					if (remotingFieldCachedData2 != null)
					{
						remotingFieldCachedData = remotingFieldCachedData2;
					}
				}
				return remotingFieldCachedData;
			}
		}

		// Token: 0x04002707 RID: 9991
		internal const string FakeNameSeparatorString = "+";

		// Token: 0x04002708 RID: 9992
		private RuntimeFieldInfo m_field;

		// Token: 0x04002709 RID: 9993
		private string m_serializationName;

		// Token: 0x0400270A RID: 9994
		private RemotingFieldCachedData m_cachedData;
	}
}
