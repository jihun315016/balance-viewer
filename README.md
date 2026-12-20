# BalanceViewer

BalanceViewer는 C# WinForms와 AntdUI로 개발하는 Windows 데스크톱 앱입니다. [기본 창](BalanceViewer/Forms/MainForm.cs)에는 타이틀바와 공통 테마가 적용되어 있습니다. 개발용 UI Preview에서 컨트롤과 메시지를 직접 시험해 볼 수 있습니다.

## 시작하기

Windows에 .NET 11 SDK를 설치하세요. 디자이너를 사용하려면 .NET 11을 지원하는 Visual Studio와 **.NET 데스크톱 개발** 워크로드가 필요합니다. 프로젝트를 처음 빌드할 때 NuGet에서 AntdUI 2.4.24를 복원합니다.

Visual Studio에서 [BalanceViewer.slnx](BalanceViewer.slnx)를 열고 F5를 누르면 기본 창이 열립니다. 터미널을 사용할 때는 저장소 루트에서 실행하세요.

```powershell
dotnet build BalanceViewer.slnx
dotnet run --project BalanceViewer
```

### 예제 화면 열기

```powershell
dotnet run --project BalanceViewer -c Debug -- --ui-preview
```

| 탭 | 직접 해 볼 것 |
|---|---|
| 디자인 | 색상을 눌러 HEX 코드를 복사하고 글꼴과 간격 비교하기 |
| 버튼 | 검증 버튼을 활성화하고 로딩 상태 확인하기 |
| 입력 컨트롤 | 즉시 실행과 예약 실행을 전환하고 필수 입력값 지우기 |
| 테이블 | 100행 × 100열 예제에서 오류 행만 보기, 열 너비 조절하기 |
| 메시지 및 팝업 | 알림과 확인 창을 열고 Enter와 Esc 동작 비교하기 |
| 아이콘 | 크기별 SVG를 비교하고 버튼을 눌러 아이콘 이름 확인하기 |
| 상태 표시 | 진행 중 취소하기, 오류 발생 후 다시 시도하기 |

예제 작업은 메모리에서만 진행합니다. 예약 실행도 실제 일정을 등록하지 않습니다. 색상이나 표의 셀을 복사할 때는 Windows 클립보드가 바뀝니다.

### 배포용 빌드

```powershell
dotnet build BalanceViewer.slnx -c Release
```

Release에서는 예제 폼과 해당 리소스를 빌드에서 제외합니다. `--ui-preview`를 전달해도 기본 창만 열립니다.

## 개발 가이드

- [UI 디자인 가이드](docs/ui/UI-DESIGN.md)에서 색상, 글꼴, 여백, 버튼과 메시지의 사용 기준을 확인하세요.
- [WinForms 구현 가이드](docs/ui/UI-WINFORMS.md)에서 새 폼 만들기, DPI 설정, 공통 클래스 사용 예시와 검증 방법을 확인하세요.
- [UI Preview 코드](BalanceViewer/Forms/UiPreviewForm.cs)에는 각 컨트롤을 연결한 실제 예제가 있습니다.
