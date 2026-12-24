# Shader Graph Master Node Cookbook

URP Shader Graph에 나만의 마스터 노드를 추가하는 방법을 예제로 보여주는 패키지입니다.
설치와 사용법은 [저장소 README](https://github.com/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-Shadow)를 참고하세요.

| 마스터 노드 | 보여주는 것 |
|---|---|
| Lit + Keywords | 순정 Lit 감싸기, 마스터 노드에서 `multi_compile` 키워드 주입 |
| Unlit + Lights | 프래그먼트 함수 교체, 패스 제거와 수정. 그래프에서 모든 조명을 직접 계산 |
| Sprite Custom Lit | 1.x의 2D 예제. 아직 URP 복사본이며 이후 교체 예정 |

만드는 메뉴: **Assets > Create > Shader Graph > URP**. 이 패키지가 추가한 마스터 노드, 메뉴, 조명 노드는 이름이 모두 `CustomMasterNode - `로 시작합니다.

| 폴더 | 내용 |
|---|---|
| `Editor/Core` | 순정 마스터 노드를 감싸는 기반 클래스와 도구 |
| `Editor/MasterNodes` | 마스터 노드 예제. 예제 하나가 폴더 하나 |
| `Editor/Nodes` | 조명 노드 |
| `ShaderLibrary` | 예제와 노드가 쓰는 HLSL |

`Editor/MasterNodes.asmref`는 이 코드를 URP 에디터 어셈블리에 넣습니다. 마스터 노드의 기반 클래스가 모두 internal이라서 필요합니다. 그 대신 여기서 컴파일 오류가 나면 URP 에디터 전체가 멈춥니다.
