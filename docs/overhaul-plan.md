# 전면 개편 계획

기준: Unity 6000.7.1f1, URP / Shader Graph 17.7.0. 6.7 이식은 끝났고, 이 문서는 그다음 작업을 다룬다.

표기: **[실측]** 에디터에서 돌려 확인함 · **[코드]** 소스를 읽고 확인함 · **[미확인]** 해당 단계에서 확인할 것

## 1. 새 이름과 설명

| 항목 | 현재 | 제안 |
|---|---|---|
| 프로젝트 이름 | Unity Custom ShaderGraph-Unlit-With-Shadow | **Shader Graph Custom Master Node – Guide & Skills** (셰이더 그래프 커스텀 마스터 노드 – 가이드 & 스킬) |
| 저장소 이름 | Unity-CustomShaderGraph-Unlit-With-ShadowLight | `ShaderGraph-Custom-MasterNode` (아직 바꾸지 않음) |
| 패키지 ID | `com.clrain.customshadergraph` | `com.clrain.shadergraph-masternodes` |
| 버전 | 1.3.1 | 2.0.0 (호환이 깨지는 변경) |

이름을 바꾸는 이유: 처음 내세운 기능인 "Unlit에서 조명 키워드 쓰기"는 URP 17.7의 순정 Unlit에 `Keep Lighting Variants` 옵션으로 들어왔다. 이제 이 저장소의 가치는 **마스터 노드를 직접 만드는 방법**에 있다.

설명 초안:

> URP Shader Graph에 나만의 마스터 노드를 추가하는 방법을 단계별 예제로 보여주는 프로젝트입니다.
> URP의 코드를 복사하지 않고, 순정 Lit·Unlit을 감싸서 필요한 부분만 바꿉니다.
> 키워드 주입, 프래그먼트 함수 교체, 마스터 스택 블록 추가, 컴파일 템플릿 교체, 패스 추가를 각각 하나의 예제로 다룹니다.

## 2. 점검 결과

### 2.1 Forward+ / Deferred

같은 예제 씬을 네 가지 렌더링 경로로 그려 비교했다.

| 대상 | Forward+ | Deferred / Deferred+ |
|---|---|---|
| 순정 Lit, 순정 Unlit | 정상 | 정상 |
| Custom Lit | 정상 | 정상 |
| **Custom Unlit** | **조명이 틀림 [실측]** | **회색 단색으로 깨짐 [실측]** |

- **Forward+ 원인:** `Additional Light` 노드의 번호가 Forward에서는 "이 오브젝트의 n번째 조명"인데, Forward+에서는 "씬 전체의 n번째 조명"이 된다. 관계없는 먼 조명 8개를 추가하자 Custom Unlit만 색이 바뀌었다(평균 0.158, 다른 셰이더는 0).
- **Deferred 원인:** Custom Unlit이 Lit의 패스 구성을 그대로 써서 GBuffer 경로를 타는데, 그 패스는 조명 결과를 0으로 기록한다. Forward 전용 패스로 바꾸니 Deferred에서도 Forward와 같은 색이 나왔다 **[실측]**.
- 예제 씬이 README 이미지와 달랐던 이유도 여기에 있다. 지금 설정인 Forward는 오브젝트마다 추가 조명을 4개까지만 받고, Forward+로 바꾸면 README와 비슷한 화면이 된다 **[실측]**.

### 2.2 커스텀 노드 9개

| 노드 | 문제 | 조치 |
|---|---|---|
| Main Light | SSAO를 잘못된 위치에서 읽음, Custom Unlit에서 SSAO가 두 번 곱해짐 [코드] | 노드에서 SSAO 제거, 필요하면 AO 노드로 연결 |
| Main Light Direct | SSAO 위치 오류 [코드] | 위와 같음 |
| Additional Light | Forward+ 번호 문제 [실측], SSAO 위치 오류 [코드], 쓰지 않는 `shadowCoord` 입력 | 클러스터를 순회해 n번째 조명을 찾도록 수정 |
| Ambient Occlusion | Direct와 Indirect 출력이 서로 바뀜 [코드] | 출력 교정 |
| Matching Light Layer | 32비트 마스크를 float로 넘겨 큰 값에서 정밀도 손실 [코드] | 노드 안에서 비교하고 결과만 출력 |
| Ambient SampleSH | APV와 라이트맵을 무시함 [코드] | 용도를 명시하고 Baked GI 노드 사용을 안내 |
| Shadow Coord | URP 함수로 대신할 수 있는 분기를 직접 구현 [코드] | URP 함수 호출로 단순화 |
| Shadow Mask, Mix Realtime And Baked GI | 큰 문제 없음 [코드] | 공통 정리만 |

