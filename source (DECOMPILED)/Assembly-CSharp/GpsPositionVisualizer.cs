using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200041C RID: 1052
public class GpsPositionVisualizer : MonoBehaviour
{
	// Token: 0x060015E6 RID: 5606 RVA: 0x0006F792 File Offset: 0x0006D992
	public static void ShowPoint(float longitude, float latitude)
	{
		GpsPositionVisualizer.ShowPoint(longitude, latitude, Quaternion.identity);
	}

	// Token: 0x060015E7 RID: 5607 RVA: 0x0006F7A0 File Offset: 0x0006D9A0
	public static void ShowPoint(float longitude, float latitude, Quaternion parentRotation)
	{
		GpsPositionVisualizer.ShowPoint(longitude, latitude, parentRotation, 1f);
	}

	// Token: 0x060015E8 RID: 5608 RVA: 0x0006F7AF File Offset: 0x0006D9AF
	public static void ShowPoint(float longitude, float latitude, Quaternion parentRotation, float parentBodyRadius)
	{
		GpsPositionVisualizer.ShowPoint(longitude, latitude, parentRotation, parentBodyRadius, Vector3.zero);
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x0006F7BF File Offset: 0x0006D9BF
	public static void ShowPoint(float longitude, float latitude, Quaternion parentRotation, float parentBodyRadius, Vector3 parentBodyWorldPosition)
	{
		GpsPositionVisualizer.Longitude_POI = longitude;
		GpsPositionVisualizer.Latitude_POI = latitude;
		GpsPositionVisualizer.ParentRadius = parentBodyRadius;
		GpsPositionVisualizer.ParenRotation = parentRotation;
		GpsPositionVisualizer.ParentCenter = parentBodyWorldPosition;
		GpsPositionVisualizer.s_instance.CalculatePoints();
	}

	// Token: 0x060015EA RID: 5610 RVA: 0x0006F7EC File Offset: 0x0006D9EC
	private void CalculatePoints()
	{
		this._gridPositions.Clear();
		if (!this.ShowParentAsWireframe)
		{
			for (int i = 0; i <= this.NumberOfLongitudePoints; i++)
			{
				for (int j = 0; j <= this.NumberOfLatitudePoints; j++)
				{
					float num = (float)i / (float)this.NumberOfLongitudePoints * 360f - 180f;
					float num2 = (float)j / (float)this.NumberOfLatitudePoints * 180f - 90f;
					this._gridPositions.Add(GpsPositionVisualizer.ParenRotation * Quaternion.AngleAxis(num, -Vector3.up) * Quaternion.AngleAxis(num2, -Vector3.right) * Vector3.forward * GpsPositionVisualizer.ParentRadius + GpsPositionVisualizer.ParentCenter);
				}
			}
		}
	}

	// Token: 0x060015EB RID: 5611 RVA: 0x0006F8C3 File Offset: 0x0006DAC3
	private void OnValidate()
	{
		GpsPositionVisualizer.s_instance = this;
		this.CalculatePoints();
	}

	// Token: 0x060015EC RID: 5612 RVA: 0x0006F8D4 File Offset: 0x0006DAD4
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		if (this.ShowParentAsWireframe)
		{
			Gizmos.DrawWireSphere(GpsPositionVisualizer.ParentCenter, GpsPositionVisualizer.ParentRadius);
		}
		else
		{
			foreach (Vector3 vector in this._gridPositions)
			{
				Gizmos.DrawSphere(vector, this.SizeOfGridPoint);
			}
		}
		Vector3 vector2 = GpsPositionVisualizer.ParenRotation * Quaternion.AngleAxis(GpsPositionVisualizer.Longitude_POI, -Vector3.up) * Quaternion.AngleAxis(GpsPositionVisualizer.Latitude_POI, -Vector3.right) * Vector3.forward * GpsPositionVisualizer.ParentRadius + GpsPositionVisualizer.ParentCenter;
		Gizmos.color = Color.white;
		Gizmos.DrawSphere(vector2, this.SizeOfPoi);
	}

	// Token: 0x040013B7 RID: 5047
	private static float Longitude_POI = 0f;

	// Token: 0x040013B8 RID: 5048
	private static float Latitude_POI = 0f;

	// Token: 0x040013B9 RID: 5049
	private static float ParentRadius = 2f;

	// Token: 0x040013BA RID: 5050
	private static Vector3 ParentCenter = Vector3.zero;

	// Token: 0x040013BB RID: 5051
	private static Quaternion ParenRotation = Quaternion.identity;

	// Token: 0x040013BC RID: 5052
	private static GpsPositionVisualizer s_instance;

	// Token: 0x040013BD RID: 5053
	public bool ShowParentAsWireframe;

	// Token: 0x040013BE RID: 5054
	public float SizeOfPoi = 0.1f;

	// Token: 0x040013BF RID: 5055
	public float SizeOfGridPoint = 0.05f;

	// Token: 0x040013C0 RID: 5056
	[Range(1f, 500f)]
	public int NumberOfLongitudePoints = 15;

	// Token: 0x040013C1 RID: 5057
	[Range(1f, 500f)]
	public int NumberOfLatitudePoints = 15;

	// Token: 0x040013C2 RID: 5058
	private List<Vector3> _gridPositions = new List<Vector3>();
}
