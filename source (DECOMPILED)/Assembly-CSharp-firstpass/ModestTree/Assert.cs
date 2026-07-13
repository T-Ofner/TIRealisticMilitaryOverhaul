using System;
using System.Collections.Generic;
using System.Linq;
using Zenject;

namespace ModestTree
{
	// Token: 0x02000004 RID: 4
	public static class Assert
	{
		// Token: 0x0600000F RID: 15 RVA: 0x000022C2 File Offset: 0x000004C2
		public static void That(bool condition)
		{
			if (!condition)
			{
				throw Assert.CreateException("Assert hit!");
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000022D2 File Offset: 0x000004D2
		public static void IsNotEmpty(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				throw Assert.CreateException("Unexpected null or empty string");
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000022E7 File Offset: 0x000004E7
		public static void IsEmpty<T>(IEnumerable<T> sequence)
		{
			if (!sequence.IsEmpty<T>())
			{
				throw Assert.CreateException("Expected collection to be empty but instead found '{0}' elements", new object[] { sequence.Count<T>() });
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002310 File Offset: 0x00000510
		public static void IsType<T>(object obj)
		{
			Assert.IsType<T>(obj, "");
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000231D File Offset: 0x0000051D
		public static void IsType<T>(object obj, string message)
		{
			if (!(obj is T))
			{
				throw Assert.CreateException("Assert Hit! {0}\nWrong type found. Expected '{1}' (left) but found '{2}' (right). ", new object[]
				{
					message,
					typeof(T).Name(),
					obj.GetType().Name()
				});
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000235C File Offset: 0x0000055C
		public static void DerivesFrom<T>(Type type)
		{
			if (!type.DerivesFrom<T>())
			{
				throw Assert.CreateException("Expected type '{0}' to derive from '{1}'", new object[]
				{
					type.Name,
					typeof(T).Name
				});
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002392 File Offset: 0x00000592
		public static void DerivesFromOrEqual<T>(Type type)
		{
			if (!type.DerivesFromOrEqual<T>())
			{
				throw Assert.CreateException("Expected type '{0}' to derive from or be equal to '{1}'", new object[]
				{
					type.Name,
					typeof(T).Name
				});
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000023C8 File Offset: 0x000005C8
		public static void DerivesFrom(Type childType, Type parentType)
		{
			if (!childType.DerivesFrom(parentType))
			{
				throw Assert.CreateException("Expected type '{0}' to derive from '{1}'", new object[] { childType.Name, parentType.Name });
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000023F6 File Offset: 0x000005F6
		public static void DerivesFromOrEqual(Type childType, Type parentType)
		{
			if (!childType.DerivesFromOrEqual(parentType))
			{
				throw Assert.CreateException("Expected type '{0}' to derive from or be equal to '{1}'", new object[] { childType.Name, parentType.Name });
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002424 File Offset: 0x00000624
		public static void IsEqual(object left, object right)
		{
			Assert.IsEqual(left, right, "");
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002434 File Offset: 0x00000634
		public static void IsEqual(object left, object right, Func<string> messageGenerator)
		{
			if (!object.Equals(left, right))
			{
				left = left ?? "<NULL>";
				right = right ?? "<NULL>";
				throw Assert.CreateException("Assert Hit! {0}.  Expected '{1}' (left) but found '{2}' (right). ", new object[]
				{
					messageGenerator(),
					left,
					right
				});
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002484 File Offset: 0x00000684
		public static void IsApproximately(float left, float right, float epsilon = 1E-05f)
		{
			if (Math.Abs(left - right) >= epsilon)
			{
				throw Assert.CreateException("Assert Hit! Expected '{0}' (left) but found '{1}' (right). ", new object[] { left, right });
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000024B6 File Offset: 0x000006B6
		public static void IsEqual(object left, object right, string message)
		{
			if (!object.Equals(left, right))
			{
				left = left ?? "<NULL>";
				right = right ?? "<NULL>";
				throw Assert.CreateException("Assert Hit! {0}\nExpected '{1}' (left) but found '{2}' (right). ", new object[] { message, left, right });
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000024F6 File Offset: 0x000006F6
		public static void IsNotEqual(object left, object right)
		{
			Assert.IsNotEqual(left, right, "");
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002504 File Offset: 0x00000704
		public static void IsNotEqual(object left, object right, Func<string> messageGenerator)
		{
			if (object.Equals(left, right))
			{
				left = left ?? "<NULL>";
				right = right ?? "<NULL>";
				throw Assert.CreateException("Assert Hit! {0}.  Expected '{1}' (left) to differ from '{2}' (right). ", new object[]
				{
					messageGenerator(),
					left,
					right
				});
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002554 File Offset: 0x00000754
		public static void IsNull(object val)
		{
			if (val != null)
			{
				throw Assert.CreateException("Assert Hit! Expected null pointer but instead found '{0}'", new object[] { val });
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000256E File Offset: 0x0000076E
		public static void IsNull(object val, string message)
		{
			if (val != null)
			{
				throw Assert.CreateException("Assert Hit! {0}", new object[] { message });
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002588 File Offset: 0x00000788
		public static void IsNull(object val, string message, object p1)
		{
			if (val != null)
			{
				throw Assert.CreateException("Assert Hit! {0}", new object[] { Assert.FormatString(message, new object[] { p1 }) });
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000025BC File Offset: 0x000007BC
		public static void IsNotNull(object val)
		{
			if (val == null)
			{
				throw Assert.CreateException("Assert Hit! Found null pointer when value was expected");
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000025CC File Offset: 0x000007CC
		public static void IsNotNull(object val, string message)
		{
			if (val == null)
			{
				throw Assert.CreateException("Assert Hit! {0}", new object[] { message });
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000025E8 File Offset: 0x000007E8
		public static void IsNotNull(object val, string message, object p1)
		{
			if (val == null)
			{
				throw Assert.CreateException("Assert Hit! {0}", new object[] { Assert.FormatString(message, new object[] { p1 }) });
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000261C File Offset: 0x0000081C
		public static void IsNotNull(object val, string message, object p1, object p2)
		{
			if (val == null)
			{
				throw Assert.CreateException("Assert Hit! {0}", new object[] { Assert.FormatString(message, new object[] { p1, p2 }) });
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002654 File Offset: 0x00000854
		public static void IsNotEmpty<T>(IEnumerable<T> val, string message = "")
		{
			if (!val.Any<T>())
			{
				throw Assert.CreateException("Assert Hit! Expected empty collection but found {0} values. {1}", new object[]
				{
					val.Count<T>(),
					message
				});
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002681 File Offset: 0x00000881
		public static void IsNotEqual(object left, object right, string message)
		{
			if (object.Equals(left, right))
			{
				left = left ?? "<NULL>";
				right = right ?? "<NULL>";
				throw Assert.CreateException("Assert Hit! {0}. Unexpected value found '{1}'. ", new object[] { message, left });
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000026BD File Offset: 0x000008BD
		public static void Warn(bool condition)
		{
			if (!condition)
			{
				Log.Warn("Warning!  See call stack", Array.Empty<object>());
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000026D1 File Offset: 0x000008D1
		public static void Warn(bool condition, Func<string> messageGenerator)
		{
			if (!condition)
			{
				Log.Warn("Warning Assert hit! " + messageGenerator(), Array.Empty<object>());
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000026F0 File Offset: 0x000008F0
		public static void That(bool condition, string message)
		{
			if (!condition)
			{
				throw Assert.CreateException("Assert hit! " + message);
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002706 File Offset: 0x00000906
		public static void That(bool condition, string message, object p1)
		{
			if (!condition)
			{
				throw Assert.CreateException("Assert hit! " + Assert.FormatString(message, new object[] { p1 }));
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000272B File Offset: 0x0000092B
		public static void That(bool condition, string message, object p1, object p2)
		{
			if (!condition)
			{
				throw Assert.CreateException("Assert hit! " + Assert.FormatString(message, new object[] { p1, p2 }));
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002754 File Offset: 0x00000954
		public static void That(bool condition, string message, object p1, object p2, object p3)
		{
			if (!condition)
			{
				throw Assert.CreateException("Assert hit! " + Assert.FormatString(message, new object[] { p1, p2, p3 }));
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002782 File Offset: 0x00000982
		public static void Warn(bool condition, string message)
		{
			if (!condition)
			{
				Log.Warn("Warning Assert hit! " + message, Array.Empty<object>());
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x0000279C File Offset: 0x0000099C
		public static void Throws(Action action)
		{
			Assert.Throws<Exception>(action);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000027A4 File Offset: 0x000009A4
		public static void Throws<TException>(Action action) where TException : Exception
		{
			try
			{
				action();
			}
			catch (TException)
			{
				return;
			}
			throw Assert.CreateException("Expected to receive exception of type '{0}' but nothing was thrown", new object[] { typeof(TException).Name });
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000027F0 File Offset: 0x000009F0
		private static string FormatString(string format, params object[] parameters)
		{
			if (parameters != null && parameters.Length != 0)
			{
				object[] array = parameters;
				for (int i = 0; i < parameters.Length; i++)
				{
					if (parameters[i] == null)
					{
						array = new object[parameters.Length];
						for (int j = 0; j < parameters.Length; j++)
						{
							array[j] = parameters[j] ?? "NULL";
						}
						break;
					}
				}
				format = string.Format(format, array);
			}
			return format;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000284D File Offset: 0x00000A4D
		public static ZenjectException CreateException()
		{
			return new ZenjectException("Assert hit!");
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002859 File Offset: 0x00000A59
		public static ZenjectException CreateException(string message)
		{
			return new ZenjectException(message);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002861 File Offset: 0x00000A61
		public static ZenjectException CreateException(string message, params object[] parameters)
		{
			return new ZenjectException(Assert.FormatString(message, parameters));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000286F File Offset: 0x00000A6F
		public static ZenjectException CreateException(Exception innerException, string message, params object[] parameters)
		{
			return new ZenjectException(Assert.FormatString(message, parameters), innerException);
		}
	}
}
