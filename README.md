# NINNIN!

> 대나무 숲속에 위치한 닌자의 훈련장

밤의 대나무 숲을 배경으로 닌자가 훈련하는 공간을 구현했다.
플레이어가 직접 훈련장을 둘러보고 수리검을 던져 표적을 맞히며
점수를 획득하는 훈련을 체험할 수 있다.

<img width="1904" height="1059" alt="스크린샷 2026-12-19 171819" src="https://github.com/user-attachments/assets/2e02eb35-e378-433d-955a-60c96c1e3d08" />

## 실행 방법

- Unity Version: `6000.3.23f1`
- Scene: `Assets/Final/final.unity`

Unity에서 해당 장면을 열고 Play 버튼을 눌러 실행한다.

## 조작 방법

| Key | Action |
| :---: | --- |
| `Enter` | 오프닝 건너뛰기 |
| `W` `A` `S` `D` | 이동 |
| `Mouse` | 시점 회전 |
| `Shift` | 달리기 |
| `Tab` | 조준 모드 ON/OFF |
| `Left Click` | 수리검 발사 (조준 모드) |
| `L` | 이름표 ON/OFF |
| `Esc` | 마우스 잠금 해제 |

## 사용 기술

`Unity 6 URP` `C#` `HLSL` `Shader Graph`
`ProBuilder` `Unity Splines` `VFX Graph`
`Decal Projector` `Post-processing`

## 대표 구현 기법

| 기법 | 설명 |
| --- | --- |
| 수리검 훈련 시스템 | 이동·회전 행렬과 Raycast를 활용한 수리검 발사 및 점수 계산 |
| 흔들리는 깃발 | Bilinear Patch와 시간에 따른 정점 변형을 활용한 물결 효과 |
| 동적 발자국 데칼 | 플레이어의 이동에 따라 좌우 발자국이 생성되고 서서히 사라지는 효과 |

### 추가 구현

- Spline 기반 카메라 순회 및 자유 탐색
- 수리검 명중 파티클 효과
- 금속 림 셰이더 및 나무 조명 셰이더
- Global·Local Volume 기반 공간별 분위기 연출
- 코드 메시 및 ProBuilder를 활용한 오브젝트 제작

## Credits

**수업 자료 및 제공 에셋**
- 컴퓨터그래픽스 강의자료 및 Unity 실습 예제 코드
- S13 파빌리온 장면 및 기존 제공 에셋

**외부 텍스처**
- [Pixabay](https://pixabay.com/ko/)
- [Poly Haven - Wood Planks](https://polyhaven.com/a/wood_planks) - CC0

**외부 에셋**
- [Free Pack - Rocks Stylized](https://assetstore.unity.com/packages/3d/environments/free-pack-rocks-stylized-316250) - Standard Unity Asset Store EULA

외부 에셋의 권리는 각 원저작자에게 있으며,
각 에셋에는 해당 라이선스가 적용된다.
