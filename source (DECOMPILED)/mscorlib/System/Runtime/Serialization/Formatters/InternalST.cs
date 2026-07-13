using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x020006FF RID: 1791
	[ComVisible(true)]
	[SecurityCritical]
	public sealed class InternalST
	{
		// Token: 0x06004B30 RID: 19248 RVA: 0x00002111 File Offset: 0x00000311
		private InternalST()
		{
		}

		// Token: 0x06004B31 RID: 19249 RVA: 0x00002194 File Offset: 0x00000394
		[Conditional("_LOGGING")]
		public static void InfoSoap(params object[] messages)
		{
		}

		// Token: 0x06004B32 RID: 19250 RVA: 0x0010CAE1 File Offset: 0x0010ACE1
		public static bool SoapCheckEnabled()
		{
			return BCLDebug.CheckEnabled("Soap");
		}

		// Token: 0x06004B33 RID: 19251 RVA: 0x0010CAED File Offset: 0x0010ACED
		[Conditional("SER_LOGGING")]
		public static void Soap(params object[] messages)
		{
			if (!(messages[0] is string))
			{
				messages[0] = messages[0].GetType().Name + " ";
				return;
			}
			messages[0] = messages[0] + " ";
		}

		// Token: 0x06004B34 RID: 19252 RVA: 0x00002194 File Offset: 0x00000394
		[Conditional("_DEBUG")]
		public static void SoapAssert(bool condition, string message)
		{
		}

		// Token: 0x06004B35 RID: 19253 RVA: 0x0010CB24 File Offset: 0x0010AD24
		public static void SerializationSetValue(FieldInfo fi, object target, object value)
		{
			if (fi == null)
			{
				throw new ArgumentNullException("fi");
			}
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			FormatterServices.SerializationSetValue(fi, target, value);
		}

		// Token: 0x06004B36 RID: 19254 RVA: 0x0010CB5E File Offset: 0x0010AD5E
		public static Assembly LoadAssemblyFromString(string assemblyString)
		{
			return FormatterServices.LoadAssemblyFromString(assemblyString);
		}
	}
}
