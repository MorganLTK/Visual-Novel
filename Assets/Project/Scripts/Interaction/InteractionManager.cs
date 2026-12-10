using UnityEngine;
using System.Collections;
using Yarn.Unity;

public class InteractionManager : MonoBehaviour
{
    [System.Serializable]
    public class Interaction
    {
        public string name;
        public GameObject panel;
    }

    [SerializeField] private Interaction[] interactions;

    private bool isCompleted;

    private void Awake()
    {
        foreach (Interaction interaction in interactions)
        {
            interaction.panel.SetActive(false);
        }
    }

    [YarnCommand("interact")]
    public IEnumerator PlayInteraction(string interactionName)
    {
        foreach (Interaction interaction in interactions)
        {
            if (interaction.name == interactionName)
            {
                isCompleted = false;

                interaction.panel.SetActive(true);

                // Wait until the interaction is completed.
                yield return new WaitUntil(() => isCompleted);

                interaction.panel.SetActive(false);

                yield break;
            }
        }
    }

    public void CompleteInteraction()
    {
        isCompleted = true;
    }
}