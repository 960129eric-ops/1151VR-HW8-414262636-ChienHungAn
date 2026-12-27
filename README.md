https://github.com/960129eric-ops/1151VR-HW8-414262636-ChienHungAn
https://youtu.be/6gsbXL2eLk4
製作流程與操作說明
專案與輸入設定
使用 Unity 6 建立 2D 跳雲專案，並在 Player Settings 將 Active Input Handling 設為 Both（重啟後生效），保留原有 Rigidbody 2D 與 Animator 元件。
以 Assets/Prefabs/Circle.prefab 作為雲朵平台預置物。
隨機生雲與終點生成（RuntimeCloudGenerator.cs）
掛在 CloudGenerator 空物件上，於 Start() 依序生成雲朵並拉開上下間距與左右交錯位置，避免重疊。
在最後一朵雲上方自動生成黃色 2D 方塊 Goal（BoxCollider2D 勾選 Is Trigger、Rigidbody 2D 設 Kinematic），並掛上 GoalTrigger.cs。
相機跟隨（CameraController.cs）
掛在 Main Camera，設定 Orthographic Size 容納左右雲朵，於 LateUpdate 以 Lerp 追蹤玩家最高高度（highestY）。
通關判定（GoalTrigger.cs）
玩家碰到 Goal 觸發通關，將 Rigidbody 2D 設為 Static 並停用移動腳本與 Animator，同時以 OnGUI 在畫面中央顯示「通關！」。
操作方法
A / D：左右移動與翻轉角色方向。
W / Space：在貼近雲朵或落地時向上跳躍。
測試流程：按 Play 自動生成雲梯與終點，一路往上跳碰觸黃色方塊即完成通關。

