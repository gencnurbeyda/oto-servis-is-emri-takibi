using OtoServis.Entities.Exceptions;

namespace OtoServis.Business.Guvenlik;

/// <summary>
/// Kullanıcının yetkisi olmayan bir işlemi yapmaya çalıştığında fırlatılır.
/// IsKuraliException'dan kalıtım alır: Arayüz tek bir "catch (IsKuraliException)" ile
/// hem iş kuralı hem yetki hatalarını yakalayıp kullanıcıya gösterebilir.
/// </summary>
public class YetkiException(string mesaj) : IsKuraliException(mesaj);
