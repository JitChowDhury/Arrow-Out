// using UnityEngine;
// using System.Collections;

// [RequireComponent(typeof(PolylineArrowRenderer))]
// public class PolylineArrowController : MonoBehaviour
// {
//     public Vector2[] points;                      // local points (cell-aligned)
//     public PolylineArrowRenderer renderer;        // assign in prefab (same object)
//     public bool autoCreateCollider = true;

//     void Awake()
//     {
//         if (renderer == null) renderer = GetComponent<PolylineArrowRenderer>();
//     }

//     // pts must be local positions (already snapped to grid centers)
//     public void Setup(Vector2[] pts)
//     {
//         points = pts;
//         renderer.SetPoints(points);

//         if (autoCreateCollider)
//             CreateEdgeCollider(points);
//     }

//     void CreateEdgeCollider(Vector2[] pts)
//     {
//         EdgeCollider2D edge = GetComponent<EdgeCollider2D>();
//         if (edge == null) edge = gameObject.AddComponent<EdgeCollider2D>();

//         // EdgeCollider2D expects Vector2[] in local space (exact match)
//         Vector2[] colliderPts = new Vector2[pts.Length];
//         for (int i = 0; i < pts.Length; i++) colliderPts[i] = pts[i];
//         edge.points = colliderPts;

//         // Slightly expand physics thickness using EdgeRadius when available
// #if UNITY_2020_1_OR_NEWER
//         edge.edgeRadius = 0.02f;
// #endif
//     }

//     void OnMouseDown()
//     {
//         if (LevelManager.Instance != null && LevelManager.Instance.GameEnded) return;
//         TryClear();
//     }

//     void TryClear()
//     {
//         if (!IsPathClear())
//         {
//             // blocked feedback can be implemented: flash, sound
//             return;
//         }
//         StartCoroutine(ClearAnimation());
//     }

//     // Placeholder: in most levels you will want to check collisions with other arrows.
//     // For now return true (arrow clears when clicked). You can replace with intersection tests later.
//     bool IsPathClear()
//     {
//         return true;
//     }

//     IEnumerator ClearAnimation()
//     {
//         if (points == null || points.Length < 2)
//         {
//             LevelManager.Instance?.OnArrowCleared();
//             Destroy(gameObject);
//             yield break;
//         }

//         Vector3 last = (Vector3)points[points.Length - 1];
//         Vector3 prev = (Vector3)points[points.Length - 2];
//         Vector3 dir = (last - prev).normalized;

//         Vector3 start = transform.position;
//         Vector3 end = transform.position + (Vector3)dir * (renderer.headSize + 1.2f); // fly out enough

//         float t = 0f;
//         float dur = 0.35f;
//         while (t < dur)
//         {
//             t += Time.deltaTime;
//             transform.position = Vector3.Lerp(start, end, t / dur);
//             transform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, t / dur);
//             yield return null;
//         }

//         Destroy(gameObject);
//         LevelManager.Instance?.OnArrowCleared();
//     }
// }
