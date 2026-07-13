using System;
using System.Collections.Generic;
using System.Linq;

namespace Zenject
{
	// Token: 0x02000022 RID: 34
	public class ArgConditionCopyNonLazyBinder : ConditionCopyNonLazyBinder
	{
		// Token: 0x06000122 RID: 290 RVA: 0x00003E46 File Offset: 0x00002046
		public ArgConditionCopyNonLazyBinder(BindInfo bindInfo)
			: base(bindInfo)
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00003E4F File Offset: 0x0000204F
		public ConditionCopyNonLazyBinder WithArguments<T>(T param)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgListExplicit<T>(param);
			return this;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00003E63 File Offset: 0x00002063
		public ConditionCopyNonLazyBinder WithArguments<TParam1, TParam2>(TParam1 param1, TParam2 param2)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgListExplicit<TParam1, TParam2>(param1, param2);
			return this;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00003E78 File Offset: 0x00002078
		public ConditionCopyNonLazyBinder WithArguments<TParam1, TParam2, TParam3>(TParam1 param1, TParam2 param2, TParam3 param3)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3>(param1, param2, param3);
			return this;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00003E8E File Offset: 0x0000208E
		public ConditionCopyNonLazyBinder WithArguments<TParam1, TParam2, TParam3, TParam4>(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4>(param1, param2, param3, param4);
			return this;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00003EA6 File Offset: 0x000020A6
		public ConditionCopyNonLazyBinder WithArguments<TParam1, TParam2, TParam3, TParam4, TParam5>(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4, TParam5 param5)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4, TParam5>(param1, param2, param3, param4, param5);
			return this;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00003EC0 File Offset: 0x000020C0
		public ConditionCopyNonLazyBinder WithArguments<TParam1, TParam2, TParam3, TParam4, TParam5, TParam6>(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4, TParam5 param5, TParam6 param6)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4, TParam5, TParam6>(param1, param2, param3, param4, param5, param6);
			return this;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00003EDC File Offset: 0x000020DC
		public ConditionCopyNonLazyBinder WithArguments(object[] args)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgList(args);
			return this;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00003EF0 File Offset: 0x000020F0
		public ConditionCopyNonLazyBinder WithArgumentsExplicit(IEnumerable<TypeValuePair> extraArgs)
		{
			base.BindInfo.Arguments = extraArgs.ToList<TypeValuePair>();
			return this;
		}
	}
}
