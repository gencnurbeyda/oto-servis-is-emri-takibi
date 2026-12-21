using DevExpress.Data;
using DevExpress.Utils;
using OtoServis.Entities.Concrete;
using OtoServis.UI.Altyapi;
using OtoServis.UI.Formlar;

namespace OtoServis.UI.Moduller;

/// <summary>
/// Müşteriler ekranı. Listeleme, arama, ekleme, düzenleme ve silmenin tamamı
/// KayitListesiModulu&lt;Musteri&gt; atasından gelir; burada yalnızca müşteriye özgü kısımlar var.
/// </summary>
public sealed class MusteriModulu : KayitListesiModulu<Musteri>
{
    private const string AracSayisiAlani = "AracSayisi";

    public override string Baslik => "Müşteriler";

    public MusteriModulu()
    {
        Gorunum.Sutun(nameof(Musteri.GorunenAd), "Müşteri");
        Gorunum.Sutun(nameof(Musteri.Tip), "Tip", genislik: 80);
        Gorunum.Sutun(nameof(Musteri.Telefon), "Telefon", genislik: 110);
        Gorunum.Sutun(nameof(Musteri.Eposta), "E-posta");

        // "Bağlanmamış" (unbound) sütun: Müşteri sınıfında AracSayisi diye bir özellik yok;
        // değeri her satır için aşağıdaki olayda hesaplıyoruz.
        var aracSayisi = Gorunum.Sutun(AracSayisiAlani, "Araç Sayısı", genislik: 80, hizalama: HorzAlignment.Far);
        aracSayisi.UnboundDataType = typeof(int);
        Gorunum.CustomUnboundColumnData += (_, e) =>
        {
            if (e.Column.FieldName == AracSayisiAlani && e.IsGetData && e.Row is Musteri m)
                e.Value = m.Araclar.Count;
        };

        Gorunum.Sutun(nameof(Musteri.OlusturmaTarihi), "Kayıt Tarihi", "dd.MM.yyyy", 90);
        Gorunum.Columns[nameof(Musteri.GorunenAd)].SortOrder = ColumnSortOrder.Ascending;
    }

    protected override Task<List<Musteri>> VerileriGetirAsync() => Servisler.Musteri.ListeleAsync();

    protected override bool DuzenlemeFormunuAc(Musteri? kayit)
    {
        using var form = new MusteriDuzenleFormu(kayit);
        return form.ShowDialog(FindForm()) == DialogResult.OK;
    }

    protected override Task KaydiSilAsync(Musteri kayit) => Servisler.Musteri.SilAsync(kayit.Id);

    protected override string KayitTanimi(Musteri kayit) => $"\"{kayit.GorunenAd}\" adlı müşteri";
}
