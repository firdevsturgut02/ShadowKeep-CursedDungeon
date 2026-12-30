// Konum: Assets/Scripts/Interfaces/IDamageable.cs
//
// Hocam, hasar alabilen her nesne (oyuncu, düşman, ileride kırılabilir objeler)
// için ortak bir "sözleşme" olarak bu interface'i tasarladım.
// Böylece mermi, çarptığı şeyin Player mı Enemy mi olduğunu bilmek zorunda kalmıyor;
// sadece "IDamageable mı?" diye soruyor. Bu sayede sınıflar birbirine sıkı sıkıya
// bağlanmıyor (loose coupling) ve yeni bir hedef tipi eklediğimde mermi kodunu
// değiştirmem gerekmiyor (Açık/Kapalı ilkesi).
//
// Neden abstract class değil de interface? Oyuncu ile düşman aynı aileden değil,
// sadece aynı yeteneği paylaşıyorlar. Ayrıca C#'ta bir sınıf tek bir sınıftan
// kalıtım alabilirken birden fazla interface uygulayabiliyor.

public interface IDamageable
{
    // Ölü bir hedefe tekrar hasar verilip ölüm olayının iki kez
    // tetiklenmesini önlemek için bu bilgiyi dışarıya sadece okunur açtım.
    bool IsDead { get; }

    // Hasarın NASIL işleneceğine her sınıf kendisi karar veriyor (polymorphism).
    void TakeDamage(float amount);
}
