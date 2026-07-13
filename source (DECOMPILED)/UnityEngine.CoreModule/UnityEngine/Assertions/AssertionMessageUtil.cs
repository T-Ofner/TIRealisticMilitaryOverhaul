using System;

namespace UnityEngine.Assertions
{
	// Token: 0x0200043F RID: 1087
	internal class AssertionMessageUtil
	{
		// Token: 0x06002546 RID: 9542 RVA: 0x0003E440 File Offset: 0x0003C640
		public static string GetMessage(string failureMessage)
		{
			return UnityString.Format("{0} {1}", new object[] { "Assertion failure.", failureMessage });
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x0003E470 File Offset: 0x0003C670
		public static string GetMessage(string failureMessage, string expected)
		{
			return AssertionMessageUtil.GetMessage(UnityString.Format("{0}{1}{2} {3}", new object[]
			{
				failureMessage,
				Environment.NewLine,
				"Expected:",
				expected
			}));
		}

		// Token: 0x06002548 RID: 9544 RVA: 0x0003E4B0 File Offset: 0x0003C6B0
		public static string GetEqualityMessage(object actual, object expected, bool expectEqual)
		{
			return AssertionMessageUtil.GetMessage(UnityString.Format("Values are {0}equal.", new object[] { expectEqual ? "not " : "" }), UnityString.Format("{0} {2} {1}", new object[]
			{
				actual,
				expected,
				expectEqual ? "==" : "!="
			}));
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x0003E514 File Offset: 0x0003C714
		public static string NullFailureMessage(object value, bool expectNull)
		{
			return AssertionMessageUtil.GetMessage(UnityString.Format("Value was {0}Null", new object[] { expectNull ? "not " : "" }), UnityString.Format("Value was {0}Null", new object[] { expectNull ? "" : "not " }));
		}

		// Token: 0x0600254A RID: 9546 RVA: 0x0003E570 File Offset: 0x0003C770
		public static string BooleanFailureMessage(bool expected)
		{
			return AssertionMessageUtil.GetMessage("Value was " + (!expected).ToString(), expected.ToString());
		}

		// Token: 0x04000E61 RID: 3681
		private const string k_Expected = "Expected:";

		// Token: 0x04000E62 RID: 3682
		private const string k_AssertionFailed = "Assertion failure.";
	}
}
