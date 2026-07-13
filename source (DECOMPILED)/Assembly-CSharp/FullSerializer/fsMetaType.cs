using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using FullSerializer.Internal;
using UnityEngine;

namespace FullSerializer
{
	// Token: 0x02000456 RID: 1110
	public class fsMetaType
	{
		// Token: 0x0600175C RID: 5980 RVA: 0x00079958 File Offset: 0x00077B58
		public static fsMetaType Get(fsConfig config, Type type)
		{
			Type typeFromHandle = typeof(fsMetaType);
			Dictionary<Type, fsMetaType> dictionary;
			lock (typeFromHandle)
			{
				if (!fsMetaType._configMetaTypes.TryGetValue(config, out dictionary))
				{
					dictionary = (fsMetaType._configMetaTypes[config] = new Dictionary<Type, fsMetaType>());
				}
			}
			fsMetaType fsMetaType;
			if (!dictionary.TryGetValue(type, out fsMetaType))
			{
				fsMetaType = new fsMetaType(config, type);
				dictionary[type] = fsMetaType;
			}
			return fsMetaType;
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x000799D8 File Offset: 0x00077BD8
		public static void ClearCache()
		{
			Type typeFromHandle = typeof(fsMetaType);
			lock (typeFromHandle)
			{
				fsMetaType._configMetaTypes = new Dictionary<fsConfig, Dictionary<Type, fsMetaType>>();
			}
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x00079A20 File Offset: 0x00077C20
		private fsMetaType(fsConfig config, Type reflectedType)
		{
			this.ReflectedType = reflectedType;
			List<fsMetaProperty> list = new List<fsMetaProperty>();
			fsMetaType.CollectProperties(config, list, reflectedType);
			this.Properties = list.ToArray();
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x00079A54 File Offset: 0x00077C54
		private static void CollectProperties(fsConfig config, List<fsMetaProperty> properties, Type reflectedType)
		{
			bool flag = config.DefaultMemberSerialization == fsMemberSerialization.OptIn;
			bool flag2 = config.DefaultMemberSerialization == fsMemberSerialization.OptOut;
			fsObjectAttribute attribute = fsPortableReflection.GetAttribute<fsObjectAttribute>(reflectedType);
			if (attribute != null)
			{
				flag = attribute.MemberSerialization == fsMemberSerialization.OptIn;
				flag2 = attribute.MemberSerialization == fsMemberSerialization.OptOut;
			}
			MemberInfo[] declaredMembers = reflectedType.GetDeclaredMembers();
			MemberInfo[] array = declaredMembers;
			for (int i = 0; i < array.Length; i++)
			{
				MemberInfo member = array[i];
				if (!config.IgnoreSerializeAttributes.Any<Type>((Type t) => fsPortableReflection.HasAttribute(member, t)))
				{
					PropertyInfo propertyInfo = member as PropertyInfo;
					FieldInfo fieldInfo = member as FieldInfo;
					if ((!(propertyInfo == null) || !(fieldInfo == null)) && (!(propertyInfo != null) || config.EnablePropertySerialization) && (!flag || config.SerializeAttributes.Any<Type>((Type t) => fsPortableReflection.HasAttribute(member, t))) && (!flag2 || !config.IgnoreSerializeAttributes.Any<Type>((Type t) => fsPortableReflection.HasAttribute(member, t))))
					{
						if (propertyInfo != null)
						{
							if (fsMetaType.CanSerializeProperty(config, propertyInfo, declaredMembers, flag2))
							{
								properties.Add(new fsMetaProperty(config, propertyInfo));
							}
						}
						else if (fieldInfo != null && fsMetaType.CanSerializeField(config, fieldInfo, flag2))
						{
							properties.Add(new fsMetaProperty(config, fieldInfo));
						}
					}
				}
			}
			if (reflectedType.Resolve().BaseType != null)
			{
				fsMetaType.CollectProperties(config, properties, reflectedType.Resolve().BaseType);
			}
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x00079BD6 File Offset: 0x00077DD6
		private static bool IsAutoProperty(PropertyInfo property, MemberInfo[] members)
		{
			return property.CanWrite && property.CanRead && fsPortableReflection.HasAttribute(property.GetGetMethod(), typeof(CompilerGeneratedAttribute), false);
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x00079C00 File Offset: 0x00077E00
		private static bool CanSerializeProperty(fsConfig config, PropertyInfo property, MemberInfo[] members, bool annotationFreeValue)
		{
			if (typeof(Delegate).IsAssignableFrom(property.PropertyType))
			{
				return false;
			}
			MethodInfo getMethod = property.GetGetMethod(false);
			MethodInfo setMethod = property.GetSetMethod(false);
			return (!(getMethod != null) || !getMethod.IsStatic) && (!(setMethod != null) || !setMethod.IsStatic) && property.GetIndexParameters().Length == 0 && (config.SerializeAttributes.Any<Type>((Type t) => fsPortableReflection.HasAttribute(property, t)) || (property.CanRead && property.CanWrite && ((getMethod != null && (config.SerializeNonPublicSetProperties || setMethod != null) && (config.SerializeNonAutoProperties || fsMetaType.IsAutoProperty(property, members))) || annotationFreeValue)));
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x00079CF0 File Offset: 0x00077EF0
		private static bool CanSerializeField(fsConfig config, FieldInfo field, bool annotationFreeValue)
		{
			return !typeof(Delegate).IsAssignableFrom(field.FieldType) && !field.IsDefined(typeof(CompilerGeneratedAttribute), false) && !field.IsStatic && (config.SerializeAttributes.Any<Type>((Type t) => fsPortableReflection.HasAttribute(field, t)) || annotationFreeValue || field.IsPublic);
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x00079D80 File Offset: 0x00077F80
		public void EmitAotData(bool throwException)
		{
			fsAotCompilationManager.AotCandidateTypes.Add(this.ReflectedType);
			if (!throwException)
			{
				return;
			}
			for (int i = 0; i < this.Properties.Length; i++)
			{
				if (!this.Properties[i].IsPublic)
				{
					throw new fsMetaType.AotFailureException(this.ReflectedType.CSharpName(true) + "::" + this.Properties[i].MemberName + " is not public");
				}
				if (this.Properties[i].IsReadOnly)
				{
					throw new fsMetaType.AotFailureException(this.ReflectedType.CSharpName(true) + "::" + this.Properties[i].MemberName + " is readonly");
				}
			}
			if (!this.HasDefaultConstructor)
			{
				throw new fsMetaType.AotFailureException(this.ReflectedType.CSharpName(true) + " does not have a default constructor");
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06001764 RID: 5988 RVA: 0x00079E56 File Offset: 0x00078056
		// (set) Token: 0x06001765 RID: 5989 RVA: 0x00079E5E File Offset: 0x0007805E
		public fsMetaProperty[] Properties { get; private set; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06001766 RID: 5990 RVA: 0x00079E68 File Offset: 0x00078068
		public bool HasDefaultConstructor
		{
			get
			{
				if (this._hasDefaultConstructorCache == null)
				{
					if (this.ReflectedType.Resolve().IsArray)
					{
						this._hasDefaultConstructorCache = new bool?(true);
						this._isDefaultConstructorPublicCache = new bool?(true);
					}
					else if (this.ReflectedType.Resolve().IsValueType)
					{
						this._hasDefaultConstructorCache = new bool?(true);
						this._isDefaultConstructorPublicCache = new bool?(true);
					}
					else
					{
						ConstructorInfo declaredConstructor = this.ReflectedType.GetDeclaredConstructor(fsPortableReflection.EmptyTypes);
						this._hasDefaultConstructorCache = new bool?(declaredConstructor != null);
						if (declaredConstructor != null)
						{
							this._isDefaultConstructorPublicCache = new bool?(declaredConstructor.IsPublic);
						}
					}
				}
				return this._hasDefaultConstructorCache.Value;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06001767 RID: 5991 RVA: 0x00079F25 File Offset: 0x00078125
		public bool IsDefaultConstructorPublic
		{
			get
			{
				if (this._isDefaultConstructorPublicCache == null)
				{
					bool hasDefaultConstructor = this.HasDefaultConstructor;
				}
				return this._isDefaultConstructorPublicCache.Value;
			}
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x00079F48 File Offset: 0x00078148
		public object CreateInstance()
		{
			if (this.ReflectedType.Resolve().IsInterface || this.ReflectedType.Resolve().IsAbstract)
			{
				string text = "Cannot create an instance of an interface or abstract type for ";
				Type reflectedType = this.ReflectedType;
				throw new Exception(text + ((reflectedType != null) ? reflectedType.ToString() : null));
			}
			if (typeof(ScriptableObject).IsAssignableFrom(this.ReflectedType))
			{
				return ScriptableObject.CreateInstance(this.ReflectedType);
			}
			if (typeof(string) == this.ReflectedType)
			{
				return string.Empty;
			}
			if (!this.HasDefaultConstructor)
			{
				return FormatterServices.GetSafeUninitializedObject(this.ReflectedType);
			}
			if (this.ReflectedType.Resolve().IsArray)
			{
				return Array.CreateInstance(this.ReflectedType.GetElementType(), 0);
			}
			object obj;
			try
			{
				obj = Activator.CreateInstance(this.ReflectedType, true);
			}
			catch (MissingMethodException ex)
			{
				string text2 = "Unable to create instance of ";
				Type reflectedType2 = this.ReflectedType;
				throw new InvalidOperationException(text2 + ((reflectedType2 != null) ? reflectedType2.ToString() : null) + "; there is no default constructor", ex);
			}
			catch (TargetInvocationException ex2)
			{
				string text3 = "Constructor of ";
				Type reflectedType3 = this.ReflectedType;
				throw new InvalidOperationException(text3 + ((reflectedType3 != null) ? reflectedType3.ToString() : null) + " threw an exception when creating an instance", ex2);
			}
			catch (MemberAccessException ex3)
			{
				string text4 = "Unable to access constructor of ";
				Type reflectedType4 = this.ReflectedType;
				throw new InvalidOperationException(text4 + ((reflectedType4 != null) ? reflectedType4.ToString() : null), ex3);
			}
			return obj;
		}

		// Token: 0x0400155D RID: 5469
		private static Dictionary<fsConfig, Dictionary<Type, fsMetaType>> _configMetaTypes = new Dictionary<fsConfig, Dictionary<Type, fsMetaType>>();

		// Token: 0x0400155E RID: 5470
		public Type ReflectedType;

		// Token: 0x04001560 RID: 5472
		private bool? _hasDefaultConstructorCache;

		// Token: 0x04001561 RID: 5473
		private bool? _isDefaultConstructorPublicCache;

		// Token: 0x02000C43 RID: 3139
		public class AotFailureException : Exception
		{
			// Token: 0x06006BC2 RID: 27586 RVA: 0x002FAC87 File Offset: 0x002F8E87
			public AotFailureException(string reason)
				: base(reason)
			{
			}
		}
	}
}
