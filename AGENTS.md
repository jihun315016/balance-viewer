# Balance Viewer 작업 지침

## 프로젝트

- Windows용 C# WinForms 앱이다. 대상 프레임워크와 AntdUI 버전은 [프로젝트 파일](BalanceViewer/BalanceViewer.csproj)을 기준으로 한다. 현재 `net11.0-windows`와 AntdUI 2.4.24를 사용한다.
- [Program.cs](BalanceViewer/Program.cs)의 `[STAThread]`와 초기화 순서(`ApplicationConfiguration.Initialize()` → `AppTheme.Initialize()` → `Application.Run(...)`)를 유지한다. 기본 창은 `Forms/MainForm.cs`이다.
- `Forms/UiPreviewForm`은 Debug 전용 예제다. Release에서는 폼 코드와 리소스가 제외되므로 실제 화면에서 예제에 의존하지 않는다. 공용 기능은 `UI/` 또는 재사용 컨트롤로 분리한다.

## 작업 방법

- 파일·함수·모듈 간 관계를 조사할 때는 Graphify MCP에서 이 프로젝트의 그래프를 먼저 조회하고 실제 소스와 대조한다. 도구나 그래프가 없으면 소스에서 직접 확인한다.
- 화면 작업에는 [winforms-ui](.codex/skills/winforms-ui/SKILL.md), 입력 검증과 비동기 오류 처리에는 [error-handling](.codex/skills/error-handling/SKILL.md), 문제 재현과 원인 분석에는 [troubleshooting](.codex/skills/troubleshooting/SKILL.md)을 참고한다.
- 기존 C# 스타일을 따르고 변경 범위 밖의 코드나 디자이너 생성 파일을 일괄 포맷하지 않는다. 비밀번호와 토큰 등 민감한 값은 소스, 로그, 화면 메시지에 남기지 않는다.

## 검증

코드나 프로젝트 설정을 바꾼 경우 저장소 루트에서 두 구성을 빌드한다.

```powershell
dotnet build BalanceViewer.slnx -c Debug
dotnet build BalanceViewer.slnx -c Release
```

기본 창은 `dotnet run --project BalanceViewer`로 확인한다. 공통 UI 변경은 `dotnet run --project BalanceViewer -c Debug -- --ui-preview`로 해당 예제도 확인한다. 직접 확인하지 못한 화면 동작은 결과에 구분해 적는다.
