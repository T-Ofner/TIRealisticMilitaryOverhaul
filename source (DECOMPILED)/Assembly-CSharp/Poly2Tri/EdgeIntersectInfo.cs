using System;

namespace Poly2Tri
{
	// Token: 0x020004CC RID: 1228
	public class EdgeIntersectInfo
	{
		// Token: 0x06001C63 RID: 7267 RVA: 0x00097F7D File Offset: 0x0009617D
		public EdgeIntersectInfo(Edge edgeOne, Edge edgeTwo, Point2D intersectionPoint)
		{
			this.EdgeOne = edgeOne;
			this.EdgeTwo = edgeTwo;
			this.IntersectionPoint = intersectionPoint;
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001C64 RID: 7268 RVA: 0x00097F9A File Offset: 0x0009619A
		// (set) Token: 0x06001C65 RID: 7269 RVA: 0x00097FA2 File Offset: 0x000961A2
		public Edge EdgeOne { get; private set; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001C66 RID: 7270 RVA: 0x00097FAB File Offset: 0x000961AB
		// (set) Token: 0x06001C67 RID: 7271 RVA: 0x00097FB3 File Offset: 0x000961B3
		public Edge EdgeTwo { get; private set; }

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001C68 RID: 7272 RVA: 0x00097FBC File Offset: 0x000961BC
		// (set) Token: 0x06001C69 RID: 7273 RVA: 0x00097FC4 File Offset: 0x000961C4
		public Point2D IntersectionPoint { get; private set; }
	}
}
