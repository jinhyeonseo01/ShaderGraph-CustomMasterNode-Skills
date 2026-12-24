# Shader Graph Custom Master Node (SubTarget) – Guide & Skills

URP Shader Graph에 나만의 마스터 노드를 추가하는 방법을 예제로 보여주는 패키지입니다. 마스터 노드는 코드에서 `SubTarget` 클래스입니다.
설치와 사용법은 [저장소 README](https://github.com/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight)를 참고하세요.

| 마스터 노드 | 보여주는 것 | 먼저 볼 파일 |
|---|---|---|
| Lit + Keywords | 순정 Lit 감싸기, 마스터 노드에서 `multi_compile` 키워드 주입 | `LitKeywordsSubTarget.cs` |
| Lit + Custom Passes | 패스마다 자체 HLSL로 교체 | `LitCustomPassesSubTarget.cs`, `ShaderLibrary/LitCustomPasses` |
| Unlit + Lights | Unlit에 조명 키워드 주입, 패스 제거와 수정. 조명은 그래프에서 계산 | `UnlitLightsSubTarget.cs` |
| Unlit + Custom Template | 패스의 `.template`을 자체 파일로 교체, 자체 `$splice` 추가 | `UnlitTemplate/Templates` |
| Lit + Toon Lighting | URP의 프래그먼트 함수는 두고 조명 계산만 교체, 설정 UI 추가 | `ShaderLibrary/LitToon` |
| Lit + Custom Blocks | 마스터 스택에 새 블록 추가 | `ToonBlockFields.cs` |
| Lit + Outline Pass | 패스 추가, 머티리얼 속성과 자체 인스펙터 추가 | `LitOutlineSubTarget.cs` |
| Sprite + Main Light | 2D 스프라이트에 3D 메인 라이트와 그림자 추가. Universal Renderer 전용이고, 스프라이트의 Cast Shadows를 켜야 그림자가 생김 | `SpriteMainLightSubTarget.cs` |

**Keyword Switch** 노드는 마스터 노드가 아니라 일반 노드에서 `multi_compile`을 선언합니다. 순정 URP 마스터 노드에서도 쓸 수 있습니다.

### 알아둘 점

- 조명 키워드가 없으면 Unlit 셰이더는 그림자와 추가 조명 값을 받지 못합니다. `Unlit + Lights`의 `s_LightKeywords`가 주입하는 목록입니다. URP 17.7의 순정 Unlit에도 비슷한 `Keep Lighting Variants` 옵션이 있습니다.
- Unlit + Lights, Toon, Custom Blocks는 GBuffer 패스가 없습니다. GBuffer에 넣으면 URP가 조명을 다시 계산해 직접 만든 조명이 사라지기 때문입니다. Deferred에서는 조명 계산 뒤에 Forward로 그려집니다.
- 외곽선 패스는 깊이 프리패스에 들어가지 않습니다. 투명 재질에는 추가되지 않습니다.
- 자체 템플릿은 URP 템플릿의 복사본에서 시작합니다. URP를 올린 뒤에는 저장소의 `OwnTemplateHasTheCommandsOfUrp` 테스트가 빠진 명령을 알려 줍니다.

만드는 메뉴: **Assets > Create > Shader Graph > URP**. 이 패키지가 추가한 마스터 노드, 메뉴, 조명 노드는 이름이 모두 `CustomMasterNode - `로 시작합니다.

| 폴더 | 내용 |
|---|---|
| `Editor/Core` | 순정 마스터 노드를 감싸는 기반 클래스와 도구 |
| `Editor/MasterNodes` | 마스터 노드 예제. 예제 하나가 폴더 하나 |
| `Editor/Nodes` | 조명 노드 |
| `ShaderLibrary` | 예제와 노드가 쓰는 HLSL |

`Editor/MasterNodes.asmref`는 이 코드를 URP 에디터 어셈블리에 넣습니다. 마스터 노드의 기반 클래스가 모두 internal이라서 필요합니다. 그 대신 여기서 컴파일 오류가 나면 URP 에디터 전체가 멈춥니다.
