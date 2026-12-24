# Shader Graph Custom Master Node (SubTarget) – Guide & Skills

[![Made with Unity](https://img.shields.io/badge/Made%20with-Unity-57b9d3.svg?style=flat&logo=unity)](https://unity3d.com)
![Unity](https://img.shields.io/badge/Unity-6000.7+-222c37?style=flat)
![Pipeline](https://img.shields.io/badge/pipeline-URP%2017.7-5CB5CC?style=flat)
![License](https://img.shields.io/github/license/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight)
![Version](https://img.shields.io/github/v/release/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight)

URP Shader Graph에 **나만의 마스터 노드를 추가하는 방법**을 샘플과 AI 에이전트용 Skill로 알려주는 프로젝트입니다.

여기서 마스터 노드는 Graph Inspector의 **Material**에서 고르는 Lit, Unlit 같은 항목입니다. 코드에서는 `SubTarget` 클래스이고, 셰이더의 패스, 키워드, 마스터 스택 블록을 정합니다.

![같은 모델과 조명에 마스터 노드만 바꾼 예제 씬](./docs/images/showcase.png)

URP 코드를 복사하지 않습니다. 순정 마스터 노드를 감싸고 필요한 부분만 바꾸므로, URP가 업데이트되면 새 기능과 수정이 함께 따라옵니다.

- **샘플**: 마스터 노드 8개와 노드 11개. 샘플마다 기법 하나를 다룹니다.
- **2D도 지원**: 스프라이트가 3D 메인 라이트와 그림자를 받는 샘플이 있습니다. [2D 스프라이트](#2d-스프라이트)를 보세요.
- **Skill**: Claude Code나 Codex에 "외곽선이 있는 마스터 노드 만들어줘"라고 하면, 맞는 샘플을 골라 내 프로젝트에 만들어 줍니다.
- **렌더링 경로**: 3D 샘플은 Forward, Forward+, Deferred, Deferred+에서 같은 결과가 나오는지 테스트합니다.

<details>
  <summary><b>English</b></summary>

Samples and an AI agent skill that show **how to add your own master nodes to URP Shader Graph**. Each sample wraps a stock
master node instead of copying URP code, and changes one thing: keywords, the HLSL of a pass, the lighting model, master stack
blocks, an extra pass, or the template that Shader Graph builds the pass from. One sample gives 2D sprites the 3D main light
and its shadows.

"Master node" here means an entry of the **Material** list in the Graph Inspector, such as Lit or Unlit. In code it is a `SubTarget`.

- **Requires** Unity 6000.7 or newer with URP 17.7.
- **Install the package**: Package Manager > **+** > Install package from git URL:
  `https://github.com/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight.git?path=/Packages/com.clrain.shadergraph-masternodes`.
  Remove the 1.x package `com.clrain.customshadergraph` first.
- **Install the skill** in Claude Code:
  `/plugin install shadergraph-master-node --marketplace jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight`.
  For Codex, copy `.claude/skills/shadergraph-master-node` to `.agents/skills/` in your project.
- **Create a graph**: Assets > Create > Shader Graph > URP > `CustomMasterNode - ...`

The skill itself is written in English.

</details>

> [!NOTE]
> 2.0은 정식 출시 전입니다. 아래의 git 주소와 플러그인 설치는 이 버전이 기본 브랜치에 병합된 뒤부터 동작합니다.

## 목차

- [유니티 패키지 설치](#유니티-패키지-설치)
- [처음 써 보기](#처음-써-보기)
- [샘플](#샘플)
- [Skill 설치와 사용](#skill-설치와-사용)
- [직접 만들기](#직접-만들기)
- [저장소 구조](#저장소-구조)
- [알아둘 점](#알아둘-점)

## 유니티 패키지 설치

**필요한 버전**: Unity 6000.7 이상, URP와 Shader Graph 17.7 이상. 더 낮은 버전에서는 [1.x 릴리스](https://github.com/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight/releases)를 쓰세요.

> [!WARNING]
> 1.x를 쓰고 있었다면 `com.clrain.customshadergraph` 패키지를 **먼저 지우세요.** 둘이 함께 있으면 같은 클래스가 두 번 정의되어 URP 에디터가 컴파일되지 않습니다. 1.x로 만든 그래프는 설정을 유지한 채 열립니다.

### 방법 1. git 주소로 설치 (권장)

1. **Window > Package Management > Package Manager**를 엽니다.
2. 왼쪽 위 **+** > **Install package from git URL**을 누릅니다.
3. 아래 주소를 붙여 넣습니다.

```text
https://github.com/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight.git?path=/Packages/com.clrain.shadergraph-masternodes
```

버전을 고정하려면 주소 끝에 `#태그`나 `#커밋`을 붙입니다.

### 방법 2. manifest.json에 추가

`Packages/manifest.json`의 `dependencies`에 한 줄을 넣습니다.

```json
"com.clrain.shadergraph-masternodes": "https://github.com/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight.git?path=/Packages/com.clrain.shadergraph-masternodes"
```

### 방법 3. 폴더 복사

샘플 코드를 직접 고치고 싶다면 `Packages/com.clrain.shadergraph-masternodes` 폴더를 내 프로젝트의 `Packages` 폴더에 복사합니다.

### 방법 4. 저장소 열기

저장소를 내려받아 Unity로 열면 예제 씬과 그래프까지 볼 수 있습니다. 예제 씬은 패키지에 들어 있지 않습니다.

## 처음 써 보기

1. Project 창에서 **Create > Shader Graph > URP > CustomMasterNode - ...** 중 하나를 고릅니다.
2. 이미 있는 그래프라면 **Graph Inspector > Graph Settings > Universal > Material**에서 바꿉니다.
3. 저장하고 머티리얼에 연결합니다.

이 패키지가 추가한 항목은 이름이 모두 `CustomMasterNode - `로 시작하므로 URP 기본 항목과 구분됩니다.

![Lit + Custom Blocks 그래프. 오른쪽 마스터 스택에 Shade 블록 3개가 추가되어 있다](./docs/images/graph-custom-blocks.png)

*Lit + Custom Blocks. 마스터 스택에 추가된 Shade 블록 3개를 그래프에서 연결해 망점 그림자를 만들었습니다.*

## 샘플

`Assets/Examples/Example Scene.unity`에 모두 있습니다. 모델, 조명, 기본색이 같고 마스터 노드만 다릅니다.

| | 샘플 | 배울 수 있는 것 |
|---|---|---|
| <img src="./docs/images/sample-lit-keywords.png" width="200" alt="Lit + Keywords"> | **Lit + Keywords**<br>[코드](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitKeywords) | 순정 Lit을 감싸는 가장 작은 예제. 마스터 노드에서 `multi_compile` 키워드를 넣습니다. 화면은 순정 Lit과 같습니다. |
| <img src="./docs/images/sample-lit-custom-passes.png" width="200" alt="Lit + Custom Passes"> | **Lit + Custom Passes**<br>[코드](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitCustomPasses) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitCustomPasses) | Forward, GBuffer, 2D 패스마다 직접 쓴 프래그먼트 함수로 교체합니다. 예시로 림 라이트를 넣었습니다. |
| <img src="./docs/images/sample-lit-toon-lighting.png" width="200" alt="Lit + Toon Lighting"> | **Lit + Toon Lighting**<br>[코드](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitToon) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitToon) | URP의 프래그먼트 함수는 두고 조명 계산만 바꿉니다. Graph Inspector에 설정도 추가합니다. |
| <img src="./docs/images/sample-lit-custom-blocks.png" width="200" alt="Lit + Custom Blocks"> | **Lit + Custom Blocks**<br>[코드](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitCustomBlocks) | 마스터 스택에 새 블록을 추가하고 HLSL에서 읽습니다. |
| <img src="./docs/images/sample-lit-outline-pass.png" width="200" alt="Lit + Outline Pass"> | **Lit + Outline Pass**<br>[코드](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitOutline) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitOutline) | 패스를 하나 더 추가합니다. 머티리얼 속성과 자체 인스펙터도 넣습니다. |
| <img src="./docs/images/sample-unlit-lights.png" width="200" alt="Unlit + Lights"> | **Unlit + Lights**<br>[코드](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitLights) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/UnlitLightsPass.hlsl) | Unlit에 조명 키워드를 넣어, 조명과 그림자를 그래프에서 직접 계산합니다. |
| <img src="./docs/images/sample-unlit-custom-template.png" width="200" alt="Unlit + Custom Template"> | **Unlit + Custom Template**<br>[코드](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitTemplate) | Shader Graph가 패스를 만드는 `.template`을 교체합니다. 픽셀마다 그래프를 여러 번 실행해 평균을 냅니다. |
| <img src="./docs/images/sample-sprite-main-light.png" width="200" alt="Sprite + Main Light"> | **Sprite + Main Light**<br>[코드](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/SpriteMainLight) | 2D 스프라이트가 3D 조명과 그림자를 받고, 그림자도 드리웁니다. |
| <img src="./docs/images/sample-keyword-switch.png" width="200" alt="Keyword Switch, 꺼짐과 켜짐"> | **Keyword Switch** (노드)<br>[코드](./Packages/com.clrain.shadergraph-masternodes/Editor/Nodes/KeywordSwitchNode.cs) | 마스터 노드가 아닌 일반 노드에서 `multi_compile`을 선언합니다. 순정 마스터 노드에서도 쓸 수 있습니다. |

### 2D 스프라이트

![왼쪽은 URP 기본 스프라이트, 오른쪽은 3D 조명과 그림자를 받는 Sprite + Main Light](./docs/images/showcase-2d.png)

`Assets/Examples/Example Scene 2D.unity`입니다. 두 액자의 스프라이트와 배치는 같고 머티리얼만 다릅니다. 아래 줄은 벽에서 멀어질수록 그림자가 멀리 떨어지는 모습입니다.

내 씬에서 쓰려면 세 가지를 맞추세요.

1. 카메라의 **Renderer**를 Universal Renderer로 둡니다. 2D Renderer에는 메인 라이트가 없습니다.
2. 스프라이트의 **그림자 드리우기**를 켭니다. 새 스프라이트는 꺼져 있습니다. Inspector를 Debug 모드로 바꿔 **Cast Shadows**를 켜거나, 스크립트에서 `spriteRenderer.shadowCastingMode = ShadowCastingMode.On`을 넣습니다.
3. 스프라이트마다 **Z 위치**를 다르게 둡니다. 앞뒤 간격만큼 그림자가 떨어집니다.

### 조명 키워드와 조명 노드

URP의 HLSL은 조명 기능을 `#if`로 나눠 둡니다. 키워드가 없으면 그림자나 추가 조명 코드가 컴파일에서 빠지고, 노드는 기본값만 돌려줍니다. **Unlit + Lights**는 필요한 키워드를 마스터 노드에서 넣습니다. 목록과 설명은 [`s_LightKeywords`](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitLights/UnlitLightsSubTarget.cs)에 있습니다.

조명은 **Create Node > Input > Lighting** 아래의 노드로 계산합니다.

![Unlit + Lights 그래프. 조명 노드로 메인 라이트, 추가 조명, Baked GI, SSAO를 계산한다](./docs/images/graph-unlit-lights.png)

| 노드 | 하는 일 |
|---|---|
| Main Light, Main Light Direct | 메인 라이트의 방향, 색, 감쇠, 그림자 |
| Additional Lights | 모든 추가 조명의 합. Forward+에서는 이 노드를 권장합니다 |
| Additional Light | 번호로 고른 추가 조명 하나 |
| Shadow Coord, Shadow Mask | 그림자 좌표와 구운 그림자 |
| Matching Light Layer | 라이트 레이어가 맞을 때만 색을 통과 |
| Mix Realtime And BakedGI, Ambient SampleSH | 구운 조명과 환경광 |
| Ambient Occlusion | SSAO |

### 노드에서 키워드 넣기

![Keyword Switch 노드. 키워드가 켜지면 초록, 꺼지면 빨강을 내보낸다](./docs/images/graph-keyword-switch.png)

### 템플릿 교체

왼쪽은 순정 Unlit, 오른쪽은 템플릿을 바꾼 샘플입니다. 화면을 확대하면 무늬 경계의 계단이 부드러워진 것이 보입니다.

![왼쪽은 경계가 거칠고 오른쪽은 부드럽다](./docs/images/supersampling-off-on.png)

## Skill 설치와 사용

[`shadergraph-master-node`](./.claude/skills/shadergraph-master-node/SKILL.md) Skill은 AI 에이전트가 이 저장소의 샘플을 바탕으로 마스터 노드를 만들게 합니다. 하려는 일에 맞는 샘플을 고르는 표, 기법별 설명, 바로 컴파일되는 스타터 코드, 확인 순서와 증상별 원인이 들어 있습니다.

Skill은 샘플 코드를 참고하므로 위의 **유니티 패키지도 함께 설치**하세요.

### Claude Code

**이 저장소를 열었다면** 설치할 것이 없습니다. 자동으로 인식합니다.

**내 프로젝트에서 쓰려면** Claude Code 입력창에서 플러그인으로 설치합니다.

```text
/plugin install shadergraph-master-node --marketplace jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight
```

2.1.275보다 낮은 버전에서는 두 번에 나눠 입력합니다.

```text
/plugin marketplace add jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight
/plugin install shadergraph-master-node@clrain-shadergraph
```

**직접 복사하려면** `.claude/skills/shadergraph-master-node` 폴더를 아래 중 한 곳에 넣습니다.

| 쓸 범위 | 위치 |
|---|---|
| 프로젝트 하나 (팀과 공유) | `<프로젝트>/.claude/skills/shadergraph-master-node` |
| 내 모든 프로젝트 | `~/.claude/skills/shadergraph-master-node` |

### Codex

같은 폴더를 `<프로젝트>/.agents/skills/` 또는 `~/.agents/skills/`에 복사합니다.

### 사용 예

평소처럼 요청하면 Skill이 알아서 켜집니다.

```text
Lit에 젖은 정도를 조절하는 블록이 있는 마스터 노드를 만들어줘
```
```text
Unlit 그래프가 그림자를 못 받아. 조명 키워드를 넣은 마스터 노드로 바꿔줘
```
```text
내 마스터 노드가 Deferred에서만 회색으로 나와. 원인을 찾아줘
```

직접 부르려면 `/shadergraph-master-node`를 입력합니다. 플러그인으로 설치했다면 `/shadergraph-master-node:shadergraph-master-node`입니다.

## 직접 만들기

Skill 없이 직접 만들 때도 [스타터](./.claude/skills/shadergraph-master-node/assets/starter)에서 시작하면 됩니다. `Editor`와 `ShaderLibrary`를 `Assets/MyMasterNodes`에 복사하면 `My Lit` 마스터 노드가 생깁니다.

핵심은 `Modify` 하나입니다. 순정 Lit이 만든 패스 목록을 받아 필요한 것만 고칩니다.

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

기법별 설명은 Skill의 참고 문서에 있고, 사람이 읽어도 됩니다(영어).

- [키워드](./.claude/skills/shadergraph-master-node/references/keywords.md)
- [패스와 HLSL](./.claude/skills/shadergraph-master-node/references/passes.md)
- [블록과 설정](./.claude/skills/shadergraph-master-node/references/blocks-and-settings.md)
- [템플릿](./.claude/skills/shadergraph-master-node/references/templates.md)
- [확인과 문제 해결](./.claude/skills/shadergraph-master-node/references/checking.md)

## 저장소 구조

| 위치 | 내용 |
|---|---|
| [`Packages/com.clrain.shadergraph-masternodes`](./Packages/com.clrain.shadergraph-masternodes) | 설치되는 패키지: 마스터 노드, 노드, HLSL |
| [`Assets/Examples`](./Assets/Examples) | 예제 씬, 그래프, 머티리얼 |
| [`Assets/Tests`](./Assets/Tests) | 컴파일, 렌더링 경로, 패키지 구조 테스트 |
| [`.claude/skills`](./.claude/skills) | AI 에이전트용 Skill |
| [`docs/images`](./docs/images) | README 이미지 |

## 알아둘 점

- **컴파일 오류의 범위가 넓습니다.** 마스터 노드의 기반 클래스가 internal이라 코드를 URP 에디터 어셈블리에 넣습니다. 여기서 오류가 나면 URP 에디터 전체가 멈춥니다.
- **직접 계산한 조명은 GBuffer에 넣지 않습니다.** Deferred가 조명을 다시 계산해 덮어쓰기 때문입니다. 해당 샘플은 Deferred에서 Forward 패스로 그려집니다.
- **`multi_compile`은 셰이더 배리언트를 늘립니다.** 쓰지 않는 키워드는 목록에서 지우세요.
- **Sprite + Main Light는 Universal Renderer 전용입니다.** 2D Renderer에는 메인 라이트가 없습니다.
- **확인한 환경**은 Unity 6000.7.1f1, Windows, Direct3D 에디터입니다. 플레이어 빌드, Vulkan, Metal, OpenGL ES, VFX Graph 연동은 아직 확인하지 않았습니다.

## 함께 쓰기 좋은 라이브러리

- [URP Shader Graph Custom Lighting](https://github.com/Cyanilux/URP_ShaderGraphCustomLighting): 커스텀 조명용 Sub Graph 모음

## 라이선스

[MIT](./LICENSE)
