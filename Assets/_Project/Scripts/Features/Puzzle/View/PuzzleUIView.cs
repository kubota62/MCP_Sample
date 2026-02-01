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
            
            // 盤面のサイズが変わったら再配置（レスポンシブ対応）
            _gridRoot.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        }

        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            RefreshLayout();
        }

        public void CreatePiece(int x, int y, PieceType type)
        {
            var piece = new VisualElement();
            piece.style.position = Position.Absolute;
            
            // 座標をuserDataに隠し持たせる（再登録不要にするため）
            piece.userData = new Vector2Int(x, y);
            
            piece.style.backgroundColor = GetColor(type);
            piece.style.borderTopLeftRadius = 12;
            piece.style.borderTopRightRadius = 12;
            piece.style.borderBottomLeftRadius = 12;
            piece.style.borderBottomRightRadius = 12;
            
            piece.style.transitionProperty = new List<StylePropertyName> { 
                "left", "top", "width", "height", "scale", "background-color", "opacity" 
            };
            piece.style.transitionDuration = new List<TimeValue> { new TimeValue(0.25f) };

            // クリックイベントは一度だけ登録
            piece.RegisterCallback<ClickEvent>(evt => {
                if (piece.userData is Vector2Int currentPos)
                {
                    OnPieceClicked?.Invoke(currentPos);
                }
            });

            _gridRoot.Add(piece);
            _pieceElements[x, y] = piece;
            
            UpdateElementTransform(piece, x, y);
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

        private void UpdateElementTransform(VisualElement el, int x, int y)
        {
            if (_currentPieceSize <= 0) _currentPieceSize = Mathf.Min(_gridRoot.resolvedStyle.width, _gridRoot.resolvedStyle.height) / 7f;
            if (_currentPieceSize <= 0) _currentPieceSize = 80f; // Fallback

            el.style.width = _currentPieceSize - 6;
            el.style.height = _currentPieceSize - 6;
            el.style.left = x * _currentPieceSize + 3;
            el.style.top = (6 - y) * _currentPieceSize + 3;
        }

        public void SetSelection(Vector2Int pos, bool selected)
        {
            var el = _pieceElements[pos.x, pos.y];
            if (el != null)
            {
                el.style.scale = selected ? new StyleScale(new Scale(new Vector3(1.15f, 1.15f, 1f))) : new StyleScale(new Scale(Vector3.one));
                el.BringToFront();
            }
        }

        public void MovePiece(int fromX, int fromY, int toX, int toY)
        {
            var el = _pieceElements[fromX, fromY];
            if (el != null)
            {
                _pieceElements[toX, toY] = el;
                _pieceElements[fromX, fromY] = null;
                el.userData = new Vector2Int(toX, toY); // 座標を更新
                UpdateElementTransform(el, toX, toY);
            }
        }

        public void UpdatePiece(int x, int y, PieceType type)
        {
            var el = _pieceElements[x, y];
            if (el == null && type != PieceType.None)
            {
                CreatePiece(x, y, type);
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
            return type switch
            {
                PieceType.Red => new Color(1f, 0.35f, 0.35f),
                PieceType.Blue => new Color(0.35f, 0.55f, 1f),
                PieceType.Green => new Color(0.35f, 0.95f, 0.45f),
                PieceType.Yellow => new Color(1f, 0.95f, 0.25f),
                PieceType.Purple => new Color(0.75f, 0.35f, 0.95f),
                _ => new Color(0, 0, 0, 0)
            };
        }
    }
}
