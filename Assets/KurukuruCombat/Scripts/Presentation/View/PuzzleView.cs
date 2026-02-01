using Cysharp.Threading.Tasks;
using Project.Puzzle.Domain;
using Project.Puzzle.View;
using UnityEngine;
using R3;

namespace KurukuruCombat.Presentation.View
{
    public class PuzzleView : MonoBehaviour
    {
        private PieceView[,] _pieceViews;
        private readonly Subject<Vector2Int> _onPieceClicked = new();
        public Observable<Vector2Int> OnPieceClicked => _onPieceClicked;

        private void Update()
        {
            if (Camera.main == null) return;

            if (Input.GetMouseButtonDown(0))
            {
                var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out var hit))
                {
                    var piece = hit.collider.GetComponent<PieceView>();
                    if (piece != null)
                    {
                        // グリッド座標を特定（ワールド座標から逆算）
                        var pos = hit.collider.transform.localPosition;
                        var gridPos = new Vector2Int(Mathf.RoundToInt(pos.x), Mathf.RoundToInt(pos.y));
                        _onPieceClicked.OnNext(gridPos);
                    }
                }
            }
        }

        public void InitializeBoard(int width, int height)
        {
            _pieceViews = new PieceView[width, height];
        }

        public void CreatePiece(int x, int y, PieceType type)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = $"Piece_{x}_{y}";
            go.transform.SetParent(this.transform);
            go.transform.localPosition = new Vector3(x, y, 0);
            
            var piece = go.AddComponent<PieceView>();
            piece.Initialize(GetColorForType(type));
            _pieceViews[x, y] = piece;
        }

        public void SetSelection(Vector2Int pos, bool selected)
        {
            if (pos.x >= 0 && pos.x < _pieceViews.GetLength(0) && pos.y >= 0 && pos.y < _pieceViews.GetLength(1))
            {
                _pieceViews[pos.x, pos.y]?.SetSelected(selected);
            }
        }

        public async UniTask SwapPieces(Vector2Int p1, Vector2Int p2)
        {
            var v1 = _pieceViews[p1.x, p1.y];
            var v2 = _pieceViews[p2.x, p2.y];

            var pos1 = new Vector3(p1.x, p1.y, 0);
            var pos2 = new Vector3(p2.x, p2.y, 0);

            if (v1 != null) v1.MoveTo(pos2);
            if (v2 != null) v2.MoveTo(pos1);

            _pieceViews[p1.x, p1.y] = v2;
            _pieceViews[p2.x, p2.y] = v1;

            await UniTask.Delay(300);
        }

        public void RemovePiece(Vector2Int pos)
        {
            _pieceViews[pos.x, pos.y]?.Remove();
            _pieceViews[pos.x, pos.y] = null;
        }

        private Color GetColorForType(PieceType type)
        {
            return type switch
            {
                PieceType.Red => Color.red,
                PieceType.Blue => Color.blue,
                PieceType.Green => Color.green,
                PieceType.Yellow => Color.yellow,
                PieceType.Purple => Color.magenta,
                _ => Color.white
            };
        }
    }
}
