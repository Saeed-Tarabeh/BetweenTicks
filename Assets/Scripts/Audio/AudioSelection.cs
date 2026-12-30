using UnityEngine;
using UnityEngine.EventSystems;

public sealed class AudioSelection : MonoBehaviour, ISelectHandler
{
    internal MenuAudio Owner { get; set; }

    public void OnSelect(BaseEventData data)
    {
        // Initial selection and restored focus have no navigation or pointer event.
        if (Owner && (data is AxisEventData || data is PointerEventData))
            Owner.Navigate();
    }
}
