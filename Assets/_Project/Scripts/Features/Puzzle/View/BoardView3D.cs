using System;
using UnityEngine;

namespace Project.Puzzle.View
{
    public class BoardView3D : MonoBehaviour
    {
        public event Action<Vector2Int> OnPieceClicked;
        private Camera _cachedCam;

        private void Start()
        {
            _cachedCam = Camera.main;
        }

        private void Update()
        {
            if (_cachedCam == null) _cachedCam = Camera.main;
            if (_cachedCam == null) return;

            if (Input.GetMouseButtonDown(0))
            {
                var ray = _cachedCam.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out var hit))
                {
                    var pos = hit.collider.transform.localPosition;
                    var gridPos = new Vector2Int(Mathf.RoundToInt(pos.x), Mathf.RoundToInt(pos.y));
                    OnPieceClicked?.Invoke(gridPos);
                }
            }
        }

        public PieceView CreatePiece(int x, int y, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = $"Piece_{x}_{y}";
            go.transform.SetParent(transform);
            go.transform.localPosition = new Vector3(x, y, 0);
            
            var view = go.AddComponent<PieceView>();
            view.Initialize(color);
            
            // 当たり判定用（Cube生成時は既に付いているが念のため）
            var col = go.GetComponent<BoxCollider>();
            if (col == null) col = go.AddComponent<BoxCollider>();
            col.size = Vector3.one;
            
            return view;
        }
    }
}
