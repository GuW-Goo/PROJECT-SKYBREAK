public enum GameState
{
    Ready,      // 게임 시작 전
    Playing,    // 게임 진행 중
    Paused,     // 일시정지
    Choosing,   // 선택지 UI 중
    GameOver,   // 게임 종료
    Cleared     // 게임 클리어
}