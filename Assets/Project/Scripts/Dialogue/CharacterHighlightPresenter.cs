using UnityEngine;
using Yarn.Unity;

public class CharacterHighlightPresenter : DialoguePresenterBase
{
    [SerializeField]
    private CharacterAnimation[] characters;

    public override async YarnTask RunLineAsync(
        LocalizedLine line,
        LineCancellationToken token)
    {
        string speaker = line.CharacterName;

        Debug.Log("Current Speaker: " + speaker);

        foreach (CharacterAnimation character in characters)
        {
            bool isSpeaking = string.Equals(
                character.gameObject.name,
                speaker,
                System.StringComparison.OrdinalIgnoreCase
            );

            character.SetSpeaking(
                isSpeaking || string.IsNullOrEmpty(speaker)
            );
        }

        await YarnTask.CompletedTask;
    }

    public override async YarnTask OnDialogueStartedAsync()
    {
        await YarnTask.CompletedTask;
    }

    public override async YarnTask OnDialogueCompleteAsync()
    {
        foreach (CharacterAnimation character in characters)
        {
            character.SetSpeaking(true);
        }

        await YarnTask.CompletedTask;
    }

    public override async YarnTask<DialogueOption> RunOptionsAsync(
        DialogueOption[] dialogueOptions,
        System.Threading.CancellationToken cancellationToken)
    {
        return await YarnTask.FromResult<DialogueOption>(null);
    }
}