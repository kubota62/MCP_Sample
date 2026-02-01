using System.Collections.Generic;
using UnityEngine;

namespace Project.Puzzle.Domain
{
    public class PuzzleLogic
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        private PieceType[,] _grid;

        public PuzzleLogic(int width, int height)
        {
            Width = width;
            Height = height;
            _grid = new PieceType[width, height];
        }

        public void FillRandom()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    _grid[x, y] = (PieceType)Random.Range(1, 6);
                }
            }
        }

        public PieceType GetPiece(int x, int y) => _grid[x, y];

        public bool IsAdjacent(Vector2Int p1, Vector2Int p2) => (p1 - p2).sqrMagnitude == 1;

        public void Swap(Vector2Int p1, Vector2Int p2)
        {
            var temp = _grid[p1.x, p1.y];
            _grid[p1.x, p1.y] = _grid[p2.x, p2.y];
            _grid[p2.x, p2.y] = temp;
        }

        public List<Vector2Int> FindMatches()
        {
            var matches = new HashSet<Vector2Int>();
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width - 2; x++)
                {
                    var type = _grid[x, y];
                    if (type != PieceType.None && _grid[x + 1, y] == type && _grid[x + 2, y] == type)
                    {
                        matches.Add(new Vector2Int(x, y)); matches.Add(new Vector2Int(x + 1, y)); matches.Add(new Vector2Int(x + 2, y));
                    }
                }
            }
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height - 2; y++)
                {
                    var type = _grid[x, y];
                    if (type != PieceType.None && _grid[x, y + 1] == type && _grid[x, y + 2] == type)
                    {
                        matches.Add(new Vector2Int(x, y)); matches.Add(new Vector2Int(x, y + 1)); matches.Add(new Vector2Int(x, y + 2));
                    }
                }
            }
            return new List<Vector2Int>(matches);
        }

        public void RemovePieces(IEnumerable<Vector2Int> positions)
        {
            foreach (var pos in positions) _grid[pos.x, pos.y] = PieceType.None;
        }

        // 落下処理: 下が空いているピースを詰める。移動情報のリストを返す
        public List<(Vector2Int from, Vector2Int to)> ApplyGravity()
        {
            var moves = new List<(Vector2Int from, Vector2Int to)>();
            for (int x = 0; x < Width; x++)
            {
                int emptyRow = -1;
                for (int y = 0; y < Height; y++)
                {
                    if (_grid[x, y] == PieceType.None)
                    {
                        if (emptyRow == -1) emptyRow = y;
                    }
                    else if (emptyRow != -1)
                    {
                        moves.Add((new Vector2Int(x, y), new Vector2Int(x, emptyRow)));
                        _grid[x, emptyRow] = _grid[x, y];
                        _grid[x, y] = PieceType.None;
                        emptyRow++;
                    }
                }
            }
            return moves;
        }

        // 補充処理: 空いた場所に新しいピースを入れる
        public List<Vector2Int> Refill()
        {
            var news = new List<Vector2Int>();
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (_grid[x, y] == PieceType.None)
                    {
                        _grid[x, y] = (PieceType)Random.Range(1, 6);
                        news.Add(new Vector2Int(x, y));
                    }
                }
            }
            return news;
        }
    }
}
