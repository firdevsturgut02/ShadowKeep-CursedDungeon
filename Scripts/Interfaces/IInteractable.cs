// Konum: Assets/Scripts/Interfaces/IInteractable.cs
//
// Hocam, oyuncunun etkileşime girdiği nesneler (terminal, kapı, veri kasası)
// farklı sınıflar olacağı için IDamageable'daki mantığın aynısını kullandım.
// PlayerController karşısındakinin ne olduğunu bilmiyor, sadece Interact() diyor.

public interface IInteractable
{
    // Kullanılmış bir terminalin tekrar çalışmasını engellemek için.
    bool CanInteract { get; }

    void Interact();
}