SSAO 위치 오류: `GetNormalizedScreenSpaceUV`는 픽셀 좌표를 받는데 노드는 클립 좌표를 넘긴다. 그래서 화면 어디서든 구석 근처의 값을 읽는다.

공통 조치: 함수 본문 안의 `#include`를 노드의 include 등록으로 옮기고, 복사된 주석과 `main_light` 동의어를 정리한다. **조명 전체를 순회하는 `Additional Lights` 노드를 새로 추가**하고, 예제 그래프도 번호별 노드 4개 대신 이것을 쓴다.

### 2.3 어셈블리, 패키지, 경로

| 항목 | 현재 상태 | 조치 |
|---|---|---|
| `CustomShaderGraph.asmref` | 패키지 전체가 URP 에디터 어셈블리에 들어감 | **asmref는 유지**, `Editor/` 폴더로 범위 축소 |
| `ConfigPath` | 컴파일할 때의 파일 위치로 경로를 추측함. 전역 네임스페이스의 public 클래스 | 상수 경로만 가진 internal 클래스로 교체 |
| 패키지 위치 | `Assets/CustomShaderGraph` | `Packages/`로 이동 |
| 소스 추적 GUID | Lit·Unlit은 없는 에셋을 가리킴 [실측], 2D는 다른 파일의 것 [코드] | `.meta`의 실제 GUID 사용, 테스트로 검사 |
| `Includes/Tests` | URP 옛 코드 복사본 28개, 참조 0건 [실측] | 삭제 |
| 2D 템플릿의 HLSL 4개, `ShaderGUI` 폴더 2개 | 쓰이지 않음 [코드] | 삭제 |
| `com.unity.feature.2d` 의존성 | 코드에서 2D 패키지를 쓰는 곳이 없음 [코드] | 제거, 컴파일로 확인 [미확인] |

- **asmref를 유지하는 이유:** SubTarget과 노드의 기반 클래스가 모두 internal이다. 별도 asmdef로는 접근할 수 없고, 허용 목록에 있는 Unity 테스트 어셈블리 이름을 빌리는 방법은 충돌 위험이 있다.
- **대가:** 이 패키지에 컴파일 오류가 나면 URP 에디터 전체가 멈춘다. 그래서 모든 C# 파일을 `#if UNITY_6000_7_OR_NEWER`로 감싼다. asmref에는 버전 조건을 따로 넣을 수 없다.
- **경로가 단순해지는 이유:** `Packages/` 안에 두면 저장소를 열든 UPM으로 설치하든 경로가 `Packages/<ID>/...`로 같다. `PackageInfo.FindForAssembly`는 asmref 때문에 URP 패키지를 돌려주므로 쓸 수 없다 **[실측]**.

## 3. 핵심 설계: 복사 대신 감싸기

순정 SubTarget을 내부에 두고, 그것이 만든 패스 정보를 받아 필요한 부분만 고친다. 임시 프로토타입으로 확인한 결과는 다음과 같다 **[실측]**.

- 내부 Lit 설정이 저장하고 다시 열어도 유지된다. 저장 → 열기 → 저장 결과가 완전히 같다.
- 순정과 생성 코드를 비교하면 주입한 키워드, 교체한 include, 타깃 이름만 다르다.
- 감싼 뒤에도 순정 Lit의 출력은 변하지 않는다.
- 노드에서 `#pragma multi_compile`이 든 HLSL을 등록하면 최종 셰이더에 키워드가 생긴다.

현재 Lit과 Unlit의 SubTarget은 각각 약 1,000줄이며 대부분 URP 복사본이다. 감싸기로 바꾸면 URP의 새 기능(SSR, 스텐실 설정 등)도 자동으로 따라온다.

**주의할 점**
- 기존 그래프는 설정을 바깥 클래스에 저장한다. 그대로 바꾸면 Workflow Mode 같은 설정이 초기화되므로, 옛 필드를 읽어 내부로 옮기는 코드가 필요하다.
- URP의 컬렉션 일부는 공유 객체다. 반드시 복사한 뒤 수정한다.
- 순정 Unlit은 자기 클래스인지 직접 검사하는 곳이 있어, 데칼·SSAO 옵션은 감싸면 빠진다. 해당 정의를 직접 추가한다.

## 4. 새 패키지 구조

