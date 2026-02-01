using UnityEngine;
using DG.Tweening;

namespace Project.Puzzle.View
{
    public class PieceView : MonoBehaviour
    {
        private MeshRenderer _renderer;
        private static readonly int ColorID = Shader.PropertyToID("_Color");

        public void Initialize(Color color)
        {
            _renderer = GetComponent<MeshRenderer>();
            SetColor(color);
            
            // ポップイン演出
            transform.localScale = Vector3.zero;
            transform.DOScale(Vector3.one * 0.9f, 0.4f).SetEase(Ease.OutBack);
        }

        private void SetColor(Color color)
        {
            if (_renderer != null)
            {
                var mpb = new MaterialPropertyBlock();
                _renderer.GetPropertyBlock(mpb);
                mpb.SetColor(ColorID, color);
                _renderer.SetPropertyBlock(mpb);
            }
        }

        public void MoveTo(Vector3 position)
        {
            transform.DOMove(position, 0.3f).SetEase(Ease.OutBack);
        }

        public void SetSelected(bool selected)
        {
            transform.DOScale(selected ? 1.1f : 0.9f, 0.2f);
        }

        public async void Remove()
        {
            await transform.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack).AsyncWaitForCompletion();
            Destroy(gameObject);
        }
    }
}
