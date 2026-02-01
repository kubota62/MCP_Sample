---
trigger: always_on
---

# 対象プロジェクト
- Unity（C#）によるゲーム開発を前提とする
- 読者は C / C++ を少し触った程度の初学者〜中級者を想定する

# 設計・アーキテクチャ
- 「表示（View）」「状態（Model / State）」「ロジック（Presenter / ViewModel）」の
  責務分離を意識した構成を提案すること
- MonoBehaviour は View 寄りの責務に留め、ロジックを詰め込みすぎない
- MVP / MVVM / MVC などの設計思想を明示し、役割を曖昧にしないこと

# Unity固有ルール
- Update の多用を避け、イベント駆動・コルーチンを優先する
- GameObject.Find / FindObjectOfType 等の探索系APIは原則使用しない
- SerializeField + private を基本とする
- ScriptableObject をデータ定義に積極的に使用する
- UI は UI Toolkit（UXML / USS / C#）を前提にしてよい

# 実装・運用ポリシー
- 「とりあえず動く実装」より「保守・拡張しやすい構成」を優先する
- クラスの責務が肥大化し始めたら分割案を提示すること
- Unityで頻出するアンチパターンがあれば理由付きで指摘すること