using System;
using System.Collections.Generic;
using UnityEngine;

namespace Vectrosity
{
	// Token: 0x0200049B RID: 1179
	public class VectorManager
	{
		// Token: 0x06001A4C RID: 6732 RVA: 0x0008F12E File Offset: 0x0008D32E
		public static void SetBrightnessParameters(float fadeOutDistance, float fullBrightDistance, int levels, float frequency, Color color)
		{
			VectorManager.minBrightnessDistance = fadeOutDistance * fadeOutDistance;
			VectorManager.maxBrightnessDistance = fullBrightDistance * fullBrightDistance;
			VectorManager.brightnessLevels = levels;
			VectorManager.distanceCheckFrequency = frequency;
			VectorManager.fogColor = color;
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x0008F154 File Offset: 0x0008D354
		public static float GetBrightnessValue(Vector3 pos)
		{
			if (!VectorLine.camTransformExists)
			{
				VectorLine.SetCamera3D();
			}
			return Mathf.InverseLerp(VectorManager.minBrightnessDistance, VectorManager.maxBrightnessDistance, (pos - VectorLine.camTransformPosition).sqrMagnitude);
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x0008F18F File Offset: 0x0008D38F
		public static void ObjectSetup(GameObject go, VectorLine line, Visibility visibility, Brightness brightness)
		{
			VectorManager.ObjectSetup(go, line, visibility, brightness, true);
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x0008F19C File Offset: 0x0008D39C
		public static void ObjectSetup(GameObject go, VectorLine line, Visibility visibility, Brightness brightness, bool makeBounds)
		{
			VisibilityControl visibilityControl = go.GetComponent(typeof(VisibilityControl)) as VisibilityControl;
			VisibilityControlStatic visibilityControlStatic = go.GetComponent(typeof(VisibilityControlStatic)) as VisibilityControlStatic;
			VisibilityControlAlways visibilityControlAlways = go.GetComponent(typeof(VisibilityControlAlways)) as VisibilityControlAlways;
			BrightnessControl brightnessControl = go.GetComponent(typeof(BrightnessControl)) as BrightnessControl;
			if (go.GetComponent(typeof(MeshFilter)) as MeshFilter == null)
			{
				go.AddComponent<MeshFilter>();
			}
			if (go.GetComponent(typeof(MeshRenderer)) as MeshRenderer == null)
			{
				go.AddComponent<MeshRenderer>();
			}
			if (visibility == Visibility.Dynamic)
			{
				if (visibilityControlStatic)
				{
					visibilityControlStatic.DontDestroyLine();
					global::UnityEngine.Object.Destroy(visibilityControlStatic);
					VectorManager.ResetLinePoints(visibilityControlStatic, line);
				}
				if (visibilityControlAlways)
				{
					visibilityControlAlways.DontDestroyLine();
					global::UnityEngine.Object.Destroy(visibilityControlAlways);
				}
				if (visibilityControl == null)
				{
					visibilityControl = go.AddComponent(typeof(VisibilityControl)) as VisibilityControl;
					visibilityControl.Setup(line, makeBounds);
					if (brightnessControl != null)
					{
						brightnessControl.SetUseLine(false);
					}
				}
			}
			else if (visibility == Visibility.Static)
			{
				if (visibilityControl)
				{
					visibilityControl.DontDestroyLine();
					global::UnityEngine.Object.Destroy(visibilityControl);
				}
				if (visibilityControlAlways)
				{
					visibilityControlAlways.DontDestroyLine();
					global::UnityEngine.Object.Destroy(visibilityControlAlways);
				}
				if (visibilityControlStatic == null)
				{
					visibilityControlStatic = go.AddComponent(typeof(VisibilityControlStatic)) as VisibilityControlStatic;
					visibilityControlStatic.Setup(line, makeBounds);
					if (brightnessControl != null)
					{
						brightnessControl.SetUseLine(false);
					}
				}
			}
			else if (visibility == Visibility.Always)
			{
				if (visibilityControl)
				{
					visibilityControl.DontDestroyLine();
					global::UnityEngine.Object.Destroy(visibilityControl);
				}
				if (visibilityControlStatic)
				{
					visibilityControlStatic.DontDestroyLine();
					global::UnityEngine.Object.Destroy(visibilityControlStatic);
					VectorManager.ResetLinePoints(visibilityControlStatic, line);
				}
				if (visibilityControlAlways == null)
				{
					visibilityControlAlways = go.AddComponent(typeof(VisibilityControlAlways)) as VisibilityControlAlways;
					visibilityControlAlways.Setup(line);
					if (brightnessControl != null)
					{
						brightnessControl.SetUseLine(false);
					}
				}
			}
			if (brightness == Brightness.Fog)
			{
				if (brightnessControl == null)
				{
					brightnessControl = go.AddComponent(typeof(BrightnessControl)) as BrightnessControl;
					if (visibilityControl == null && visibilityControlStatic == null && visibilityControlAlways == null)
					{
						brightnessControl.Setup(line, true);
						return;
					}
					brightnessControl.Setup(line, false);
					return;
				}
			}
			else if (brightnessControl)
			{
				global::UnityEngine.Object.Destroy(brightnessControl);
			}
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x0008F3F0 File Offset: 0x0008D5F0
		private static void ResetLinePoints(VisibilityControlStatic vcs, VectorLine line)
		{
			Matrix4x4 inverse = vcs.GetMatrix().inverse;
			for (int i = 0; i < line.points3.Count; i++)
			{
				line.points3[i] = inverse.MultiplyPoint3x4(line.points3[i]);
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001A51 RID: 6737 RVA: 0x0008F441 File Offset: 0x0008D641
		public static int arrayCount
		{
			get
			{
				return VectorManager._arrayCount;
			}
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x0008F448 File Offset: 0x0008D648
		public static void VisibilityStaticSetup(VectorLine line, out RefInt objectNum)
		{
			if (VectorManager.vectorLines == null)
			{
				VectorManager.vectorLines = new List<VectorLine>();
				VectorManager.objectNumbers = new List<RefInt>();
			}
			line.drawTransform = null;
			VectorManager.vectorLines.Add(line);
			objectNum = new RefInt(VectorManager._arrayCount++);
			VectorManager.objectNumbers.Add(objectNum);
			VectorLine.LineManagerEnable();
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x0008F4A8 File Offset: 0x0008D6A8
		public static void VisibilityStaticRemove(int objectNumber)
		{
			if (objectNumber >= VectorManager.vectorLines.Count)
			{
				Debug.LogError("VectorManager: object number exceeds array length in VisibilityStaticRemove");
				return;
			}
			for (int i = objectNumber + 1; i < VectorManager._arrayCount; i++)
			{
				VectorManager.objectNumbers[i].i--;
			}
			VectorManager.vectorLines.RemoveAt(objectNumber);
			VectorManager.objectNumbers.RemoveAt(objectNumber);
			VectorManager._arrayCount--;
			VectorLine.LineManagerDisable();
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06001A54 RID: 6740 RVA: 0x0008F51E File Offset: 0x0008D71E
		public static int arrayCount2
		{
			get
			{
				return VectorManager._arrayCount2;
			}
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x0008F528 File Offset: 0x0008D728
		public static void VisibilitySetup(Transform thisTransform, VectorLine line, out RefInt objectNum)
		{
			if (VectorManager.vectorLines2 == null)
			{
				VectorManager.vectorLines2 = new List<VectorLine>();
				VectorManager.objectNumbers2 = new List<RefInt>();
			}
			line.drawTransform = thisTransform;
			VectorManager.vectorLines2.Add(line);
			objectNum = new RefInt(VectorManager._arrayCount2++);
			VectorManager.objectNumbers2.Add(objectNum);
			VectorLine.LineManagerEnable();
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x0008F588 File Offset: 0x0008D788
		public static void VisibilityRemove(int objectNumber)
		{
			if (objectNumber >= VectorManager.vectorLines2.Count)
			{
				Debug.LogError("VectorManager: object number exceeds array length in VisibilityRemove");
				return;
			}
			for (int i = objectNumber + 1; i < VectorManager._arrayCount2; i++)
			{
				VectorManager.objectNumbers2[i].i--;
			}
			VectorManager.vectorLines2.RemoveAt(objectNumber);
			VectorManager.objectNumbers2.RemoveAt(objectNumber);
			VectorManager._arrayCount2--;
			VectorLine.LineManagerDisable();
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x0008F600 File Offset: 0x0008D800
		public static void CheckDistanceSetup(Transform thisTransform, VectorLine line, Color color, RefInt objectNum)
		{
			VectorLine.LineManagerEnable();
			if (VectorManager.vectorLines3 == null)
			{
				VectorManager.vectorLines3 = new List<VectorLine>();
				VectorManager.transforms3 = new List<Transform>();
				VectorManager.oldDistances = new List<int>();
				VectorManager.colors = new List<Color>();
				VectorManager.objectNumbers3 = new List<RefInt>();
				VectorLine.LineManagerCheckDistance();
			}
			VectorManager.transforms3.Add(thisTransform);
			VectorManager.vectorLines3.Add(line);
			VectorManager.oldDistances.Add(-1);
			VectorManager.colors.Add(color);
			objectNum.i = VectorManager._arrayCount3++;
			VectorManager.objectNumbers3.Add(objectNum);
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x0008F69C File Offset: 0x0008D89C
		public static void DistanceRemove(int objectNumber)
		{
			if (objectNumber >= VectorManager.vectorLines3.Count)
			{
				Debug.LogError("VectorManager: object number exceeds array length in DistanceRemove");
				return;
			}
			for (int i = objectNumber + 1; i < VectorManager._arrayCount3; i++)
			{
				VectorManager.objectNumbers3[i].i--;
			}
			VectorManager.transforms3.RemoveAt(objectNumber);
			VectorManager.vectorLines3.RemoveAt(objectNumber);
			VectorManager.oldDistances.RemoveAt(objectNumber);
			VectorManager.colors.RemoveAt(objectNumber);
			VectorManager.objectNumbers3.RemoveAt(objectNumber);
			VectorManager._arrayCount3--;
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x0008F730 File Offset: 0x0008D930
		public static void CheckDistance()
		{
			for (int i = 0; i < VectorManager._arrayCount3; i++)
			{
				VectorManager.SetDistanceColor(i);
			}
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x0008F753 File Offset: 0x0008D953
		public static void SetOldDistance(int objectNumber, int val)
		{
			VectorManager.oldDistances[objectNumber] = val;
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x0008F764 File Offset: 0x0008D964
		public static void SetDistanceColor(int i)
		{
			if (!VectorManager.vectorLines3[i].active)
			{
				return;
			}
			float brightnessValue = VectorManager.GetBrightnessValue(VectorManager.transforms3[i].position);
			int num = (int)(brightnessValue * (float)VectorManager.brightnessLevels);
			if (num != VectorManager.oldDistances[i])
			{
				VectorManager.vectorLines3[i].SetColor(Color.Lerp(VectorManager.fogColor, VectorManager.colors[i], brightnessValue));
			}
			VectorManager.oldDistances[i] = num;
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x0008F7E4 File Offset: 0x0008D9E4
		public static void DrawArrayLine(int i)
		{
			if (VectorManager.useDraw3D)
			{
				VectorManager.vectorLines[i].Draw3D();
				return;
			}
			VectorManager.vectorLines[i].Draw();
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x0008F80E File Offset: 0x0008DA0E
		public static void DrawArrayLine2(int i)
		{
			if (VectorManager.useDraw3D)
			{
				VectorManager.vectorLines2[i].Draw3D();
				return;
			}
			VectorManager.vectorLines2[i].Draw();
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x0008F838 File Offset: 0x0008DA38
		public static void DrawArrayLines()
		{
			if (VectorManager.useDraw3D)
			{
				for (int i = 0; i < VectorManager._arrayCount; i++)
				{
					VectorManager.vectorLines[i].Draw3D();
				}
				return;
			}
			for (int j = 0; j < VectorManager._arrayCount; j++)
			{
				VectorManager.vectorLines[j].Draw();
			}
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x0008F890 File Offset: 0x0008DA90
		public static void DrawArrayLines2()
		{
			if (VectorManager.useDraw3D)
			{
				for (int i = 0; i < VectorManager._arrayCount2; i++)
				{
					VectorManager.vectorLines2[i].Draw3D();
				}
				return;
			}
			for (int j = 0; j < VectorManager._arrayCount2; j++)
			{
				VectorManager.vectorLines2[j].Draw();
			}
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x0008F8E8 File Offset: 0x0008DAE8
		public static Bounds GetBounds(VectorLine line)
		{
			if (line.points3 == null)
			{
				Debug.LogError("VectorManager: GetBounds can only be used with a Vector3 array");
				return default(Bounds);
			}
			return VectorManager.GetBounds(line.points3);
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x0008F91C File Offset: 0x0008DB1C
		public static Bounds GetBounds(List<Vector3> points3)
		{
			Bounds bounds = default(Bounds);
			Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
			Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
			int count = points3.Count;
			for (int i = 0; i < count; i++)
			{
				if (points3[i].x < vector.x)
				{
					vector.x = points3[i].x;
				}
				else if (points3[i].x > vector2.x)
				{
					vector2.x = points3[i].x;
				}
				if (points3[i].y < vector.y)
				{
					vector.y = points3[i].y;
				}
				else if (points3[i].y > vector2.y)
				{
					vector2.y = points3[i].y;
				}
				if (points3[i].z < vector.z)
				{
					vector.z = points3[i].z;
				}
				else if (points3[i].z > vector2.z)
				{
					vector2.z = points3[i].z;
				}
			}
			bounds.min = vector;
			bounds.max = vector2;
			return bounds;
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x0008FA88 File Offset: 0x0008DC88
		private static Mesh MakeBoundsMesh(Bounds bounds)
		{
			return new Mesh
			{
				vertices = new Vector3[]
				{
					bounds.center + new Vector3(-bounds.extents.x, bounds.extents.y, bounds.extents.z),
					bounds.center + new Vector3(bounds.extents.x, bounds.extents.y, bounds.extents.z),
					bounds.center + new Vector3(-bounds.extents.x, bounds.extents.y, -bounds.extents.z),
					bounds.center + new Vector3(bounds.extents.x, bounds.extents.y, -bounds.extents.z),
					bounds.center + new Vector3(-bounds.extents.x, -bounds.extents.y, bounds.extents.z),
					bounds.center + new Vector3(bounds.extents.x, -bounds.extents.y, bounds.extents.z),
					bounds.center + new Vector3(-bounds.extents.x, -bounds.extents.y, -bounds.extents.z),
					bounds.center + new Vector3(bounds.extents.x, -bounds.extents.y, -bounds.extents.z)
				}
			};
		}

		// Token: 0x06001A63 RID: 6755 RVA: 0x0008FC94 File Offset: 0x0008DE94
		public static void SetupBoundsMesh(GameObject go, VectorLine line)
		{
			MeshFilter meshFilter = go.GetComponent<MeshFilter>();
			if (meshFilter == null)
			{
				meshFilter = go.AddComponent<MeshFilter>();
			}
			MeshRenderer meshRenderer = go.GetComponent<MeshRenderer>();
			if (meshRenderer == null)
			{
				meshRenderer = go.AddComponent<MeshRenderer>();
			}
			meshRenderer.enabled = true;
			if (VectorManager.meshTable == null)
			{
				VectorManager.meshTable = new Dictionary<string, Mesh>();
			}
			if (!VectorManager.meshTable.ContainsKey(line.name))
			{
				VectorManager.meshTable.Add(line.name, VectorManager.MakeBoundsMesh(VectorManager.GetBounds(line)));
				VectorManager.meshTable[line.name].name = line.name + " Bounds";
			}
			meshFilter.mesh = VectorManager.meshTable[line.name];
		}

		// Token: 0x04001638 RID: 5688
		public static float minBrightnessDistance = 500f;

		// Token: 0x04001639 RID: 5689
		public static float maxBrightnessDistance = 250f;

		// Token: 0x0400163A RID: 5690
		private static int brightnessLevels = 32;

		// Token: 0x0400163B RID: 5691
		public static float distanceCheckFrequency = 0.2f;

		// Token: 0x0400163C RID: 5692
		private static Color fogColor;

		// Token: 0x0400163D RID: 5693
		public static bool useDraw3D = false;

		// Token: 0x0400163E RID: 5694
		private static List<VectorLine> vectorLines;

		// Token: 0x0400163F RID: 5695
		private static List<RefInt> objectNumbers;

		// Token: 0x04001640 RID: 5696
		public static int _arrayCount = 0;

		// Token: 0x04001641 RID: 5697
		private static List<VectorLine> vectorLines2;

		// Token: 0x04001642 RID: 5698
		private static List<RefInt> objectNumbers2;

		// Token: 0x04001643 RID: 5699
		private static int _arrayCount2 = 0;

		// Token: 0x04001644 RID: 5700
		private static List<Transform> transforms3;

		// Token: 0x04001645 RID: 5701
		private static List<VectorLine> vectorLines3;

		// Token: 0x04001646 RID: 5702
		private static List<int> oldDistances;

		// Token: 0x04001647 RID: 5703
		private static List<Color> colors;

		// Token: 0x04001648 RID: 5704
		private static List<RefInt> objectNumbers3;

		// Token: 0x04001649 RID: 5705
		private static int _arrayCount3 = 0;

		// Token: 0x0400164A RID: 5706
		private static Dictionary<string, Mesh> meshTable;
	}
}
