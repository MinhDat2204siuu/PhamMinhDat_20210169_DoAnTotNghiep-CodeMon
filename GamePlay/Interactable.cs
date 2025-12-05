using UnityEngine;

public interface Interactable
{
    // Sửa: Thêm Transform initiator
    void Interact(Transform initiator);
}