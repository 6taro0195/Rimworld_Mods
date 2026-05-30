using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;

namespace JojoMod
{
    public class Vectors
    {
        public static double EuclDist(IntVec3 a, IntVec3 b)
        {
            return Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y) + (a.z - b.z) * (a.z - b.z));

        }
        public static double VectorSize(IntVec3 a)
        {
            return Math.Sqrt((a.x) * (a.x) + (a.y) * (a.y) + (a.z) * (a.z));
        }
        public static IntVec3 vecFromAngle(float angle1, float angle2, float r)
        {
            IntVec3 ret = new IntVec3(
                   (int)(r * Math.Sin(angle1) * Math.Cos(angle2)),
                   (int)(r * Math.Sin(angle1) * Math.Sin(angle2)),
                   (int)(r * Math.Cos(angle1))
                );
            return ret;
        }
        public static double vectorAngleA(IntVec3 a)
        {
            double r = VectorSize(a);
            return Math.Acos(a.z / r);
        }
        public static IntVec3 randomDirection(float r)
        {
            return vecFromAngle(UnityEngine.Random.Range(0, 360), 0, r);
        }

        public static Vector3 IntVecToVec(IntVec3 from)
        {
            return new Vector3(from.x, from.y, from.z);
        }

        public static IntVec3 VecToIntVec(Vector3 from)
        {
            return new IntVec3( (int)from.x, (int)from.y, (int)from.z);
        }

        private static Mesh CircleMesh_cache;
        public static Mesh CircleMesh
        {
            get
            {

                if (CircleMesh_cache != null)
                    return CircleMesh_cache;
                else
                {
                    //Random radius
                    double radius = 1f;

                    //List of points in the circle
                    List<Vector2> list = new List<Vector2>();
                    list.Add(new Vector2(0f, 0f));
                    for (int i = 0; i <= 360; i += 4)
                    {
                        double num = i / 180f * Math.PI;
                        //Create the point
                        list.Add(new Vector2(0f, 0f)
                        {
                            x = (float)((double)radius * Math.Cos((double)num)),
                            y = (float)((double)radius * Math.Sin((double)num))
                        });
                    }
                    //Now convert the points in V3 array
                    Vector3[] array = new Vector3[list.Count];
                    for (int j = 0; j < array.Length; j++)
                    {
                        array[j] = new Vector3(list[j].x, 0f, list[j].y);
                    }

                    //Some magic
                    Triangulator triangulator = new Triangulator(list.ToArray());
                    int[] triangles = triangulator.Triangulate();
                    //Create the mesh object
                    CircleMesh_cache = new Mesh();
                    CircleMesh_cache.vertices = array;
                    CircleMesh_cache.uv = new Vector2[list.Count];
                    CircleMesh_cache.triangles = triangles;
                    CircleMesh_cache.RecalculateNormals();
                    CircleMesh_cache.RecalculateBounds();
                    return CircleMesh_cache;
                }
            }
        }
    }
}
