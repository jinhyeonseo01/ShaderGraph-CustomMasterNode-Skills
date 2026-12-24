# Shader Graph Master Node Cookbook

URP Shader Graph에 나만의 마스터 노드를 추가하는 방법을 예제로 보여주는 패키지입니다.
설치와 사용법은 [저장소 README](https://github.com/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-Shadow)를 참고하세요.

| 폴더 | 내용 |
|---|---|
| `Editor/Core` | 순정 마스터 노드를 감싸는 기반 클래스와 도구 |
| `Editor/MasterNodes` | 마스터 노드 예제. 예제 하나가 폴더 하나 |
| `Editor/Nodes` | 조명 노드 |
| `ShaderLibrary` | 예제와 노드가 쓰는 HLSL |

`Editor/MasterNodes.asmref`는 이 코드를 URP 에디터 어셈블리에 넣습니다. 마스터 노드의 기반 클래스가 모두 internal이라서 필요합니다. 그 대신 여기서 컴파일 오류가 나면 URP 에디터 전체가 멈춥니다.
