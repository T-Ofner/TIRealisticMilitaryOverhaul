using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Test
{
	// Token: 0x02000925 RID: 2341
	public class GSMSerializeTest : MonoBehaviour
	{
		// Token: 0x06005944 RID: 22852 RVA: 0x0028DA44 File Offset: 0x0028BC44
		public void ATestSelfReference()
		{
			GSMSerializeTest.SelfState selfState = GameStateManager.CreateNewGameState<GSMSerializeTest.SelfState>();
			selfState.self = selfState;
			selfState.selfID = selfState.ID;
			this.SaveAndLoad();
			GSMSerializeTest.SelfState selfState2 = GameStateManager.FindGameState<GSMSerializeTest.SelfState>(selfState.ID, false);
			this.AssertNotNull(selfState2);
			this.AssertNotEqual(selfState, selfState2);
			this.AssertEqual(selfState.ID, selfState2.ID);
			this.AssertEqual(selfState2.selfID, selfState2.ID);
			this.AssertEqual(selfState2.self, selfState2);
		}

		// Token: 0x06005945 RID: 22853 RVA: 0x0028DAC0 File Offset: 0x0028BCC0
		public void ATestOtherReference()
		{
			GSMSerializeTest.RefState refState = GameStateManager.CreateNewGameState<GSMSerializeTest.RefState>();
			GSMSerializeTest.SimpleState simpleState = GameStateManager.CreateNewGameState<GSMSerializeTest.SimpleState>();
			refState.state = simpleState;
			this.SaveAndLoad();
			GSMSerializeTest.RefState refState2 = GameStateManager.FindGameState<GSMSerializeTest.RefState>(refState.ID, false);
			GSMSerializeTest.SimpleState simpleState2 = GameStateManager.FindGameState<GSMSerializeTest.SimpleState>(simpleState.ID, false);
			this.AssertNotNull(refState2);
			this.AssertNotNull(simpleState2);
			this.AssertNotEqual(refState, refState2);
			this.AssertNotEqual(simpleState, simpleState2);
			this.AssertEqual(refState.ID, refState2.ID);
			this.AssertEqual(simpleState.ID, simpleState2.ID);
			this.AssertEqual(refState2.state, simpleState2);
		}

		// Token: 0x06005946 RID: 22854 RVA: 0x0028DB50 File Offset: 0x0028BD50
		public void ATestListReferences()
		{
			GSMSerializeTest.ListState listState = GameStateManager.CreateNewGameState<GSMSerializeTest.ListState>();
			GSMSerializeTest.SimpleState simpleState = GameStateManager.CreateNewGameState<GSMSerializeTest.SimpleState>();
			listState.states = new List<GSMSerializeTest.SimpleState>();
			listState.states.Add(simpleState);
			this.SaveAndLoad();
			GSMSerializeTest.ListState listState2 = GameStateManager.FindGameState<GSMSerializeTest.ListState>(listState.ID, false);
			GSMSerializeTest.SimpleState simpleState2 = GameStateManager.FindGameState<GSMSerializeTest.SimpleState>(simpleState.ID, false);
			this.AssertNotNull(listState2);
			this.AssertNotNull(simpleState2);
			this.AssertNotEqual(listState, listState2);
			this.AssertNotEqual(simpleState, simpleState2);
			this.AssertEqual(listState.ID, listState2.ID);
			this.AssertEqual(simpleState.ID, simpleState2.ID);
			this.AssertEqual(simpleState.ID, listState2.states[0].ID);
			this.AssertEqual(listState2.states[0], simpleState2);
		}

		// Token: 0x06005947 RID: 22855 RVA: 0x0028DC14 File Offset: 0x0028BE14
		public void TestDictReferences()
		{
			GSMSerializeTest.DictionaryState dictionaryState = GameStateManager.CreateNewGameState<GSMSerializeTest.DictionaryState>();
			GSMSerializeTest.SimpleState simpleState = GameStateManager.CreateNewGameState<GSMSerializeTest.SimpleState>();
			GSMSerializeTest.SimpleState simpleState2 = GameStateManager.CreateNewGameState<GSMSerializeTest.SimpleState>();
			dictionaryState.stateMap = new Dictionary<GSMSerializeTest.SimpleState, GSMSerializeTest.SimpleState>();
			dictionaryState.stateMap[simpleState] = simpleState2;
			this.SaveAndLoad();
			GSMSerializeTest.DictionaryState dictionaryState2 = GameStateManager.FindGameState<GSMSerializeTest.DictionaryState>(dictionaryState.ID, false);
			GSMSerializeTest.SimpleState simpleState3 = GameStateManager.FindGameState<GSMSerializeTest.SimpleState>(simpleState.ID, false);
			GSMSerializeTest.SimpleState simpleState4 = GameStateManager.FindGameState<GSMSerializeTest.SimpleState>(simpleState2.ID, false);
			this.AssertNotNull(dictionaryState2);
			this.AssertNotNull(simpleState3);
			this.AssertNotNull(simpleState4);
			this.AssertNotEqual(dictionaryState, dictionaryState2);
			this.AssertNotEqual(simpleState, simpleState3);
			this.AssertNotEqual(simpleState2, simpleState4);
			this.AssertEqual(dictionaryState.ID, dictionaryState2.ID);
			this.AssertEqual(simpleState.ID, simpleState3.ID);
			this.AssertEqual(simpleState2.ID, simpleState4.ID);
			foreach (KeyValuePair<GSMSerializeTest.SimpleState, GSMSerializeTest.SimpleState> keyValuePair in dictionaryState2.stateMap)
			{
				this.AssertEqual(simpleState.ID, keyValuePair.Key.ID);
				this.AssertEqual(simpleState2.ID, keyValuePair.Value.ID);
				this.AssertEqual(simpleState3, keyValuePair.Key);
				this.AssertEqual(simpleState4, keyValuePair.Value);
			}
		}

		// Token: 0x06005948 RID: 22856 RVA: 0x0028DD74 File Offset: 0x0028BF74
		private void SaveAndLoad()
		{
			string saveFilePath = TIUtilities.GetSaveFilePath(this.savePath);
			GameStateManager.SaveAllGameStates(saveFilePath, false);
			GameStateManager.ClearAllGameStates();
			GameStateManager.LoadAllGameStates(saveFilePath);
		}

		// Token: 0x06005949 RID: 22857 RVA: 0x0028DD94 File Offset: 0x0028BF94
		private void Report()
		{
			Debug.Log(this.testCount.ToString() + " tests: " + this.failCount.ToString() + " failed");
		}

		// Token: 0x0600594A RID: 22858 RVA: 0x0028DDC0 File Offset: 0x0028BFC0
		private void AssertNotNull(object o)
		{
			this.Assert(() => o != null, "Object is null");
		}

		// Token: 0x0600594B RID: 22859 RVA: 0x0028DDF4 File Offset: 0x0028BFF4
		private void AssertEqual(GameStateID a, GameStateID b)
		{
			Func<bool> func = () => a == b;
			string text = "Objects are not equal: ";
			GameStateID gameStateID = a;
			string text2 = gameStateID.ToString();
			string text3 = " != ";
			gameStateID = b;
			this.Assert(func, text + text2 + text3 + gameStateID.ToString());
		}

		// Token: 0x0600594C RID: 22860 RVA: 0x0028DE60 File Offset: 0x0028C060
		private void AssertEqual(object a, object b)
		{
			Func<bool> func = () => a == b;
			string text = "Objects are not equal: ";
			object a2 = a;
			string text2 = ((a2 != null) ? a2.ToString() : null);
			string text3 = " != ";
			object b2 = b;
			this.Assert(func, text + text2 + text3 + ((b2 != null) ? b2.ToString() : null));
		}

		// Token: 0x0600594D RID: 22861 RVA: 0x0028DEC8 File Offset: 0x0028C0C8
		private void AssertNotEqual(object a, object b)
		{
			Func<bool> func = () => a != b;
			string text = "Objects are equal: ";
			object a2 = a;
			string text2 = ((a2 != null) ? a2.ToString() : null);
			string text3 = " == ";
			object b2 = b;
			this.Assert(func, text + text2 + text3 + ((b2 != null) ? b2.ToString() : null));
		}

		// Token: 0x0600594E RID: 22862 RVA: 0x0028DF30 File Offset: 0x0028C130
		private void Assert(Func<bool> f, string failMessage = "Assertion Failed")
		{
			this.testCount++;
			bool flag;
			try
			{
				flag = f();
			}
			catch (Exception)
			{
				flag = false;
			}
			if (!flag)
			{
				Debug.LogError(failMessage);
				this.failCount++;
				return;
			}
		}

		// Token: 0x0600594F RID: 22863 RVA: 0x0028DF84 File Offset: 0x0028C184
		private void Awake()
		{
			this.tests = new List<MethodInfo>();
			foreach (MethodInfo methodInfo in base.GetType().GetMethods())
			{
				if (methodInfo.Name.StartsWith("Test"))
				{
					this.tests.Add(methodInfo);
				}
			}
			Debug.Log("Loaded " + this.tests.Count.ToString() + " tests");
			Debug.Log("Press F1 to run tests");
		}

		// Token: 0x06005950 RID: 22864 RVA: 0x0028E00C File Offset: 0x0028C20C
		private void Update()
		{
			if (Input.GetKeyUp(KeyCode.F1))
			{
				foreach (MethodInfo methodInfo in this.tests)
				{
					try
					{
						GameStateManager.ClearAllGameStates();
						methodInfo.Invoke(this, null);
					}
					catch (Exception ex)
					{
						this.testFailures++;
						throw ex;
					}
				}
				this.Report();
			}
		}

		// Token: 0x04004041 RID: 16449
		public string savePath = "F:\\test";

		// Token: 0x04004042 RID: 16450
		private List<MethodInfo> tests;

		// Token: 0x04004043 RID: 16451
		private int testCount;

		// Token: 0x04004044 RID: 16452
		private int failCount;

		// Token: 0x04004045 RID: 16453
		private int testFailures;

		// Token: 0x020011ED RID: 4589
		public class SimpleState : TIGameState
		{
			// Token: 0x040067DD RID: 26589
			public int a = 1;
		}

		// Token: 0x020011EE RID: 4590
		public class SelfState : TIGameState
		{
			// Token: 0x040067DE RID: 26590
			public GameStateID selfID;

			// Token: 0x040067DF RID: 26591
			public GSMSerializeTest.SelfState self;
		}

		// Token: 0x020011EF RID: 4591
		public class RefState : TIGameState
		{
			// Token: 0x040067E0 RID: 26592
			public GSMSerializeTest.SimpleState state;
		}

		// Token: 0x020011F0 RID: 4592
		public class ListState : TIGameState
		{
			// Token: 0x040067E1 RID: 26593
			public List<GSMSerializeTest.SimpleState> states;
		}

		// Token: 0x020011F1 RID: 4593
		public class DictionaryState : TIGameState
		{
			// Token: 0x040067E2 RID: 26594
			public Dictionary<GSMSerializeTest.SimpleState, GSMSerializeTest.SimpleState> stateMap;
		}
	}
}
