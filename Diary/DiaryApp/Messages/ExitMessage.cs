namespace DiaryApp.Messages
{
    // Jednoduchá zpráva s parametrem
    public sealed record ExitMessage(int ExitCode = 0);
}
