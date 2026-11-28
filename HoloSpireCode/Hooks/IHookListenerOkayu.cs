using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

public interface IHookListenerOkayu
{
    public Task AfterCardMoguMogu(PlayerChoiceContext choiceContext, CardModel card); 
}