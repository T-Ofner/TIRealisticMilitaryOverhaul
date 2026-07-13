using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Systems
{
	// Token: 0x02000500 RID: 1280
	[NullableContext(1)]
	[Nullable(0)]
	internal static class SystemVABI
	{
		// Token: 0x06001C44 RID: 7236 RVA: 0x0005BC94 File Offset: 0x00059E94
		public static TypeClassification ClassifyAMD64(Type type, bool isReturn)
		{
			int managedSize = type.GetManagedSize();
			if (managedSize > 16)
			{
				if (managedSize > 32)
				{
					if (!isReturn)
					{
						return TypeClassification.OnStack;
					}
					return TypeClassification.ByReference;
				}
				else if (SystemVABI.SysVIsMemoryCache.GetValue(type, (Type t) => new StrongBox<bool>(SystemVABI.AnyFieldsNotFloat(t))).Value)
				{
					if (!isReturn)
					{
						return TypeClassification.OnStack;
					}
					return TypeClassification.ByReference;
				}
			}
			return TypeClassification.InRegister;
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x0005BCF4 File Offset: 0x00059EF4
		private static bool AnyFieldsNotFloat(Type type)
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			for (int i = 0; i < fields.Length; i++)
			{
				Type fieldType = fields[i].FieldType;
				if (fieldType != null && !fieldType.IsPrimitive && fieldType.IsValueType && SystemVABI.AnyFieldsNotFloat(fieldType))
				{
					return true;
				}
				TypeCode typeCode = Type.GetTypeCode(fieldType);
				if (typeCode != TypeCode.Single && typeCode != TypeCode.Double)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04001183 RID: 4483
		private static readonly ConditionalWeakTable<Type, StrongBox<bool>> SysVIsMemoryCache = new ConditionalWeakTable<Type, StrongBox<bool>>();
	}
}
