using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000A1 RID: 161
	[DebuggerStepThrough]
	public static class InjectUtil
	{
		// Token: 0x060003A7 RID: 935 RVA: 0x00009CB2 File Offset: 0x00007EB2
		public static List<TypeValuePair> CreateArgList(IEnumerable<object> args)
		{
			Assert.That(!args.ContainsItem(null), "Cannot include null values when creating a zenject argument list because zenject has no way of deducing the type from a null value.  If you want to allow null, use the Explicit form.");
			return args.Select<object, TypeValuePair>((object x) => new TypeValuePair(x.GetType(), x)).ToList<TypeValuePair>();
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00009CF2 File Offset: 0x00007EF2
		public static TypeValuePair CreateTypePair<T>(T param)
		{
			return new TypeValuePair((param == null) ? typeof(T) : param.GetType(), param);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00009D20 File Offset: 0x00007F20
		public static List<TypeValuePair> CreateArgListExplicit<T>(T param)
		{
			return new List<TypeValuePair> { InjectUtil.CreateTypePair<T>(param) };
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00009D33 File Offset: 0x00007F33
		public static List<TypeValuePair> CreateArgListExplicit<TParam1, TParam2>(TParam1 param1, TParam2 param2)
		{
			return new List<TypeValuePair>
			{
				InjectUtil.CreateTypePair<TParam1>(param1),
				InjectUtil.CreateTypePair<TParam2>(param2)
			};
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00009D52 File Offset: 0x00007F52
		public static List<TypeValuePair> CreateArgListExplicit<TParam1, TParam2, TParam3>(TParam1 param1, TParam2 param2, TParam3 param3)
		{
			return new List<TypeValuePair>
			{
				InjectUtil.CreateTypePair<TParam1>(param1),
				InjectUtil.CreateTypePair<TParam2>(param2),
				InjectUtil.CreateTypePair<TParam3>(param3)
			};
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00009D7D File Offset: 0x00007F7D
		public static List<TypeValuePair> CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4>(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4)
		{
			return new List<TypeValuePair>
			{
				InjectUtil.CreateTypePair<TParam1>(param1),
				InjectUtil.CreateTypePair<TParam2>(param2),
				InjectUtil.CreateTypePair<TParam3>(param3),
				InjectUtil.CreateTypePair<TParam4>(param4)
			};
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00009DB4 File Offset: 0x00007FB4
		public static List<TypeValuePair> CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4, TParam5>(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4, TParam5 param5)
		{
			return new List<TypeValuePair>
			{
				InjectUtil.CreateTypePair<TParam1>(param1),
				InjectUtil.CreateTypePair<TParam2>(param2),
				InjectUtil.CreateTypePair<TParam3>(param3),
				InjectUtil.CreateTypePair<TParam4>(param4),
				InjectUtil.CreateTypePair<TParam5>(param5)
			};
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00009E04 File Offset: 0x00008004
		public static List<TypeValuePair> CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4, TParam5, TParam6>(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4, TParam5 param5, TParam6 param6)
		{
			return new List<TypeValuePair>
			{
				InjectUtil.CreateTypePair<TParam1>(param1),
				InjectUtil.CreateTypePair<TParam2>(param2),
				InjectUtil.CreateTypePair<TParam3>(param3),
				InjectUtil.CreateTypePair<TParam4>(param4),
				InjectUtil.CreateTypePair<TParam5>(param5),
				InjectUtil.CreateTypePair<TParam6>(param6)
			};
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00009E60 File Offset: 0x00008060
		public static bool PopValueWithType(List<TypeValuePair> extraArgMap, Type injectedFieldType, out object value)
		{
			TypeValuePair typeValuePair = extraArgMap.Where<TypeValuePair>((TypeValuePair x) => x.Type.DerivesFromOrEqual(injectedFieldType)).FirstOrDefault<TypeValuePair>();
			if (typeValuePair != null)
			{
				extraArgMap.RemoveWithConfirm(typeValuePair);
				value = typeValuePair.Value;
				return true;
			}
			value = injectedFieldType.GetDefaultValue();
			return false;
		}
	}
}
