using System.Collections.Generic;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Kirajzol egy rácsot. A helyi (x, y) koordináta az (x, y) mező középpontja.
    /// A MeshRenderer első anyaga a háttér, a második a vonalaké.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class GridView : MonoBehaviour
    {
        [SerializeField, Min(1)] private int columns = 1;
        [SerializeField, Min(1)] private int rows = 1;
        [SerializeField, Range(0.01f, 0.2f)] private float lineWidth = 0.05f;

        private const float LineOffset = -0.01f;

        private const int VerticesPerQuad = 4;

        private readonly List<Vector3> vertices = new List<Vector3>();
        private Mesh mesh;

        public int Columns => columns;
        public int Rows => rows;

        private void OnEnable()
        {
            mesh = BuildMesh();
            GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        private void OnDisable()
        {
            if (Application.isPlaying)
            {
                Destroy(mesh);
            }
            else
            {
                DestroyImmediate(mesh);
            }
        }

        private Mesh BuildMesh()
        {
            vertices.Clear();
            var background = new List<int>();
            var lines = new List<int>();

            const float left = -0.5f;
            const float bottom = -0.5f;
            float right = columns - 0.5f;
            float top = rows - 0.5f;

            AddQuad(vertices, background, left, bottom, right, top, 0f);

            // A szélső vonalak a rácson belül maradnak, így a háló mérete pontosan a rácsé.
            for (int x = 0; x <= columns; x++)
            {
                float lineLeft = Mathf.Clamp(left + x - lineWidth / 2f, left, right - lineWidth);
                AddQuad(vertices, lines, lineLeft, bottom, lineLeft + lineWidth, top, LineOffset);
            }

            // Álló jobb szél, hogy mozgó oszlopvonalaknál se legyen nyitott a rács.
            AddQuad(vertices, lines, right - lineWidth, bottom, right, top, LineOffset);

            for (int y = 0; y <= rows; y++)
            {
                float lineBottom = Mathf.Clamp(bottom + y - lineWidth / 2f, bottom, top - lineWidth);
                AddQuad(vertices, lines, left, lineBottom, right, lineBottom + lineWidth, LineOffset);
            }

            var result = new Mesh { name = name, hideFlags = HideFlags.DontSave, subMeshCount = 2 };
            result.SetVertices(vertices);
            result.SetTriangles(background, 0);
            result.SetTriangles(lines, 1);
            result.RecalculateBounds();
            return result;
        }

        /// <summary>
        /// Balra tolja a belső oszlopvonalakat, körbefordulva; a rács széle és mérete nem változik.
        /// </summary>
        /// <param name="distance">Az összes elmozdulás mezőben.</param>
        public void ScrollColumns(float distance)
        {
            const float left = -0.5f;
            float right = columns - 0.5f;
            float shift = Mathf.Repeat(distance, 1f);
            for (int x = 1; x <= columns; x++)
            {
                float lineLeft = Mathf.Clamp(left + x - shift - lineWidth / 2f, left, right - lineWidth);

                // Az első négyszög a háttér, utána az oszlopvonalak jönnek balról jobbra.
                int first = (1 + x) * VerticesPerQuad;
                SetX(first, lineLeft);
                SetX(first + 1, lineLeft);
                SetX(first + 2, lineLeft + lineWidth);
                SetX(first + 3, lineLeft + lineWidth);
            }

            mesh.SetVertices(vertices);
        }

        private void SetX(int index, float x)
        {
            Vector3 vertex = vertices[index];
            vertex.x = x;
            vertices[index] = vertex;
        }

        private static void AddQuad(
            List<Vector3> vertices, List<int> triangles,
            float left, float bottom, float right, float top, float z)
        {
            int first = vertices.Count;
            vertices.Add(new Vector3(left, bottom, z));
            vertices.Add(new Vector3(left, top, z));
            vertices.Add(new Vector3(right, top, z));
            vertices.Add(new Vector3(right, bottom, z));
            triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
    }
}