```
Packages/com.clrain.shadergraph-masternodes/
├─ package.json, README.md, CHANGELOG.md, LICENSE.md
├─ Editor/
│  ├─ MasterNodes.asmref
│  ├─ Core/            감싸기 기반 클래스, 패스 수정 도구, 경로 상수
│  ├─ MasterNodes/     예제 하나당 폴더 하나
│  └─ Nodes/           조명 노드
├─ ShaderLibrary/      HLSL (패스, 조명 함수)
├─ PassTemplates/      교체용 .template
├─ GraphTemplates/     새 그래프 창에 나타나는 시작용 그래프
├─ Documentation~/     단계별 가이드
└─ Tests/Editor/       별도 asmdef, 공개 API만 사용
Assets/Examples/       비교 씬과 머티리얼 (저장소를 받은 사람용)
.claude/skills/        마스터 노드 제작 Skill
```

## 5. 마스터 노드 예제

앞 번호일수록 쉽고, 각 예제는 새 개념을 하나씩만 다룬다.

| # | 마스터 노드 | 보여주는 것 |
|---|---|---|
| 1 | Lit + Keywords | 최소 감싸기, 타깃에서 키워드 주입 |
| 2 | Lit + Custom Passes | 패스마다 자체 HLSL로 교체 |
| 3 | Unlit + Lights | Unlit에 조명 키워드를 직접 주입, Forward 전용으로 변경. 기존 대표 기능의 후속 |
| 4 | Lit + Toon Lighting | URP 프래그먼트 함수 안의 조명 계산만 교체, 설정 UI 추가 |
| 5 | Lit + Custom Blocks | 마스터 스택에 새 블록 추가 (그림자 색, 경계, 부드러움) |
| 6 | Lit + Outline Pass | 패스, 머티리얼 속성, 자체 인스펙터 추가 |
| 7 | Unlit + Custom Template | `.template` 교체. 그래프를 여러 번 평가해 평균을 냄 **[실측]** |
| 8 | Sprite + Main Light | 2D 스프라이트에 3D 메인 라이트와 그림자 |

화면에 나오는 이름에는 모두 `CustomMasterNode - `를 붙여, URP 기본 항목이 아니라 추가된 샘플임을 알 수 있게 한다. 접두사는 `SampleName.Prefix`에서 관리한다.

별도 노드 예제로 **Keyword Switch**(노드에서 multi_compile 주입)를 둔다. 예제는 `GraphTemplates`에도 넣어 새 그래프 창에서 바로 고를 수 있게 한다.

8번은 Universal Renderer 전용으로 한다. 2D Renderer는 메인 라이트와 그림자를 제공하지 않아 지금 2D 예제 씬이 어둡게 나온다 **[실측]**. 씬 카메라의 렌더러도 함께 바꾼다.

## 6. 작업 순서

각 단계는 커밋 하나 이상으로 끝내고, 완료 기준을 통과해야 다음으로 넘어간다.

| 단계 | 내용 | 완료 기준 |
|---|---|---|
| 0 | 6.7 이식분 커밋 | 되돌릴 지점이 생김 |
| 1 | 구조 정리: `Packages/`로 이동, 이름·설명 교체, 죽은 파일 삭제, 경로·GUID·의존성 수정 | 기존 그래프 7개가 수정 전과 같게 컴파일되고 렌더링됨 |
| 2 | 검증 도구: 셰이더 컴파일 테스트, 렌더링 경로별 비교 테스트 | 지금의 Forward+ / Deferred 문제를 테스트가 잡아냄 |
| 3 | 조명 노드 전면 수정, `Additional Lights` 추가 | 먼 조명 8개를 추가해도 색이 변하지 않음 |
| 4 | 감싸기 기반 클래스 + 예제 1, 3. 기존 Lit·Unlit을 옮기고 복사본 삭제 | 옛 그래프의 설정 유지, 네 가지 경로에서 정상 |
| 5 | 예제 2, 4, 5, 6 | 각 예제가 네 가지 경로에서 정상 |
| 6 | 예제 7, 8과 Keyword Switch | 위와 같음 |
| 7 | 그래프 템플릿, 예제 씬, 가이드 문서, Skill, README | 문서만 보고 새 마스터 노드를 하나 만들 수 있음 |

2단계를 노드 수정보다 앞에 둔 이유는, 지금 확인된 버그를 먼저 테스트로 만들어 두면 고쳤는지와 다시 망가졌는지를 바로 알 수 있어서다.

### 진행 상황

0~6단계 완료. 테스트 전체 통과. 7단계는 예제 씬, Skill, README를 마쳤다. 가이드 문서는 Skill의 참고 문서가 겸한다.

남은 것: `GraphTemplates`(새 그래프 창의 시작용 그래프), 8번 예제의 2D 씬 렌더러 교체.

