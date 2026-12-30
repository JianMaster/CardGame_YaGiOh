# YaGiOh

[中文](#中文) | [日本語](#日本語)

---

## 中文

参考「游戏王」规则制作的双人卡牌对战游戏，用 Unity 开发的非官方个人项目。

重点放在规则处理上：让召唤、攻击、效果发动和连锁共用一套清晰的流程，并且方便增加新卡。卡牌以山羊（日语：ヤギ）为主题，没有使用原作素材。

| 项目 | 内容 |
|---|---|
| 开发时间 | 2026 年 8 月至今 |
| 引擎 / 语言 | Unity 6000.3.7f1（URP 2D）/ C# |
| 主要使用 | Input System、uGUI、DOTween |

### 已实现的功能

**对战流程**

- 两名玩家在同一台电脑上轮流操作，只显示当前操作方的手牌
- 抽牌、主要、战斗、结束四个阶段；先攻的第一回合不抽牌，也不进入战斗阶段
- 怪兽的通常召唤和放置（合计每回合 1 次），魔法・陷阱的放置
- 攻击表示和守备表示的战斗计算；对方场上没有怪兽时直接攻击

**效果与连锁**

- 共 20 种卡：怪兽 9 种、魔法 7 种、陷阱 4 种，其中 14 种带有效果
- 效果处理有伤害、回复、抽牌、破坏四种，并支持发动条件、代价和选择对象
- 按咒文速度判断能否连锁，后发动的效果先处理
- 每张卡的效果每回合只能发动 1 次；陷阱和速度 2 的魔法，在放置的当回合不能发动

**操作与界面**

- 支持鼠标和键盘操作
- 只列出当前合法的动作，可以选择的格子和卡牌会高亮
- 右侧信息栏显示回合、阶段、双方生命值、选中的卡牌和可用动作

### 一次操作的流程

```mermaid
flowchart LR
    A["选择卡牌"] --> B["ActionQuery<br/>列出合法动作"]
    B --> C["IPlayerAction<br/>选择目标"]
    C --> D["GameController<br/>连锁与执行"]
    D --> E["DuelAction<br/>修改状态"]
    E --> F["EventSystem<br/>发出通知"]
    F --> G["GameView<br/>更新画面"]
```

### 设计要点

**1. 每个动作是一个对象**

召唤、放置、攻击和发动都实现 [`IPlayerAction`](Assets/Scripts/GameAction/IPlayerAction.cs)，各自负责三件事：`CheckRule` 判断现在能不能做，`SelectTarget` 选择目标，`Execute` 执行。[`ActionQuery`](Assets/Scripts/ActionQuery.cs) 只返回通过检查的动作，因此界面不需要了解规则，直接显示结果就可以。

**2. 用 async/await 等待玩家选择**

选择召唤位置、攻击目标、代价、效果对象和连锁，都通过同一个 `DuelAction.Select` 完成。它用 `TaskCompletionSource` 等待玩家的输入，所以"先选择，再执行"可以按顺序写：

```csharp
public async Task SelectTarget()
{
    var targets = _curPlayer.GetAvailableZone(_card.FieldZone);
    _toZone = await DuelAction.Select(targets, true);
}
```

鼠标和键盘都向同一个选择请求提交结果。可以取消的选择，都在该动作修改游戏状态之前完成，所以取消时不需要回滚。

**3. 用部件组合出卡牌效果**

效果由发动条件、代价、对象和处理四种部件组成。只要现有部件够用，增加新卡时就不用写新的类，在 [`CardScripts`](Assets/Scripts/Effects/CardScripts.cs) 里组合即可。攻击力等数值放在 ScriptableObject 中。

```csharp
// 山崩：以对方 1 只怪兽为对象破坏，给与对方 300 伤害
["014"] = () => new Effect()
{
    SpellSpeed = 1,
    Conditions = new[]
    {
        new ConditionAction_Count(new PlayerSelector_Opponent(), new Value_Const(1), ZoneType.Monster),
    },
    CardSelector = new CardSelector_Zone(new PlayerSelector_Opponent(), new Value_Const(1), ZoneType.Monster),
    EffectActions = new List<IEffectAction>() {
        new EffectAction_Destroy(),
        new EffectAction_Damage(new PlayerSelector_Opponent(), new Value_Const(300)),
    }
},
```

**4. 用递归处理连锁**

发动效果后会询问对方是否连锁。对方连锁时，再次调用同一个 `ExecuteAction`，等它处理完才回到原来的效果。"后发动的先处理"由调用顺序自然实现，不需要另外管理连锁列表。

```csharp
async Task ExecuteAction(IPlayerAction action)
{
    if (action is Action_Activate action_Activate)
    {
        await action_Activate.Activate();   // 支付代价、选择对象
        await AskChain(action_Activate);    // 对方连锁时，在其中再次调用 ExecuteAction
    }

    await action.Execute();                 // 处理效果
}
```

**5. 分离逻辑与表现**

用 Assembly Definition 分成 `GameLogic` 和 `GameView`，只允许表现层引用逻辑层。移动卡牌、伤害、破坏等操作集中在 `internal` 的 [`DuelAction`](Assets/Scripts/DuelAction.cs)，如果表现层直接调用，编译时就会报错。

卡牌移动和操作方切换通过事件通知表现层；高亮、卡牌数量等只取决于当前状态的内容，则每帧刷新。

### 重构过程

| 时间 | 之前 | 之后 | 改善的地方 |
|---|---|---|---|
| 2026/10 | 动作类只保存数据，规则集中在 `GameRule` 的分支里 | 每个动作自己负责检查和执行 | 增加动作时，修改集中在一个类 |
| 2026/11 | 一个效果类对应一种效果 | 用小部件组合效果 | 一张卡可以有多个效果处理 |
| 2026/12 | 怪兽、魔法、陷阱分别继承 `CardBase` | 统一为 `Card`，怪兽数据作为部件持有 | 去掉几乎没有内容的子类 |
| 2026/12 | 用状态机管理选择步骤 | 改用 async/await | 每个动作自己决定要选择什么 |
| 2026/12 | 逻辑和表现在同一个程序集 | 拆成两个程序集 | 由编译器限制表现层的访问范围 |

### AI 的使用范围

架构和设计由本人决定，规则、动作、连锁、交互等核心逻辑以本人编写为主。以下部分使用了 AI：

- **卡牌数据**：卡牌的名称、数值，以及 `CardScripts` 中各张卡的效果定义
- **预制体**：预制体的初始版本，以及表现层的部分样板代码（字段绑定、文字显示、点击转发）
- **README**：本文档

### 尚未实现

- 洗牌、分出胜负后的处理、手牌上限
- 祭品召唤、特殊召唤、反转、改变表示形式
- 对召唤和攻击的连锁（目前只能连锁效果发动）
- 卡牌移动动画、中文以外的界面文字

### 运行方法

1. 用 Unity 6000.3.7f1 打开项目
2. 打开 `Assets/Scenes/SampleScene.unity` 并运行

| 操作 | 鼠标 | 键盘 |
|---|---|---|
| 选择卡牌 | 点击卡牌 | 方向键 + Enter |
| 选择动作 | 点击信息栏的按钮 | ← → + Enter |
| 选择目标 | 点击高亮的格子或卡牌 | ← → + Enter |
| 取消 | 右键 | Backspace |
| 下一阶段 | 点击信息栏的按钮 | N |

---

## 日本語

「遊戯王」のルールを参考にした、2人対戦のカードゲームです。Unity で個人開発している非公式の作品です。

特に力を入れているのはルール処理です。召喚・攻撃・効果の発動・チェーンを共通の流れで扱い、新しいカードを追加しやすい構成を目指しています。カードのテーマは「ヤギ」で、原作の素材は使用していません。

| 項目 | 内容 |
|---|---|
| 開発期間 | 2026年8月〜現在 |
| エンジン / 言語 | Unity 6000.3.7f1（URP 2D）/ C# |
| 主な使用技術 | Input System、uGUI、DOTween |

### 実装済みの機能

**対戦の流れ**

- 1台の PC で2人が交代しながら操作し、操作中のプレイヤーの手札だけを表示
- ドロー、メイン、バトル、エンドの4フェイズ。先攻の1ターン目はドローもバトルフェイズもなし
- モンスターの通常召喚とセット（合わせて1ターンに1回）、魔法・罠のセット
- 攻撃表示・守備表示の戦闘計算。相手の場にモンスターがいなければ直接攻撃

**効果とチェーン**

- カードは全20種類（モンスター9、魔法7、罠4）。そのうち14種類が効果を持つ
- 効果処理はダメージ、回復、ドロー、破壊の4種類。発動条件、コスト、対象の選択にも対応
- スペルスピードをもとにチェーンできるかを判定し、後から発動した効果を先に処理
- 各カードの効果は1ターンに1回まで。罠とスペルスピード2の魔法は、セットしたターンには発動不可

**操作と UI**

- マウスとキーボードの両方に対応
- その時点で可能な行動だけを一覧に表示し、選択できるマスやカードをハイライト
- 画面右の情報パネルに、ターン、フェイズ、両者のライフ、選択中のカード、可能な行動を表示

### 1回の操作の流れ

```mermaid
flowchart LR
    A["カードを選択"] --> B["ActionQuery<br/>可能な行動を列挙"]
    B --> C["IPlayerAction<br/>対象を選択"]
    C --> D["GameController<br/>チェーンと実行"]
    D --> E["DuelAction<br/>状態を変更"]
    E --> F["EventSystem<br/>変更を通知"]
    F --> G["GameView<br/>画面を更新"]
```

### 設計のポイント

**1. 行動を1つのオブジェクトとして扱う**

召喚、セット、攻撃、発動は、すべて [`IPlayerAction`](Assets/Scripts/GameAction/IPlayerAction.cs) を実装しています。それぞれのクラスが、実行できるかの判定（`CheckRule`）、対象の選択（`SelectTarget`）、実行（`Execute`）を担当します。[`ActionQuery`](Assets/Scripts/ActionQuery.cs) は判定を通った行動だけを返すため、UI 側はルールを知らなくても、結果をそのまま表示できます。

**2. プレイヤーの選択を async/await で待つ**

召喚先、攻撃対象、コスト、効果の対象、チェーンの選択は、すべて `DuelAction.Select` を通します。内部では `TaskCompletionSource` で入力を待っているので、「選んでから実行する」という流れを、そのままの順序で書けます。

```csharp
public async Task SelectTarget()
{
    var targets = _curPlayer.GetAvailableZone(_card.FieldZone);
    _toZone = await DuelAction.Select(targets, true);
}
```

マウスとキーボードは、同じ選択リクエストに結果を渡します。また、キャンセルできる選択は、その行動がゲームの状態を変更する前に済ませるため、キャンセル時に状態を元に戻す処理は不要です。

**3. 部品の組み合わせでカード効果を作る**

効果は、発動条件、コスト、対象、処理の4種類の部品で構成しています。既存の部品で表現できるカードなら、新しいクラスを作らず、[`CardScripts`](Assets/Scripts/Effects/CardScripts.cs) で組み合わせるだけで追加できます。攻撃力などの数値は ScriptableObject で管理しています。

```csharp
// 山崩れ：相手モンスター1体を対象として破壊し、相手に300ダメージを与える
["014"] = () => new Effect()
{
    SpellSpeed = 1,
    Conditions = new[]
    {
        new ConditionAction_Count(new PlayerSelector_Opponent(), new Value_Const(1), ZoneType.Monster),
    },
    CardSelector = new CardSelector_Zone(new PlayerSelector_Opponent(), new Value_Const(1), ZoneType.Monster),
    EffectActions = new List<IEffectAction>() {
        new EffectAction_Destroy(),
        new EffectAction_Damage(new PlayerSelector_Opponent(), new Value_Const(300)),
    }
},
```

**4. チェーンを再帰で処理する**

効果を発動すると、相手にチェーンするかどうかを確認します。チェーンした場合は同じ `ExecuteAction` をもう一度呼び出し、その処理が終わってから元の効果に戻ります。「後から発動した効果を先に処理する」というルールが呼び出しの順序で実現できるので、チェーンのリストを別に管理する必要がありません。

```csharp
async Task ExecuteAction(IPlayerAction action)
{
    if (action is Action_Activate action_Activate)
    {
        await action_Activate.Activate();   // コストの支払い、対象の選択
        await AskChain(action_Activate);    // チェーンされたら、この中で ExecuteAction を再び呼び出す
    }

    await action.Execute();                 // 効果の処理
}
```

**5. ロジックと表示を分離する**

Assembly Definition で `GameLogic` と `GameView` に分け、表示側からロジック側への参照だけを許可しています。カードの移動、ダメージ、破壊などの処理は `internal` の [`DuelAction`](Assets/Scripts/DuelAction.cs) にまとめているため、表示側から直接呼び出すとコンパイルエラーになります。

カードの移動と操作プレイヤーの切り替えは、イベントで表示側に通知します。ハイライトやカードの枚数など、現在の状態だけで決まるものは毎フレーム更新しています。

### リファクタリングの過程

| 時期 | 変更前 | 変更後 | 改善点 |
|---|---|---|---|
| 2026/10 | 行動クラスはデータのみを持ち、ルールは `GameRule` の分岐に集中 | 各行動クラスが判定と実行を担当 | 行動を追加するときの変更が1つのクラスにまとまる |
| 2026/11 | 1つの効果クラスが1種類の効果に対応 | 小さな部品を組み合わせて効果を作成 | 1枚のカードに複数の効果処理を持たせられる |
| 2026/12 | モンスター、魔法、罠がそれぞれ `CardBase` を継承 | `Card` に統一し、モンスターのデータは部品として保持 | 中身がほとんどないサブクラスを削除 |
| 2026/12 | 選択の手順をステートマシンで管理 | async/await に変更 | 何を選ぶかを各行動クラスが決められる |
| 2026/12 | ロジックと表示が同じアセンブリ | 2つのアセンブリに分割 | 表示側からのアクセス範囲をコンパイラで制限できる |

### AI の使用範囲

アーキテクチャと設計は自分で決め、ルール、行動、チェーン、入力操作などの中心となるロジックは、主に自分で実装しました。以下の部分で AI を使用しています。

- **カードデータ**：カードの名称と数値、`CardScripts` にある各カードの効果定義
- **プレハブ**：プレハブの初期版と、表示側の定型コードの一部（フィールドの紐付け、テキスト表示、クリックの受け渡し）
- **README**：この文書

### 未実装の機能

- デッキのシャッフル、勝敗が決まった後の処理、手札の枚数制限
- アドバンス召喚、特殊召喚、リバース、表示形式の変更
- 召喚や攻撃に対するチェーン（現在は効果の発動に対してのみ可能）
- カードの移動アニメーション、日本語の UI（ゲーム内の表示は現在中国語のみ）

### 実行方法

1. Unity 6000.3.7f1 でプロジェクトを開く
2. `Assets/Scenes/SampleScene.unity` を開いて再生する

| 操作 | マウス | キーボード |
|---|---|---|
| カードを選ぶ | カードをクリック | 方向キー + Enter |
| 行動を選ぶ | 情報パネルのボタンをクリック | ← → + Enter |
| 対象を選ぶ | ハイライトされたマスやカードをクリック | ← → + Enter |
| キャンセル | 右クリック | Backspace |
| 次のフェイズへ | 情報パネルのボタンをクリック | N |

---

## License

[MIT](LICENSE)（DOTween: [Demigiant license](http://dotween.demigiant.com/license.php)）
