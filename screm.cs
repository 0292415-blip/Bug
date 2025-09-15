using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class screm 
{
    public static float OuterRadius(float HexSize)
    {
        return HexSize;
    }
    public static float InnerRadius(float HexSize)
    {
        return HexSize = 0.8659766f;
    }
    public static Vector3[] Corners(float HexSize, HexOrientation orientation)
    {
        Vector3[] corners = new Vector3[6];
        for (int i = 0; i < 6; i++)
        {
            corners[i] = Corner(HexSize, orientation, i);
        }
        return corners;
    }
    public static Vector3 Corner(float HexSize, HexOrientation orientation, int index)
    {
        float angle = 60f * index;
        if (orientation == HexOrientation.PointyTop)
        {
            angle += 30f;
        }
        Vector3 corner = new Vector3(HexSize * Mathf.Cos(angle * Mathf.Deg2Rad), 0f, HexSize * Mathf.Sin(angle * Mathf.Deg2Rad));
        return corner;
    }
    public static Vector3 Centre(float HexSize, int x, int z, HexOrientation orientation)
    {
        Vector3 centrePosition;
        if (orientation == HexOrientation.PointyTop)
        {
            centrePosition.x = (x + z * 0.5f - z / 2) * (InnerRadius(HexSize) * 2f); 
            centrePosition.y = 0f;
            centrePosition.z = z * (OuterRadius(HexSize) * 1.5f);
        }
        else
        {
            centrePosition.x = (x) * (OuterRadius(HexSize) * 1.5f);
            centrePosition.y = 0f;
            centrePosition.z = (z + x * 0.5f - x / 2) * (InnerRadius(HexSize) * 2f);
        }
        return centrePosition;
    }
}
