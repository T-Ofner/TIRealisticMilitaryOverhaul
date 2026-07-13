using System;
using System.Collections.Generic;
using System.Text;

namespace FullSerializer.Internal
{
	// Token: 0x0200046F RID: 1135
	public class fsEnumConverter : fsConverter
	{
		// Token: 0x06001824 RID: 6180 RVA: 0x0007D955 File Offset: 0x0007BB55
		public override bool CanProcess(Type type)
		{
			return type.Resolve().IsEnum;
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x0007D962 File Offset: 0x0007BB62
		public override bool RequestCycleSupport(Type storageType)
		{
			return false;
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x0007D965 File Offset: 0x0007BB65
		public override bool RequestInheritanceSupport(Type storageType)
		{
			return false;
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x0007D968 File Offset: 0x0007BB68
		public override object CreateInstance(fsData data, Type storageType)
		{
			return Enum.ToObject(storageType, 0);
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x0007D978 File Offset: 0x0007BB78
		public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			if (this.Serializer.Config.SerializeEnumsAsInteger)
			{
				serialized = new fsData(Convert.ToInt64(instance));
			}
			else if (fsPortableReflection.GetAttribute<FlagsAttribute>(storageType) != null)
			{
				long num = Convert.ToInt64(instance);
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = true;
				foreach (object obj in Enum.GetValues(storageType))
				{
					long num2 = Convert.ToInt64(obj);
					if ((num & num2) != 0L)
					{
						if (!flag)
						{
							stringBuilder.Append(",");
						}
						flag = false;
						stringBuilder.Append(obj.ToString());
					}
				}
				serialized = new fsData(stringBuilder.ToString());
			}
			else
			{
				serialized = new fsData(Enum.GetName(storageType, instance));
			}
			return fsResult.Success;
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x0007DA5C File Offset: 0x0007BC5C
		public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			if (data.IsString)
			{
				string[] array = data.AsString.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
				long num = 0L;
				foreach (string text in array)
				{
					if (!fsEnumConverter.ArrayContains<string>(Enum.GetNames(storageType), text))
					{
						return fsResult.Fail("Cannot find enum name " + text + " on type " + ((storageType != null) ? storageType.ToString() : null));
					}
					long num2 = (long)Convert.ChangeType(Enum.Parse(storageType, text), typeof(long));
					num |= num2;
				}
				instance = Enum.ToObject(storageType, num);
				return fsResult.Success;
			}
			if (data.IsInt64)
			{
				int num3 = (int)data.AsInt64;
				instance = Enum.ToObject(storageType, num3);
				return fsResult.Success;
			}
			return fsResult.Fail("EnumConverter encountered an unknown JSON data type");
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x0007DB38 File Offset: 0x0007BD38
		private static bool ArrayContains<T>(T[] values, T value)
		{
			for (int i = 0; i < values.Length; i++)
			{
				if (EqualityComparer<T>.Default.Equals(values[i], value))
				{
					return true;
				}
			}
			return false;
		}
	}
}
