using UnityEngine;

namespace Project.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public int CurrentLevel { get; private set; } = 1;
        public int PlayerCoins { get; private set; } = 0;
        public int LastGameScore { get; set; } = 0;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void AddCoins(int amount)
        {
            PlayerCoins += amount;
            // 通知などをここに
        }
    }
}
