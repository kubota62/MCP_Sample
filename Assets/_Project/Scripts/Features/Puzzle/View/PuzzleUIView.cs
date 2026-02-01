using System;
using System.Collections.Generic;
using Project.Puzzle.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Project.Puzzle.View
{
    public class PuzzleUIView
    {
        private VisualElement _gridRoot;
        private VisualElement[,] _pieceElements;
        public event Action<Vector2Int> OnPieceClicked;

        private float _currentPieceSize;

        public PuzzleUIView(VisualElement gridRoot)
        {
            _gridRoot = gridRoot;
            _gridRoot.Clear();
            _pieceElements = new VisualElement[7, 7];
            
            _gridRoot.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        }

        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            RefreshLayout();
        }

        public void CreatePiece(int x, int y, PieceType type, bool spawnAbove = false)
        {
            var piece = new VisualElement();
            piece.style.position = Position.Absolute;
            piece.userData = new Vector2Int(x, y);
            
            piece.style.backgroundColor = GetColor(type);
            piece.style.borderTopLeftRadius = 15;
            piece.style.borderTopRightRadius = 15;
            piece.style.borderBottomLeftRadius = 15;
            piece.style.borderBottomRightRadius = 15;
            
            // アニメーション設定：移動に弾力を持たせる (ease-out-back 的な設定)
            piece.style.transitionProperty = new List<StylePropertyName> { 
                "left", "top", "width", "height", "scale", "background-color", "opacity" 
            };
            piece.style.transitionDuration = new List<TimeValue> { new TimeValue(0.35f) };
            piece.style.transitionTimingFunction = new List<EasingFunction> { EasingMode.EaseOutBack };

            piece.RegisterCallback<ClickEvent>(evt => {
                if (piece.userData is Vector2Int currentPos) OnPieceClicked?.Invoke(currentPos);
            });

            _gridRoot.Add(piece);
            _pieceElements[x, y] = piece;

            if (spawnAbove)
            {
                // 一旦、盤面の外（さらに上）に配置して、0秒で反映
                piece.style.transitionDuration = new List<TimeValue> { new TimeValue(0f) };
                UpdateElementTransform(piece, x, y + 2, true); // 2マス分上から
                
                // 次のフレームで本来の位置へ（これで上から降ってくる）
                piece.schedule.Execute(() => {
                    piece.style.transitionDuration = new List<TimeValue> { new TimeValue(0.4f) };
                    UpdateElementTransform(piece, x, y);
                }).StartingIn(10);
            }
            else
            {
                UpdateElementTransform(piece, x, y);
            }
        }

        public void RefreshLayout()
        {
            float minDim = Mathf.Min(_gridRoot.resolvedStyle.width, _gridRoot.resolvedStyle.height);
            if (minDim <= 0) return;
            _currentPieceSize = minDim / 7f;

            for (int y = 0; y < 7; y++)
            {
                for (int x = 0; x < 7; x++)
                {
                    var el = _pieceElements[x, y];
                    if (el != null) UpdateElementTransform(el, x, y);
                }
            }
        }

        private void UpdateElementTransform(VisualElement el, int x, int y, bool force = false)
        {
            if (_currentPieceSize <= 0) _currentPieceSize = Mathf.Min(_gridRoot.resolvedStyle.width, _gridRoot.resolvedStyle.height) / 7f;
            if (_currentPieceSize <= 0) _currentPieceSize = 80f;

            el.style.width = _currentPieceSize - 8;
            el.style.height = _currentPieceSize - 8;
            el.style.left = x * _currentPieceSize + 4;
            el.style.top = (6 - y) * _currentPieceSize + 4;
        }

        public void SetSelection(Vector2Int pos, bool selected)
        {
            var el = _pieceElements[pos.x, pos.y];
            if (el != null)
            {
                el.style.scale = selected ? new StyleScale(new Scale(new Vector3(1.15f, 1.15f, 1f))) : new StyleScale(new Scale(Vector3.one));
                el.style.borderLeftColor = Color.white; el.style.borderLeftWidth = selected ? 3 : 0;
                el.style.borderRightColor = Color.white; el.style.borderRightWidth = selected ? 3 : 0;
                el.style.borderTopColor = Color.white; el.style.borderTopWidth = selected ? 3 : 0;
                el.style.borderBottomColor = Color.white; el.style.borderBottomWidth = selected ? 3 : 0;
                el.BringToFront();
            }
        }

        public void SwapPieces(Vector2Int p1, Vector2Int p2)
        {
            var el1 = _pieceElements[p1.x, p1.y];
            var el2 = _pieceElements[p2.x, p2.y];

            if (el1 != null) { el1.userData = p2; UpdateElementTransform(el1, p2.x, p2.y); }
            if (el2 != null) { el2.userData = p1; UpdateElementTransform(el2, p1.x, p1.y); }

            _pieceElements[p1.x, p1.y] = el2;
            _pieceElements[p2.x, p2.y] = el1;
        }

        public void MovePiece(int fromX, int fromY, int toX, int toY)
        {
            var el = _pieceElements[fromX, fromY];
            if (el != null)
            {
                _pieceElements[toX, toY] = el;
                if (_pieceElements[fromX, fromY] == el) _pieceElements[fromX, fromY] = null;
                el.userData = new Vector2Int(toX, toY);
                UpdateElementTransform(el, toX, toY);
            }
        }

        public void UpdatePiece(int x, int y, PieceType type)
        {
            var el = _pieceElements[x, y];
            if (el == null && type != PieceType.None)
            {
                // 新規補充時は spawnAbove を true に
                CreatePiece(x, y, type, true);
                return;
            }

            if (el != null)
            {
                if (type == PieceType.None)
                {
                    el.style.opacity = 0;
                    el.style.scale = new StyleScale(new Scale(Vector3.zero));
                }
                else
                {
                    el.style.backgroundColor = GetColor(type);
                    el.style.opacity = 1;
                    el.style.scale = new StyleScale(new Scale(Vector3.one));
                }
            }
        }

        private Color GetColor(PieceType type)
        {
            return type switch {
                PieceType.Red => new Color(1f, 0.3f, 0.4f),
                PieceType.Blue => new Color(0.2f, 0.6f, 1f),
                PieceType.Green => new Color(0.3f, 0.9f, 0.5f),
                PieceType.Yellow => new Color(1f, 0.9f, 0.3f),
                PieceType.Purple => new Color(0.7f, 0.4f, 1f),
                _ => new Color(0, 0, 0, 0)
            };
        }
    }
}
