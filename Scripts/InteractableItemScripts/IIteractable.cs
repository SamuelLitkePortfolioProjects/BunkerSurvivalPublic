public interface IInteractable
{
    string interactionName {get; } // each iteractable should have interactionName => "Name"
    void Interact(PlayerInteractionScript player);

    void InteractOther(PlayerInteractionScript player);
}
//interaction scripts need public class X : MonoBehaviour, IInteractable

//and then the interaction name and then public void Interact(PlayerInteractionScript player)

//{logic in the Interact class}