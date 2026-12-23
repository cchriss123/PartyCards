namespace PartyCards.Presentation;

public interface IGameMenu
{
    StartupMode ChooseMode();
    string ReadHostAddress();
    int ReadHumanCount();
    int ReadBotCount(int humanCount);
    void WaitForReturn();
}