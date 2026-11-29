namespace SulyEcom.Domain.Enums.Order
{
    public enum OrderTypeEnum
    {
        PendingOrder = 1, //Bekleyen Sipariş
        NewOrder = 2, //Yeni Sipariş
        Processing = 3, //Hazırlanıyor
        CallBackLater = 4, //Sonra Aranacak
        AwaitStock = 5, // Stok Bekliyor
        Shipped = 6, //Kargoya Verildi
        Delivery = 7, //Dağıtımda
        DeliveryFailed = 8, //Teslim Edilemedi
        Completed = 9, //Tamamlandı
        Cancelled = 10, //İptal Edildi
        Return = 11 // İade Edildi
    }
}
