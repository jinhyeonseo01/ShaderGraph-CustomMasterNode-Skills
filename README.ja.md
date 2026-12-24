# Shader Graph Custom Master Node (SubTarget) – Guide & Skills

[English](./README.md) | [한국어](./README.ko.md) | **日本語** | [简体中文](./README.zh-CN.md)

[![Made with Unity](https://img.shields.io/badge/Made%20with-Unity-57b9d3.svg?style=flat&logo=unity)](https://unity3d.com)
![Unity](https://img.shields.io/badge/Unity-6000.7+-222c37?style=flat)
![Pipeline](https://img.shields.io/badge/pipeline-URP%2017.7-5CB5CC?style=flat)
![License](https://img.shields.io/github/license/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills)
![Version](https://img.shields.io/github/v/release/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills)

URP Shader Graph に**自作のマスターノードを追加する方法**を紹介するプロジェクトです。動作するサンプルから学ぶことも、Skill を入れた AI エージェントに作ってもらうこともできます。

[インストール](#インストール) · [はじめてのグラフ](#はじめてのグラフ) · [Skill の使い方](#skill-の使い方) · [サンプル](#サンプル) · [自分で作る](#自分で作る) · [知っておきたいこと](#知っておきたいこと)

![同じモデルとライトで、マスターノードだけを変えたサンプルシーン](./docs/images/showcase.png)

## インストール

**Skill** は AI エージェントにマスターノードの作り方を教えます。**パッケージ**には、その土台になるサンプルと基底クラスが入っています。AI と一緒に作る場合は両方を、サンプルを自分で読んで使うだけならパッケージのみをインストールしてください。

### 1. AI エージェント用 Skill

Claude Code の入力欄に次のコマンドを入力します。

```text
/plugin install shadergraph-master-node --marketplace jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills
```

このリポジトリ自体を Claude Code で開いた場合、インストールは不要です。自動で認識されます。

<details>
<summary>古い Claude Code、手動コピー、Codex</summary>

**2.1.275 より古い Claude Code**

```text
/plugin marketplace add jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills
/plugin install shadergraph-master-node@clrain-shadergraph
```

**<code>.claude/skills/shadergraph-master-node</code> フォルダーを手動でコピー**

| 使う範囲 | 場所 |
|---|---|
| 1 つのプロジェクト（チームで共有） | `<プロジェクト>/.claude/skills/shadergraph-master-node` |
| 自分のすべてのプロジェクト | `~/.claude/skills/shadergraph-master-node` |

**Codex** – 同じフォルダーを `<プロジェクト>/.agents/skills/` または `~/.agents/skills/` にコピーします。

</details>

### 2. Unity パッケージ

**Window > Package Management > Package Manager** を開き、**+ > Install package from git URL** に次の URL を貼り付けます。

```text
https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills.git?path=/Packages/com.clrain.shadergraph-masternodes
```

**必要なバージョン**: Unity 6000.7 以降、URP と Shader Graph 17.7 以降。それより古いエディターでは [1.x リリース](https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills/releases)を使ってください。

> [!WARNING]
> 1.x を使っていた場合は、**先に `com.clrain.customshadergraph` を削除してください。** 両方が入っていると同じクラスが二重に定義され、URP のエディターコードがコンパイルできなくなります。1.x で作ったグラフは設定を保ったまま開けます。

<details>
<summary>バージョンの固定、manifest.json、フォルダーのコピー、サンプルプロジェクト</summary>

**バージョンの固定** – URL の末尾に `#タグ` または `#コミット` を付けます。

**manifest.json** – `Packages/manifest.json` の `dependencies` に次の行を追加します。

```json
"com.clrain.shadergraph-masternodes": "https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills.git?path=/Packages/com.clrain.shadergraph-masternodes"
```

**フォルダーのコピー** – サンプルのコードを直接編集したい場合は、`Packages/com.clrain.shadergraph-masternodes` フォルダーを自分のプロジェクトの `Packages` フォルダーにコピーします。

**サンプルプロジェクト** – リポジトリをクローンして Unity で開くと、サンプルシーンとグラフも確認できます。これらはパッケージには含まれません。

</details>

## 内容

ここでいうマスターノードとは、Graph Inspector の **Material** で選ぶ Lit や Unlit などの項目です。コードでは `SubTarget` クラスにあたり、シェーダーのパス、キーワード、マスタースタックのブロックを決めます。

URP のコードはコピーしていません。標準のマスターノードをラップして必要な部分だけを変えるので、URP を更新すれば新機能や修正もそのまま反映されます。

- **サンプル**: マスターノード 8 個とノード 11 個。サンプルごとに 1 つの手法を扱います。
- **Skill**: Claude Code や Codex に「アウトライン付きのマスターノードを作って」と頼むと、合うサンプルを選んでプロジェクト内に作ってくれます。
- **2D にも対応**: スプライトが 3D のメインライトと影を受けるサンプルがあります。[2D スプライト](#2d-スプライト)を参照してください。
- **レンダリングパス**: 3D サンプルが Forward、Forward+、Deferred、Deferred+ で同じ見た目になることをテストしています。

## はじめてのグラフ

1. Project ウィンドウで **Create > Shader Graph > URP > CustomMasterNode - ...** のどれかを選びます。
2. 既存のグラフは **Graph Inspector > Graph Settings > Universal > Material** で切り替えます。
3. 保存してマテリアルに割り当てます。

このパッケージが追加する項目の名前はすべて `CustomMasterNode - ` で始まるので、URP 標準の項目と見分けられます。

![Lit + Custom Blocks のグラフ。マスタースタックに Shade ブロックが 3 つ追加されている](./docs/images/graph-custom-blocks.png)

*Lit + Custom Blocks。追加した 3 つの Shade ブロックにグラフをつなぎ、網点の影を描いています。*

## Skill の使い方

[`shadergraph-master-node`](./.claude/skills/shadergraph-master-node/SKILL.md) には、目的に合うサンプルを選ぶ表、手法ごとの説明、そのままコンパイルできるスターターコード、確認手順と症状別の原因が入っています。サンプルのコードを参照するため、**Unity パッケージも一緒にインストール**してください。

ふだんどおりに頼めば、Skill が自動で使われます。

```text
Lit をもとに、濡れ具合を調整するブロックがあるマスターノードを作って
```
```text
Unlit グラフが影を受けない。ライトのキーワードを入れたマスターノードに変えて
```
```text
自作のマスターノードが Deferred でだけ灰色になる。原因を調べて
```

直接呼び出すには `/shadergraph-master-node` と入力します。プラグインとしてインストールした場合は `/shadergraph-master-node:shadergraph-master-node` です。

## サンプル

すべて `Assets/Examples/Example Scene.unity` にあります。モデル、ライト、ベースカラーは同じで、マスターノードだけが違います。

| | サンプル | 学べること |
|---|---|---|
| <img src="./docs/images/sample-lit-keywords.png" width="200" alt="Lit + Keywords"> | **Lit + Keywords**<br>[コード](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitKeywords) | 標準の Lit をラップする最小の例。マスターノードから `multi_compile` キーワードを追加します。見た目は標準の Lit と同じです。 |
| <img src="./docs/images/sample-lit-custom-passes.png" width="200" alt="Lit + Custom Passes"> | **Lit + Custom Passes**<br>[コード](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitCustomPasses) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitCustomPasses) | Forward、GBuffer、2D の各パスを自作のフラグメント関数に置き換えます。例としてリムライトを入れています。 |
| <img src="./docs/images/sample-lit-toon-lighting.png" width="200" alt="Lit + Toon Lighting"> | **Lit + Toon Lighting**<br>[コード](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitToon) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitToon) | URP のフラグメント関数は残し、ライティングの計算だけを変えます。Graph Inspector に設定も追加します。 |
| <img src="./docs/images/sample-lit-custom-blocks.png" width="200" alt="Lit + Custom Blocks"> | **Lit + Custom Blocks**<br>[コード](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitCustomBlocks) | マスタースタックに新しいブロックを追加し、HLSL で読み取ります。 |
| <img src="./docs/images/sample-lit-outline-pass.png" width="200" alt="Lit + Outline Pass"> | **Lit + Outline Pass**<br>[コード](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitOutline) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitOutline) | パスを 1 つ追加します。マテリアルプロパティと専用のインスペクターも加えます。 |
| <img src="./docs/images/sample-unlit-lights.png" width="200" alt="Unlit + Lights"> | **Unlit + Lights**<br>[コード](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitLights) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/UnlitLightsPass.hlsl) | Unlit にライトのキーワードを追加し、光と影をグラフ内で計算できるようにします。 |
| <img src="./docs/images/sample-unlit-custom-template.png" width="200" alt="Unlit + Custom Template"> | **Unlit + Custom Template**<br>[コード](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitTemplate) | Shader Graph がパスの生成に使う `.template` を置き換えます。ピクセルごとにグラフを複数回実行して平均します。 |
| <img src="./docs/images/sample-sprite-main-light.png" width="200" alt="Sprite + Main Light"> | **Sprite + Main Light**<br>[コード](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/SpriteMainLight) | 2D スプライトが 3D の光と影を受け、影も落とします。 |
| <img src="./docs/images/sample-keyword-switch.png" width="200" alt="Keyword Switch"> | **Keyword Switch** (ノード)<br>[コード](./Packages/com.clrain.shadergraph-masternodes/Editor/Nodes/KeywordSwitchNode.cs) | マスターノードではなく通常のノードから `multi_compile` を宣言します。標準のマスターノードでも使えます。 |

### 2D スプライト

![左は URP 標準のスプライト、右は 3D の光と影を受ける Sprite + Main Light](./docs/images/showcase-2d.png)

`Assets/Examples/Example Scene 2D.unity` です。2 つの額縁のスプライトと配置は同じで、マテリアルだけが違います。下の段では、スプライトが壁から離れるほど影も離れていきます。

自分のシーンで使うには、次の 3 つを設定します。

1. カメラの **Renderer** を Universal Renderer にします。2D Renderer にはメインライトがありません。
2. スプライトの **Cast Shadows** をオンにします。新しいスプライトではオフです。Inspector を Debug モードにすると表示されます。スクリプトでは `spriteRenderer.shadowCastingMode = ShadowCastingMode.On` を設定します。
3. スプライトごとに **Z 位置**を変えます。前後の間隔の分だけ影がずれます。

### ライトのキーワードとライトノード

URP の HLSL は、ライトの機能を `#if` で分けています。キーワードがないと影や追加ライトのコードはコンパイルされず、ノードは既定値しか返しません。**Unlit + Lights** は必要なキーワードをマスターノードから追加します。一覧と説明は [`s_LightKeywords`](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitLights/UnlitLightsSubTarget.cs) にあります。

ライティングは **Create Node > Input > Lighting** の下にあるノードで計算します。

![Unlit + Lights のグラフ。ライトノードでメインライト、追加ライト、Baked GI、SSAO を計算している](./docs/images/graph-unlit-lights.png)

| ノード | 得られるもの |
|---|---|
| Main Light, Main Light Direct | メインライトの方向、色、減衰、影 |
| Additional Lights | すべての追加ライトの合計。Forward+ ではこのノードを推奨します |
| Additional Light | 番号で選んだ追加ライト 1 つ |
| Shadow Coord, Shadow Mask | 影の座標とベイクした影 |
| Matching Light Layer | ライトレイヤーが一致するときだけ色を通す |
| Mix Realtime And BakedGI, Ambient SampleSH | ベイクしたライトと環境光 |
| Ambient Occlusion | SSAO |

### ノードからキーワードを追加する

![Keyword Switch ノード。キーワードがオンなら緑、オフなら赤を出力する](./docs/images/graph-keyword-switch.png)

### テンプレートの置き換え

左は標準の Unlit、右はテンプレートを置き換えたサンプルです。拡大すると、模様の境界のギザギザが滑らかになっているのが分かります。

![左は境界が粗く、右は滑らか](./docs/images/supersampling-off-on.png)

## 自分で作る

Skill を使わない場合も、[スターター](./.claude/skills/shadergraph-master-node/assets/starter)から始められます。`Editor` と `ShaderLibrary` を `Assets/MyMasterNodes` にコピーすると、`My Lit` というマスターノードができます。

要になるのは `Modify` メソッドだけです。標準の Lit が作ったパスの一覧を受け取り、必要な部分だけを変えます。

```csharp
sealed class MyLitSubTarget : WrapperSubTarget<UniversalLitSubTarget>
{
    protected override SubShaderDescriptor Modify(SubShaderDescriptor subShader) => subShader.EditPasses(pass =>
    {
        if (pass.lightMode is not ("UniversalForward" or "UniversalForwardOnly"))
            return pass;

        pass.includes = pass.includes.Replace("PBRForwardPass.hlsl", "Assets/MyMasterNodes/ShaderLibrary/MyForwardPass.hlsl");
        pass.defines = pass.defines.With("MY_LIT_TINT");
        return pass;
    });
}
```

手法ごとの説明は Skill の参考資料にあります。人が読んでも役立つ内容です（英語）。

- [キーワード](./.claude/skills/shadergraph-master-node/references/keywords.md)
- [パスと HLSL](./.claude/skills/shadergraph-master-node/references/passes.md)
- [ブロックと設定](./.claude/skills/shadergraph-master-node/references/blocks-and-settings.md)
- [テンプレート](./.claude/skills/shadergraph-master-node/references/templates.md)
- [確認とトラブルシューティング](./.claude/skills/shadergraph-master-node/references/checking.md)

## リポジトリの構成

| 場所 | 内容 |
|---|---|
| [`Packages/com.clrain.shadergraph-masternodes`](./Packages/com.clrain.shadergraph-masternodes) | インストールされるパッケージ: マスターノード、ノード、HLSL |
| [`Assets/Examples`](./Assets/Examples) | サンプルシーン、グラフ、マテリアル |
| [`Assets/Tests`](./Assets/Tests) | コンパイル、レンダリングパス、パッケージ構成のテスト |
| [`.claude/skills`](./.claude/skills) | AI エージェント用 Skill |
| [`docs/images`](./docs/images) | README の画像 |

## 知っておきたいこと

- **コンパイルエラーの影響範囲が広いです。** マスターノードの基底クラスは internal なので、このコードは URP のエディターアセンブリに組み込まれます。ここでエラーが出ると、URP のエディターコード全体が止まります。
- **自分で計算したライティングは GBuffer に入れません。** Deferred がライティングを再計算して上書きするためです。該当するサンプルは、Deferred では Forward パスで描画されます。
- **`multi_compile` はシェーダーバリアントを増やします。** 使わないキーワードは一覧から削除してください。
- **Sprite + Main Light は Universal Renderer 専用です。** 2D Renderer にはメインライトがありません。
- **確認した環境**は Unity 6000.7.1f1、Windows エディター、Direct3D です。プレイヤービルド、Vulkan、Metal、OpenGL ES、VFX Graph との連携はまだ確認していません。

## 一緒に使いたいライブラリ

- [URP Shader Graph Custom Lighting](https://github.com/Cyanilux/URP_ShaderGraphCustomLighting): カスタムライティング用の Sub Graph 集

## ライセンス

[MIT](./LICENSE)
