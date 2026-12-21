using System.Globalization;
using System.Text;

namespace OtoServis.Business.Modeller;

/// <summary>
/// Yapay zekânın verdiği arıza teşhis önerisi.
/// Model, cevabını bu yapıya uyan JSON olarak döndürmek ZORUNDADIR (structured output);
/// böylece serbest metni ayrıştırmaya çalışmadan doğrudan C# nesnesine çeviririz.
/// </summary>
public sealed record ArizaTeshisi(
    string Ozet,
    string Aciliyet,
    string GuvenlikUyarisi,
    IReadOnlyList<OlasiNeden> OlasiNedenler,
    IReadOnlyList<string> OnerilenKontroller,
    IReadOnlyList<string> MuhtemelParcalar,
    decimal TahminiIscilikSaati)
{
    /// <summary>
    /// İş emrine kaydedilecek, ekranda ve PDF'te okunacak düz metin hâli.
    /// </summary>
    public string MetinOlarakBicimle(DateTime tarih, string model)
    {
        var tr = CultureInfo.GetCultureInfo("tr-TR");
        var sb = new StringBuilder();

        sb.AppendLine($"ÖZET: {Ozet}");
        sb.AppendLine($"ACİLİYET: {Aciliyet}");
        if (!string.IsNullOrWhiteSpace(GuvenlikUyarisi))
            sb.AppendLine($"⚠ GÜVENLİK: {GuvenlikUyarisi}");

        if (OlasiNedenler.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("OLASI NEDENLER:");
            for (var i = 0; i < OlasiNedenler.Count; i++)
            {
                var n = OlasiNedenler[i];
                sb.AppendLine($"  {i + 1}. [{n.Olasilik}] {n.Neden} — {n.Aciklama}");
            }
        }

        if (OnerilenKontroller.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("ÖNERİLEN KONTROLLER:");
            foreach (var k in OnerilenKontroller) sb.AppendLine($"  • {k}");
        }

        if (MuhtemelParcalar.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine($"MUHTEMEL PARÇALAR: {string.Join(", ", MuhtemelParcalar)}");
        }

        if (TahminiIscilikSaati > 0)
            sb.AppendLine($"TAHMİNİ İŞÇİLİK: {TahminiIscilikSaati.ToString("0.#", tr)} saat");

        sb.AppendLine();
        sb.Append($"(Yapay zekâ önerisidir — {model}, {tarih.ToString("dd.MM.yyyy HH:mm", tr)}. Kesin teşhis ustanın kontrolüyle konur.)");
        return sb.ToString();
    }
}

/// <summary>Olası bir arıza nedeni ve ne kadar muhtemel olduğu.</summary>
public sealed record OlasiNeden(string Neden, string Olasilik, string Aciklama);