- **Skill 검증 [실측].** 스타터를 `Assets`에 그대로 복사해 컴파일하고, 그래프를 만들어 모든 패스와 렌더링 결과를 확인했다.
- **예제 씬은 Forward+를 쓴다.** `PC_Renderer`를 Forward에서 바꿨다. Forward는 오브젝트마다 추가 조명 수가 제한되어 샘플 비교가 어긋난다.

구현하면서 새로 알게 된 것:

- **순정 그래프가 우리 셰이더로 바뀌던 버그 [실측].** 옛 SubTarget이 `ILegacyTarget`을 구현해서, 옛 형식으로 저장된 URP 순정 그래프 7개(Autodesk Interactive, Arnold, 3ds Max)가 Custom Unlit으로 변환되었다. 예제에서는 `ILegacyTarget`을 구현하지 않는다.
- **투명 Unlit이 너무 밝던 버그.** Lit 기본값인 Preserve Specular는 셰이더가 색에 알파를 곱해 두었다고 가정하는데, Unlit은 곱하지 않는다. 항상 끈다. 순정 Unlit과 픽셀까지 같아졌다 **[실측]**.
- **Unlit + Lights는 순정 Unlit이 아니라 Lit을 감싼다.** 조명 관련 정의와 키워드가 Lit에 이미 갖춰져 있기 때문이다. 순정 Unlit도 감쌀 수 있다. 자기 클래스일 때만 넣는 데칼·SSAO 정의만 직접 추가하면 되고, 7번 예제가 그렇게 한다 **[실측]**.
- **C# 없이 노드를 만드는 방법.** Shader Graph 17.7은 HLSL 함수에 주석을 달아 노드로 노출하는 기능을 제공한다. 저장된 그래프가 클래스 이름으로 노드를 찾으므로 기존 노드는 C#으로 유지하고, 7단계 가이드에서 두 방법을 비교한다.
- **VFX Graph 연동 [미확인].** 이 프로젝트에 VFX Graph가 없어 해당 코드(`HAS_VFX_GRAPH`)는 컴파일해 보지 못했다.

### 빌드 템플릿을 어디까지 바꿀 수 있나

| 대상 | 가능 여부 | 방법 |
|---|---|---|
| 패스 하나의 뼈대 (`ShaderPass.template`) | 가능. 쉬움 **[실측]** | `PassDescriptor.passTemplatePath`에 자체 파일 지정 |
| 공용 조각 (`SharedCode.template.hlsl` 등) | 가능. 쉬움 [코드] | `sharedTemplateDirectories` 맨 뒤에 자체 폴더 추가. 뒤쪽 폴더를 먼저 찾으므로 같은 이름의 파일이 URP 것을 대신한다 |
| 템플릿에 자체 치환 자리 추가 | 가능 **[실측]** | `additionalCommands`에 이름과 내용을 넣고 템플릿에 `$splice(이름)` 작성 |
| `Shader`, `Properties`, `SubShader` 바깥 틀 | 템플릿이 없음 [코드] | `Generator.cs`가 코드로 쓴다. 태그와 패스 목록 같은 값은 `SubShaderDescriptor`로 바꾼다 |
| 노드 썸네일 (`PreviewTarget`, `PassMesh.template`) | 패키지 수정 필요 [코드] | `Generator.cs`가 `PreviewTarget`을 직접 생성한다. 메인 프리뷰는 우리 SubShader를 쓰므로 해당 없음 |

`Targets/BuiltIn` 폴더의 템플릿은 Built-in 파이프라인용이다. URP는 자기 패키지의 `Editor/ShaderGraph/Templates`를 쓴다.

비용은 유지 보수다. 템플릿은 일부만 덮어쓸 수 없어 파일을 통째로 복사해야 하고, URP가 바뀌면 따라가야 한다. HLSL include 교체나 키워드 주입으로 되는 일은 템플릿을 바꾸지 않는다.

## 7. 기존 사용자 영향

- **설치 주소가 바뀐다.** `?path=/Assets/CustomShaderGraph`로 설치한 사람은 새 주소로 다시 설치해야 한다. 옛 태그를 지정하면 이전 버전을 계속 쓸 수 있다.
- **옛 패키지를 먼저 지워야 한다.** ID가 달라 둘이 함께 설치될 수 있는데, 같은 클래스가 두 번 정의되어 URP 에디터가 컴파일되지 않는다. README 맨 위에 적는다.
- **기존 그래프는 열리게 한다.** 클래스 이름과 네임스페이스를 유지하거나 `[FormerName]`으로 연결한다.
- Unity 6.7 미만은 1.x 버전에 남긴다.
