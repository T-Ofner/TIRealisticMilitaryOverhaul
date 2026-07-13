using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000900 RID: 2304
	public static class Error
	{
		// Token: 0x060057E5 RID: 22501 RVA: 0x002842C4 File Offset: 0x002824C4
		public static void Log(string message, params object[] args)
		{
			Debug.LogErrorFormat(message, args);
		}

		// Token: 0x060057E6 RID: 22502 RVA: 0x002842CD File Offset: 0x002824CD
		public static void LogException(Exception e)
		{
			Error.Log("{0}: {1}", new object[]
			{
				e.GetType(),
				e.Message
			});
			Error.Log(e.StackTrace, Array.Empty<object>());
		}

		// Token: 0x060057E7 RID: 22503 RVA: 0x00284301 File Offset: 0x00282501
		public static bool Is(bool condition, string message, params object[] args)
		{
			if (condition)
			{
				Error.Log(message, args);
			}
			return condition;
		}

		// Token: 0x060057E8 RID: 22504 RVA: 0x0028430E File Offset: 0x0028250E
		public static bool Is(bool condition)
		{
			return Error.Is(condition, "Check Failed", Array.Empty<object>());
		}

		// Token: 0x060057E9 RID: 22505 RVA: 0x00284320 File Offset: 0x00282520
		public static bool IsEqual<T>(T left, T right, string message, params object[] args)
		{
			return Error.Is(left.Equals(right), message, args);
		}

		// Token: 0x060057EA RID: 22506 RVA: 0x0028433C File Offset: 0x0028253C
		public static bool IsEqual<T>(T left, T right)
		{
			return Error.Is(left.Equals(right), "Check Failed: Expected not equal [{0}] {1} == {2}", new object[]
			{
				typeof(T).Name,
				left,
				right
			});
		}

		// Token: 0x060057EB RID: 22507 RVA: 0x00284390 File Offset: 0x00282590
		public static bool IsNotEqual<T>(T left, T right, string message, params object[] args)
		{
			return Error.Is(!left.Equals(right), message, args);
		}

		// Token: 0x060057EC RID: 22508 RVA: 0x002843B0 File Offset: 0x002825B0
		public static bool IsNotEqual<T>(T left, T right)
		{
			return Error.Is(!left.Equals(right), "Check Failed: Expected equal [{0}] {0} != {1}", new object[]
			{
				typeof(T).Name,
				left,
				right
			});
		}

		// Token: 0x060057ED RID: 22509 RVA: 0x00284407 File Offset: 0x00282607
		public static bool IsNull<T>(T obj, string message, params object[] args)
		{
			return Error.Is(obj == null, message, args);
		}

		// Token: 0x060057EE RID: 22510 RVA: 0x00284419 File Offset: 0x00282619
		public static bool IsNull<T>(T obj)
		{
			return Error.Is(obj == null, "Check Failed: {0} is null", new object[] { typeof(T).Name });
		}

		// Token: 0x060057EF RID: 22511 RVA: 0x00284446 File Offset: 0x00282646
		public static bool IsNotNull<T>(T obj, string message, params object[] args)
		{
			return Error.Is(obj != null, message, args);
		}

		// Token: 0x060057F0 RID: 22512 RVA: 0x00284458 File Offset: 0x00282658
		public static bool IsNotNull<T>(T obj)
		{
			return Error.Is(obj != null, "Check Failed: {0} is not null", new object[] { typeof(T).Name });
		}

		// Token: 0x060057F1 RID: 22513 RVA: 0x00284485 File Offset: 0x00282685
		public static bool IsNot<T>(object obj, string message, params object[] args)
		{
			return Error.Is(typeof(T) != obj.GetType(), message, args);
		}

		// Token: 0x060057F2 RID: 22514 RVA: 0x002844A3 File Offset: 0x002826A3
		public static bool IsNot<T>(object obj)
		{
			return Error.Is(typeof(T) != obj.GetType(), "Check Failed: var has type {0} instead of {1}", new object[]
			{
				typeof(T),
				obj.GetType()
			});
		}

		// Token: 0x060057F3 RID: 22515 RVA: 0x002844E0 File Offset: 0x002826E0
		public static bool IsOutOfRange(double value, double low, double high, string message, params object[] args)
		{
			return Error.Is(value < low || value > high, message, args);
		}

		// Token: 0x060057F4 RID: 22516 RVA: 0x002844F5 File Offset: 0x002826F5
		public static bool IsOutOfRange(double value, double low, double high)
		{
			return Error.Is(value < low || value > high, "Check Failed: {0} is out of range {1}..{2}", new object[] { value, low, high });
		}

		// Token: 0x060057F5 RID: 22517 RVA: 0x0028452D File Offset: 0x0028272D
		public static bool IsNotEqualCount(ICollection left, ICollection right, string message, params object[] args)
		{
			return Error.IsNotEqual<int>(left.Count, right.Count, message, args);
		}

		// Token: 0x060057F6 RID: 22518 RVA: 0x00284542 File Offset: 0x00282742
		public static bool IsNotEqualCount(ICollection left, ICollection right)
		{
			return Error.IsNotEqual<int>(left.Count, right.Count);
		}

		// Token: 0x060057F7 RID: 22519 RVA: 0x00284555 File Offset: 0x00282755
		public static bool IsEmpty<T>(T collection, string message, params object[] args) where T : ICollection
		{
			return Error.Is(collection.Count == 0, message, args);
		}

		// Token: 0x060057F8 RID: 22520 RVA: 0x0028456E File Offset: 0x0028276E
		public static bool IsEmpty<T>(T collection) where T : ICollection
		{
			return Error.Is(collection.Count == 0, "Check Failed: {0} is empty", new object[] { typeof(T).Name });
		}

		// Token: 0x060057F9 RID: 22521 RVA: 0x002845A2 File Offset: 0x002827A2
		public static bool NotContain<T>(ICollection<T> collection, T obj, string message, params object[] args)
		{
			return Error.Is(!collection.Contains(obj), message, args);
		}

		// Token: 0x060057FA RID: 22522 RVA: 0x002845B5 File Offset: 0x002827B5
		public static bool NotContain<T>(ICollection<T> collection, T obj)
		{
			return Error.Is(!collection.Contains(obj), "Check Failed: collection does not contain {0}", new object[] { obj });
		}

		// Token: 0x060057FB RID: 22523 RVA: 0x002845DC File Offset: 0x002827DC
		public static bool OnException(Action action, string message, params object[] args)
		{
			bool flag;
			try
			{
				action();
				flag = false;
			}
			catch (Exception ex)
			{
				Error.Log(message, args);
				Error.LogException(ex);
				flag = true;
			}
			return flag;
		}

		// Token: 0x060057FC RID: 22524 RVA: 0x00284614 File Offset: 0x00282814
		public static bool OnException(Action action)
		{
			bool flag;
			try
			{
				action();
				flag = false;
			}
			catch (Exception ex)
			{
				Error.LogException(ex);
				flag = true;
			}
			return flag;
		}

		// Token: 0x060057FD RID: 22525 RVA: 0x00284648 File Offset: 0x00282848
		public static bool IsInvalid(object obj)
		{
			return obj is IValidatable && Error.IsInvalid((IValidatable)obj);
		}

		// Token: 0x060057FE RID: 22526 RVA: 0x0028465F File Offset: 0x0028285F
		public static bool IsInvalid(IValidatable obj)
		{
			return Error.Is(!obj.Valid());
		}

		// Token: 0x060057FF RID: 22527 RVA: 0x0028466F File Offset: 0x0028286F
		public static bool IsInvalidGameState<T>(T state) where T : TIGameState
		{
			return Error.IsNull<T>(state) || Error.IsNot<T>(state) || Error.IsInvalid(state);
		}

		// Token: 0x06005800 RID: 22528 RVA: 0x00284693 File Offset: 0x00282893
		public static bool IsDirectoryMissing(string path, string message, params object[] args)
		{
			return Error.Is(!Directory.Exists(path), message, args);
		}

		// Token: 0x06005801 RID: 22529 RVA: 0x002846A5 File Offset: 0x002828A5
		public static bool IsDirectoryMissing(string path)
		{
			return Error.Is(!Directory.Exists(path), "Check Failed: {0} not found", new object[] { path });
		}

		// Token: 0x06005802 RID: 22530 RVA: 0x002846C4 File Offset: 0x002828C4
		public static bool IsFileMissing(string path, string message, params object[] args)
		{
			return Error.Is(!File.Exists(path), message, args);
		}

		// Token: 0x06005803 RID: 22531 RVA: 0x002846D6 File Offset: 0x002828D6
		public static bool IsFileMissing(string path)
		{
			return Error.Is(!File.Exists(path), "Check Failed: {0} not found", new object[] { path });
		}

		// Token: 0x04003FB5 RID: 16309
		private const string failedMessage = "Check Failed";

		// Token: 0x04003FB6 RID: 16310
		private const string typeMessage = "Check Failed: var has type {0}";

		// Token: 0x04003FB7 RID: 16311
		private const string notTypeMessage = "Check Failed: var has type {0} instead of {1}";

		// Token: 0x04003FB8 RID: 16312
		private const string nullMessage = "Check Failed: {0} is null";

		// Token: 0x04003FB9 RID: 16313
		private const string notNullMessage = "Check Failed: {0} is not null";

		// Token: 0x04003FBA RID: 16314
		private const string equalMessage = "Check Failed: Expected not equal [{0}] {1} == {2}";

		// Token: 0x04003FBB RID: 16315
		private const string notEqualMessage = "Check Failed: Expected equal [{0}] {0} != {1}";

		// Token: 0x04003FBC RID: 16316
		private const string emptyCollectionMessage = "Check Failed: {0} is empty";

		// Token: 0x04003FBD RID: 16317
		private const string notContainsMessage = "Check Failed: collection does not contain {0}";

		// Token: 0x04003FBE RID: 16318
		private const string outOfRangeMessage = "Check Failed: {0} is out of range {1}..{2}";

		// Token: 0x04003FBF RID: 16319
		private const string exceptionMessage = "{0}: {1}";

		// Token: 0x04003FC0 RID: 16320
		private const string notFoundMessage = "Check Failed: {0} not found";
	}
}
