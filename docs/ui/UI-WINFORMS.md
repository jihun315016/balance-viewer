# WinForms 구현 가이드

[시작하기](../../README.md) · [UI 디자인 가이드](UI-DESIGN.md)

## 프로젝트 구성

[Program.cs](../../BalanceViewer/Program.cs)는 WinForms를 초기화한 다음 `AppTheme.Initialize()`로 AntdUI 라이트 테마와 공통 색상을 적용합니다. 기본 시작 창은 [MainForm](../../BalanceViewer/Forms/MainForm.cs)입니다. 개발 중에는 [UiPreviewForm](../../BalanceViewer/Forms/UiPreviewForm.cs)의 컨트롤 배치와 이벤트를 예제로 활용하세요.

| 위치 | 용도 |
|---|---|
| [Forms](../../BalanceViewer/Forms) | 폼, 디자이너 코드, 폼 리소스 |
| [AppTheme](../../BalanceViewer/UI/AppTheme.cs) / [AppColors](../../BalanceViewer/UI/AppColors.cs) | 전역 테마와 역할별 색상 |
| [AppFonts](../../BalanceViewer/UI/AppFonts.cs) / [AppLayout](../../BalanceViewer/UI/AppLayout.cs) | 공유 글꼴과 100% 배율의 치수 |
| [AppIcons](../../BalanceViewer/UI/AppIcons.cs) / [UiMessage](../../BalanceViewer/UI/UiMessage.cs) | SVG 아이콘과 알림, 대화상자 |

여러 화면에서 반복되는 복합 컨트롤은 `Controls/`에, 앱에 포함할 파일은 `Resources/`에 둡니다. 빈 폴더는 Git에서 추적하지 않으므로 첫 파일을 추가할 때 만들 수 있습니다.

## 새 폼 만들기

1. Visual Studio에서 `Forms` 폴더에 Windows Form을 추가합니다. 예제 이름은 `SettingsForm`입니다.
2. F7로 폼 코드를 열고 아래처럼 작성합니다. 프로젝트 이름을 바꾼 경우 네임스페이스도 맞추세요.
3. 빌드 후 Shift+F7로 디자이너를 열고 F4에서 폼의 `AutoScaleMode`를 `Dpi`로 설정합니다.
4. 도구 상자에서 `AntdUI.PageHeader`를 추가합니다. `Dock = Top`, `ShowButton = True`, `UseTitleFont = True`로 설정하고 폼과 헤더의 `Text`에 같은 제목을 입력합니다.
5. 본문을 채울 패널에 `Dock = Fill`을 지정합니다. 헤더가 가려지면 문서 개요 창에서 컨트롤 순서를 확인합니다.

```csharp
using BalanceViewer.UI;

namespace BalanceViewer.Forms;

public partial class SettingsForm : AntdUI.Window
{
    public SettingsForm()
    {
        InitializeComponent();
        Font = AppFonts.Default;
        BackColor = AppColors.Background;
    }
}
```

디자이너가 호출할 수 있는 매개변수 없는 생성자를 유지합니다. 컨트롤의 배치와 속성은 디자이너에서 편집하고, 동적 데이터와 이벤트 처리 코드는 폼의 일반 `.cs` 파일에 둡니다. 파일 읽기나 네트워크 요청은 실행 중에만 수행합니다.

## 컨트롤 선택

| 구현할 기능 | 추천 컨트롤 |
|---|---|
| 기본 동작, 보조 동작 | `AntdUI.Button` |
| 문자열, 숫자, 목록 | `AntdUI.Input`, `AntdUI.InputNumber`, `AntdUI.Select` |
| 옵션, 단일 모드 선택, 탭 | `AntdUI.Checkbox`, `AntdUI.Segmented`, `AntdUI.Tabs` |
| 목록과 표 | `AntdUI.Table` |
| 상태, 진행률, 로딩 | `AntdUI.Tag`, `AntdUI.Progress`, `AntdUI.Spin` |
| 자동 배치 | `TableLayoutPanel`, `FlowLayoutPanel`, `SplitContainer` |

### 버튼과 아이콘

디자이너에 `AntdUI.Button` 두 개와 `AntdUI.TooltipComponent`를 추가한 예입니다. 아래 코드를 `InitializeComponent()` 다음에 넣습니다.

```csharp
saveButton.Type = AntdUI.TTypeMini.Primary;
saveButton.IconSvg = AppIcons.Save;
saveButton.Font = AppFonts.Button;
saveButton.Radius = AppLayout.Radius;

AppIcons.SetIconButton(settingsButton, tooltipComponent1, AppIcons.Settings, "환경설정");
```

`SetIconButton`은 아이콘과 함께 도움말과 접근 가능한 이름을 설정합니다. 기본 아이콘은 16px이고 `large: true`를 전달하면 24px입니다. 같은 폼 안에서는 하나의 툴팁 컴포넌트를 공유할 수 있습니다.

### 알림과 확인 창

폼의 UI 스레드에서 소유 창을 첫 번째 인수로 전달합니다.

```csharp
UiMessage.Success(this, "설정을 저장했습니다.");
UiMessage.ShowWarning(this, "작업 이름을 입력해 주세요.");

if (UiMessage.Confirm(this, "입력값을 초기화하시겠습니까?", action: "초기화"))
{
    // 여기에서 입력값을 초기화합니다.
}
```

- `Success`, `Info`, `Warning`, `Error`는 3초 후 닫히는 알림입니다.
- `ShowSuccess`, `ShowInfo`, `ShowWarning`, `ShowError`는 확인 버튼이 있는 대화상자입니다.
- `Confirm`과 `ConfirmDelete`는 취소에 먼저 포커스를 둡니다. 반환값이 `true`일 때만 작업을 시작합니다.
- 사용자에게 보여 줄 문구만 전달하세요. 비밀번호나 예외 원문은 표시하지 않습니다.

## 화면 배율과 리소스

두 폼은 기본 1280 × 800, 최소 1024 × 650을 사용합니다. 창 크기는 용도에 맞게 조정하세요. 프로젝트의 `PerMonitorV2`와 폼의 `AutoScaleMode.Dpi`를 함께 사용하면 모니터를 이동할 때 글꼴 차이로 크기가 바뀌는 현상을 줄일 수 있습니다. 100% 배율의 디자인 기준은 96 DPI입니다.

- 디자이너가 자동으로 확대하는 치수에 다시 배율을 곱하지 않습니다. AntdUI 2.4.24 팝업에서 발생하는 배율 차이는 `UiMessage`에서 처리합니다.
- `AppFonts`의 공유 글꼴은 앱 종료 시 정리됩니다. 개별 컨트롤에서 해제하지 않습니다.
- 오래 걸리는 작업은 비동기로 수행하고 UI 스레드에서 결과를 표시합니다. 폼을 닫을 때는 타이머와 취소 가능한 작업을 정리합니다.

## 변경 후 확인

- [ ] Debug와 Release 빌드가 모두 성공하고 기본 실행 시 메인 창이 열립니다.
- [ ] Debug의 `--ui-preview`에서 바꾼 컨트롤을 확인합니다. Release 빌드에는 예제 폼이 포함되지 않습니다.
- [ ] 디자이너에서 속성을 바꾸고 저장한 뒤 닫았다 다시 열어 배치를 확인합니다.
- [ ] 최소 창 크기, 최대화, 다른 배율의 모니터로 이동 후 복귀 시 글자와 타이틀바가 잘리지 않습니다.
- [ ] 한글 입력, 키보드 탐색, 확인과 취소, 처리 중 창 닫기를 확인합니다.
