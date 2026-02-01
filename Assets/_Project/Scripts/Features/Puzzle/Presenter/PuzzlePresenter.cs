using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Project.Puzzle.Domain;
using Project.Puzzle.View;
using Project.View;
using UnityEngine;
using UnityEngine.UIElements;

namespace Project.Puzzle.Presenter
{
    public class PuzzlePresenter : MonoBehaviour
    {
        private PuzzleLogic _logic;
        private PuzzleUIView _uiView;
        private GameHUD _hud;

        private Vector2Int? _selectedPos;
        private bool _isBusy;

        public async UniTask Initialize(GameHUD hud)
        {
            _hud = hud;
            var root = hud.GetComponent<UIDocument>().rootVisualElement;
            var gridRoot = root.Q<VisualElement>("puzzle-grid");

            _logic = new PuzzleLogic(7, 7);
            _logic.FillRandom();

            _uiView = new PuzzleUIView(gridRoot);
            _uiView.OnPieceClicked += HandleClick;

            RenderAll();
            await UniTask.Yield();
            _uiView.RefreshLayout();
        }

        private void RenderAll()
        {
            for (int y = 0; y < _logic.Height; y++)
            {
                for (int x = 0; x < _logic.Width; x++)
                {
                    _uiView.CreatePiece(x, y, _logic.GetPiece(x, y));
                }
            }
        }

        private void HandleClick(Vector2Int pos)
        {
            if (_isBusy) return;

            if (_selectedPos == null)
            {
                _selectedPos = pos;
                _uiView.SetSelection(pos, true);
            }
            else
            {
                var p1 = _selectedPos.Value;
                var p2 = pos;

                _uiView.SetSelection(p1, false);
                _selectedPos = null;

                if (p1 == p2) return;

                if (_logic.IsAdjacent(p1, p2))
                {
                    ProcessShift(p1, p2).Forget();
                }
            }
        }

        private async UniTaskVoid ProcessShift(Vector2Int p1, Vector2Int p2)
        {
            _isBusy = true;

            // 1. スワップ演出
            _logic.Swap(p1, p2);
            _uiView.SwapPieces(p1, p2);

            await UniTask.Delay(400); // アニメーション待ち

            // 2. マッチ判定と連鎖
            bool firstMatch = true;
            while (true)
            {
                var matches = _logic.FindMatches();
                if (!matches.Any())
                {
                    // 最初の入れ替えでマッチしなかったら戻す
                    if (firstMatch)
                    {
                        _logic.Swap(p1, p2);
                        _uiView.SwapPieces(p1, p2);
                        await UniTask.Delay(400);
                    }
                    break;
                }

                firstMatch = false;

                // 消去演出
                _logic.RemovePieces(matches);
                foreach (var m in matches) _uiView.UpdatePiece(m.x, m.y, PieceType.None);
                _hud.UpdateScore(matches.Count * 100);
                await UniTask.Delay(350);

                // 落下演出
                var moves = _logic.ApplyGravity();
                foreach (var move in moves) _uiView.MovePiece(move.from.x, move.from.y, move.to.x, move.to.y);
                await UniTask.Delay(400);

                // 補充演出
                var news = _logic.Refill();
                foreach (var n in news) _uiView.UpdatePiece(n.x, n.y, _logic.GetPiece(n.x, n.y));
                await UniTask.Delay(450);
            }

            _isBusy = false;
        }
    }
}
