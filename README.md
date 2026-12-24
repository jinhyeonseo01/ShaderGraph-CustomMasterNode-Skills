# Shader Graph Master Node Cookbook
[![Made with Unity](https://img.shields.io/badge/Made%20with-Unity-57b9d3.svg?style=flat&logo=unity)](https://unity3d.com)
![Static Badge](https://img.shields.io/badge/pipeline-URP-5CB5CC?style=flat)
![License](https://img.shields.io/github/license/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight)
![Version](https://img.shields.io/github/v/release/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight)

URP Shader Graph에 **나만의 마스터 노드를 추가하는 방법**을 단계별 예제로 보여주는 프로젝트입니다.

URP의 코드를 복사하지 않고, 순정 마스터 노드를 감싸서 필요한 부분만 바꿉니다. 키워드 주입, 프래그먼트 함수 교체, 마스터 스택 블록 추가, 패스 추가, 컴파일 템플릿 교체를 각각 하나의 예제로 다룹니다.

<details>
  <summary>English</summary>

Step-by-step examples for **adding your own master nodes to URP Shader Graph**.

Instead of copying URP code, each example wraps a stock master node and changes only what it needs: injecting keywords, replacing the fragment function, adding master stack blocks, adding passes, or swapping the compile template.

</details>

> **2.0은 개발 중입니다.** 진행 상황은 [개편 계획](./docs/overhaul-plan.md)에서 볼 수 있습니다. 아래 이미지는 1.x 화면입니다.

## 설치 / Installation

> **1.x를 쓰고 있었다면 먼저 `com.clrain.customshadergraph` 패키지를 지우세요.** 둘이 함께 있으면 같은 클래스가 두 번 정의되어 URP 에디터가 컴파일되지 않습니다.
> *Remove the 1.x package (`com.clrain.customshadergraph`) first. With both installed, the URP editor assembly does not compile.*

- Package Manager → Install package from git URL
  ``` text
  https://github.com/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-Shadow.git?path=/Packages/com.clrain.shadergraph-masternodes
  ```
- 또는 저장소를 내려받아 바로 엽니다. *(Or clone the repository and open it.)*

## 시스템 요구 사항 / System Requirements

- Unity **6000.7** 이상, URP / Shader Graph **17.7** 이상
- 확인한 버전 / Tested with: **6000.7.1f1**, Windows, Direct3D
- 그보다 낮은 버전에서는 1.x를 쓰세요. *(Use 1.x on older versions.)*

## 저장소 구조 / Layout

| 위치 | 내용 |
|---|---|
| `Packages/com.clrain.shadergraph-masternodes` | 배포되는 패키지 |
| `Assets/Examples` | 비교용 씬, 그래프, 머티리얼 |
| `docs` | 계획과 이미지 |

## 함께 쓰기 좋은 라이브러리 / Works well with

- [URP Shader Graph Custom Lighting Node](https://github.com/Cyanilux/URP_ShaderGraphCustomLighting)

## 1.x 화면 / Screenshots (1.x)

### URP Lit, Unlit vs Custom Lit, Unlit
![Guide Image 3](./docs/Guide_3.png)

### Implement
![Guide Image 1](./docs/Guide_1.png)
![Guide Image 6](./docs/Guide_6.png)
![Guide Image 5](./docs/Guide_5.png)
![Guide Image 2](./docs/Guide_2.png)

### List of Provided Lighting Nodes
![Guide Image 8](./docs/Guide_8.png)

### Custom 2D Lit
![Guide Image 7](./docs/Guide_7.png)
