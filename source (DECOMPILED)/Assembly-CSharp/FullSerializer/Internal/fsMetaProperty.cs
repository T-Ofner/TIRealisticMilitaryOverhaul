using System;
using System.Reflection;

namespace FullSerializer.Internal
{
	// Token: 0x0200047F RID: 1151
	public class fsMetaProperty
	{
		// Token: 0x0600189E RID: 6302 RVA: 0x0007F4A8 File Offset: 0x0007D6A8
		internal fsMetaProperty(fsConfig config, FieldInfo field)
		{
			this._memberInfo = field;
			this.StorageType = field.FieldType;
			this.MemberName = field.Name;
			this.IsPublic = field.IsPublic;
			this.IsReadOnly = field.IsInitOnly;
			this.CanRead = true;
			this.CanWrite = true;
			this.CommonInitialize(config);
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x0007F508 File Offset: 0x0007D708
		internal fsMetaProperty(fsConfig config, PropertyInfo property)
		{
			this._memberInfo = property;
			this.StorageType = property.PropertyType;
			this.MemberName = property.Name;
			this.IsPublic = property.GetGetMethod() != null && property.GetGetMethod().IsPublic && property.GetSetMethod() != null && property.GetSetMethod().IsPublic;
			this.IsReadOnly = false;
			this.CanRead = property.CanRead;
			this.CanWrite = property.CanWrite;
			this.CommonInitialize(config);
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x0007F5A0 File Offset: 0x0007D7A0
		private void CommonInitialize(fsConfig config)
		{
			fsPropertyAttribute attribute = fsPortableReflection.GetAttribute<fsPropertyAttribute>(this._memberInfo);
			if (attribute != null)
			{
				this.JsonName = attribute.Name;
				this.OverrideConverterType = attribute.Converter;
			}
			if (string.IsNullOrEmpty(this.JsonName))
			{
				this.JsonName = config.GetJsonNameFromMemberName(this.MemberName, this._memberInfo);
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x0007F5FE File Offset: 0x0007D7FE
		// (set) Token: 0x060018A2 RID: 6306 RVA: 0x0007F606 File Offset: 0x0007D806
		public Type StorageType { get; private set; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x0007F60F File Offset: 0x0007D80F
		// (set) Token: 0x060018A4 RID: 6308 RVA: 0x0007F617 File Offset: 0x0007D817
		public Type OverrideConverterType { get; private set; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x0007F620 File Offset: 0x0007D820
		// (set) Token: 0x060018A6 RID: 6310 RVA: 0x0007F628 File Offset: 0x0007D828
		public bool CanRead { get; private set; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060018A7 RID: 6311 RVA: 0x0007F631 File Offset: 0x0007D831
		// (set) Token: 0x060018A8 RID: 6312 RVA: 0x0007F639 File Offset: 0x0007D839
		public bool CanWrite { get; private set; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060018A9 RID: 6313 RVA: 0x0007F642 File Offset: 0x0007D842
		// (set) Token: 0x060018AA RID: 6314 RVA: 0x0007F64A File Offset: 0x0007D84A
		public string JsonName { get; private set; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x0007F653 File Offset: 0x0007D853
		// (set) Token: 0x060018AC RID: 6316 RVA: 0x0007F65B File Offset: 0x0007D85B
		public string MemberName { get; private set; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060018AD RID: 6317 RVA: 0x0007F664 File Offset: 0x0007D864
		// (set) Token: 0x060018AE RID: 6318 RVA: 0x0007F66C File Offset: 0x0007D86C
		public bool IsPublic { get; private set; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x0007F675 File Offset: 0x0007D875
		// (set) Token: 0x060018B0 RID: 6320 RVA: 0x0007F67D File Offset: 0x0007D87D
		public bool IsReadOnly { get; private set; }

		// Token: 0x060018B1 RID: 6321 RVA: 0x0007F688 File Offset: 0x0007D888
		public void Write(object context, object value)
		{
			FieldInfo fieldInfo = this._memberInfo as FieldInfo;
			PropertyInfo propertyInfo = this._memberInfo as PropertyInfo;
			if (fieldInfo != null)
			{
				fieldInfo.SetValue(context, value);
				return;
			}
			if (propertyInfo != null)
			{
				MethodInfo setMethod = propertyInfo.GetSetMethod(true);
				if (setMethod != null)
				{
					setMethod.Invoke(context, new object[] { value });
				}
			}
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x0007F6EB File Offset: 0x0007D8EB
		public object Read(object context)
		{
			if (this._memberInfo is PropertyInfo)
			{
				return ((PropertyInfo)this._memberInfo).GetValue(context, new object[0]);
			}
			return ((FieldInfo)this._memberInfo).GetValue(context);
		}

		// Token: 0x040015B1 RID: 5553
		private MemberInfo _memberInfo;
	}
}
