---
name: winforms-ui
description: WinForms와 AntdUI 화면을 만들거나 수정·검토할 때 사용한다. 폼 디자이너 호환성, DPI와 레이아웃, 공용 컨트롤, UI 스레드와 폼 종료 처리를 다룬다.
---

# WinForms 화면 구현

화면 구성은 [UI 디자인 가이드](../../../docs/ui/UI-DESIGN.md), 폼과 컨트롤 사용법은 [WinForms 구현 가이드](../../../docs/ui/UI-WINFORMS.md)를 참고한다. [MainForm](../../../BalanceViewer/Forms/MainForm.cs)을 기본 구조로 삼고 [UiPreviewForm](../../../BalanceViewer/Forms/UiPreviewForm.cs)에서 필요한 예제를 찾는다.

## 폼과 디자이너

- 일반 앱 창은 `AntdUI.Window`를 상속한다. 매개변수 없는 생성자에서 `InitializeComponent()`를 먼저 호출한 뒤 공용 글꼴과 배경색을 적용한다. 파일 읽기나 네트워크 요청은 실행 시점의 `Load` 또는 `Shown`으로 미룬다.
- 정적 배치와 속성은 디자이너에, 동적 데이터와 이벤트 처리 로직은 폼의 일반 `.cs`에 둔다. 폼과 `.Designer.cs`의 네임스페이스와 partial 클래스 이름, `.resx` 연결을 유지한다. 이벤트를 양쪽에서 중복 등록하지 않는다.
- 상단 `AntdUI.PageHeader`와 폼의 제목을 일치시킨다. 본문은 `Dock`, `Anchor`, 레이아웃 패널로 크기 변화에 대응한다. 본문이 헤더를 덮으면 컨트롤 순서를 확인한다.
- 프로젝트의 `PerMonitorV2`와 폼의 `AutoScaleMode.Dpi`를 유지한다. 96 DPI 기준으로 설계하고 자동 확대된 치수에 배율을 다시 곱하지 않는다.

## 공용 UI와 수명 관리

- [UI 폴더](../../../BalanceViewer/UI)의 `AppColors`, `AppFonts`, `AppLayout`, `AppIcons`를 재사용한다. 아이콘 전용 버튼에는 `AppIcons.SetIconButton`으로 툴팁과 접근 가능한 이름을 함께 지정한다.
- 긴 I/O는 비동기로 기다린다. UI 스레드에서 `.Result`나 `.Wait()`로 대기하지 않는다. 백그라운드에서 컨트롤을 갱신할 때는 `InvokeAsync` 등으로 UI 스레드에 전달한다.
- 폼 종료 시 진행 중인 작업을 취소하고 타이머와 외부 이벤트 구독을 정리한다. 늦게 도착한 결과가 닫힌 폼을 갱신하지 않게 한다. 폼이 소유한 리소스만 해제하고 앱이 공유하는 `AppFonts`는 해제하지 않는다.

변경한 화면에서 최소 크기와 최대화, 다른 배율로 이동 후 복귀, 긴 한글 문구와 입력, Tab 순서와 Enter·Esc 동작을 확인한다. 디자이너를 수정했다면 저장 후 다시 열어 배치가 유지되는지 확인한다.
