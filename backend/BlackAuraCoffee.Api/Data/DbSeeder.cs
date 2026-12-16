using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Entities.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlackAuraCoffee.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, IPasswordHasher<User> passwordHasher, IConfiguration configuration)
    {
        await SeedMenuAsync(context);
        await SeedStaffAsync(context, passwordHasher, configuration);
    }

    private static async Task SeedStaffAsync(AppDbContext context, IPasswordHasher<User> passwordHasher, IConfiguration configuration)
    {
        if (await context.Users.AnyAsync(u => u.Role != UserRole.Musteri))
        {
            return;
        }

        var seed = configuration.GetSection("Seed");

        var barista = new User
        {
            FirstName = "Demo",
            LastName = "Barista",
            Email = "barista@blackauracoffee.com",
            Phone = seed["KasaPhone"]!,
            Role = UserRole.Kasa
        };
        barista.PasswordHash = passwordHasher.HashPassword(barista, seed["KasaPassword"]!);

        var yonetici = new User
        {
            FirstName = "Demo",
            LastName = "Yönetici",
            Email = "yonetici@blackauracoffee.com",
            Phone = seed["AdminPhone"]!,
            Role = UserRole.Yonetici
        };
        yonetici.PasswordHash = passwordHasher.HashPassword(yonetici, seed["AdminPassword"]!);

        context.Users.AddRange(barista, yonetici);
        await context.SaveChangesAsync();
    }
    private static async Task SeedMenuAsync(AppDbContext context)
    {
        if (await context.Categories.AnyAsync())
        {
            return;
        }

        var laktozsuz = new Option { Name = "Laktozsuz süt", Price = 20 };
        var krema = new Option { Name = "Krema", Price = 30 };
        var ekstraShot = new Option { Name = "Ekstra shot", Price = 45 };

        var espresso = new Category
        {
            Name = "Espresso Kahveler",
            Description = "İnce öğütülmüş kahve çekirdeklerinin yüksek basınçlı sıcak su yardımıyla kısa sürede (yaklaşık 25-30 saniyede) demlenmesiyle elde edilen, yoğun aromalı ve konsantre bir İtalyan kahve türüdür",
            ImageUrl = "resim/espressocoffe.jpeg",
            DisplayOrder = 1
        };

        var filtre = new Category
        {
            Name = "Filtre Kahveler",
            Description = "Öğütülmüş kahve çekirdeklerinin sıcak su ile demlenmesi ve ardından kağıt ya da metal bir filtreden süzülerek posasından ayrılmasıyla elde edilen berrak, aromatik bir kahve türüdür",
            ImageUrl = "resim/filtrekahve.jpeg",
            DisplayOrder = 2
        };

        var soguk = new Category
        {
            Name = "Soğuk Kahveler",
            Description = "Soğuk kahve, sıcak demlenmiş kahvenin soğutulması, buz eklenmesi veya kahve çekirdeklerinin soğuk suyla uzun süre demlenmesi yöntemiyle hazırlanan serinletici bir içecektir. Genellikle süt, şurup veya dondurma ile zenginleştirilerek tüketilir",
            ImageUrl = "resim/sogukkahve.jpeg",
            DisplayOrder = 3
        };

        var tatli = new Category
        {
            Name = "Tatlı & Çikolata",
            Description = "Her diliminde tutku, her tabletinde derin bir aroma: Black Aura Coffee ile tatlı anların ritmini yakalayın",
            ImageUrl = "resim/tatlicikolata.jpeg",
            DisplayOrder = 4
        };

        var paket = new Category
        {
            Name = "Paket Kahve",
            Description = "Her demlemede aynı taze aroma; özel ambalajında korunan yüksek kaliteli kahve çekirdekleri sizinle buluşuyor",
            ImageUrl = "resim/paketkahvee.jpeg",
            DisplayOrder = 5
        };

        espresso.Products.Add(Drink("Espresso", "Yoğun gövdeli, kremalı ve kısa demlenen klasik İtalyan kahvesi.", "resim/espressoresim/espresso.avif", 120, 135, 150, false, true));
        espresso.Products.Add(Drink("Ristretto", "Espressodan daha az suyla hazırlanan, daha yoğun ve tatlımsı bir shot.", "resim/espressoresim/ristretto.avif", 120, 135, 150, false, true));
        espresso.Products.Add(Drink("Lungo", "Daha uzun süre demlenen, hafif gövdeli ve aromatik bir espresso.", "resim/espressoresim/lungoavif.avif", 130, 145, 160, false, true));
        espresso.Products.Add(Drink("Doppio", "Çift shot espresso; güçlü bir başlangıç isteyenler için.", "resim/espressoresim/doppio.avif", 150, 165, 180, false, true));
        espresso.Products.Add(Drink("Espresso Macchiato", "Espressonun üzerine az miktarda süt köpüğü eklenerek hazırlanır.", "resim/espressoresim/espressomachiato.avif", 160, 175, 190, true, true));
        espresso.Products.Add(Drink("Americano", "Espresso ve sıcak suyun buluştuğu yumuşak içimli klasik.", "resim/espressoresim/americano.avif", 185, 200, 215, false, true));
        espresso.Products.Add(Drink("Long Black", "Sıcak suyun üzerine dökülen espresso; kreması korunmuş yoğun bir içim.", "resim/espressoresim/longblack.avif", 185, 200, 215, false, true));
        espresso.Products.Add(Drink("Cortado", "Eşit oranda espresso ve sıcak sütle dengeli bir lezzet.", "resim/espressoresim/cortado.avif", 210, 225, 240, true, true));
        espresso.Products.Add(Drink("Latte", "Espresso, bol buharlanmış süt ve ince bir süt köpüğü.", "resim/espressoresim/latte.avif", 220, 235, 250, true, true));
        espresso.Products.Add(Drink("Cappuccino", "Espresso, süt ve kalın süt köpüğünün klasik üçlüsü.", "resim/espressoresim/cappuccino.avif", 220, 235, 250, true, true));
        espresso.Products.Add(Drink("Flat White", "Çift shot espresso ve ipeksi mikro köpüklü süt.", "resim/espressoresim/flatwhite.avif", 225, 240, 255, true, true));
        espresso.Products.Add(Drink("Vanilyalı Latte", "Vanilya şurubuyla tatlandırılmış yumuşak bir latte.", "resim/espressoresim/vanilyalilatte.avif", 245, 260, 275, true, true));
        espresso.Products.Add(Drink("Bademli Latte", "Badem aromasıyla zenginleştirilmiş kremsi bir latte.", "resim/espressoresim/bademlilatte.avif", 250, 265, 280, true, true));
        espresso.Products.Add(Drink("Fındıklı Latte", "Fındık şurubuyla tatlandırılmış latte.", "resim/espressoresim/findiklilatte.avif", 245, 260, 275, true, true));
        espresso.Products.Add(Drink("Mocha", "Espresso, çikolata sosu ve sıcak sütün buluşması.", "resim/espressoresim/mocha.avif", 255, 270, 285, true, true));
        espresso.Products.Add(Drink("Caramel Macchiato", "Vanilyalı süt, espresso ve üzerinde karamel sos.", "resim/espressoresim/caramelmacchiato.avif", 260, 275, 290, true, true));
        espresso.Products.Add(Drink("White Chocolate Mocha", "Beyaz çikolata sosu, espresso ve sıcak süt.", "resim/espressoresim/whitemocha.avif", 265, 280, 295, true, true));

        filtre.Products.Add(Drink("Filtre Kahve", "Taze çekilmiş çekirdeklerle demlenen berrak ve aromatik filtre kahve.", "resim/filtrekahve/filtrekahve.jpeg", 175, 190, 205, false, false));
        filtre.Products.Add(Drink("Sütlü Filtre Kahve", "Filtre kahvenin sıcak sütle yumuşatılmış hali.", "resim/filtrekahve/sütlüfiltrekahve.avif", 190, 205, 220, true, false));

        soguk.Products.Add(Drink("Cold Brew", "Soğuk suda uzun süre demlenen, düşük asiditeli ve yumuşak içimli kahve.", "resim/sogukkahveler/coldbrew.jpg", 225, 240, 255, false, false));
        soguk.Products.Add(Drink("Cold Brew Latte", "Cold brew ve soğuk sütün serinletici birleşimi.", "resim/sogukkahveler/coldbrewlatte.jpg", 245, 260, 275, true, false));
        soguk.Products.Add(Drink("Iced Americano", "Buz üzerine espresso ve soğuk su.", "resim/sogukkahveler/icedamericano.jpg", 185, 200, 215, false, true));
        soguk.Products.Add(Drink("Iced Latte", "Buz, soğuk süt ve espresso ile ferah bir latte.", "resim/sogukkahveler/icedlatte.jpg", 220, 235, 250, true, true));
        soguk.Products.Add(Drink("Iced Cappuccino", "Soğuk süt köpüğüyle hazırlanan buzlu cappuccino.", "resim/sogukkahveler/icedcappuccino.jpg", 220, 235, 250, true, true));
        soguk.Products.Add(Drink("Iced Flat White", "Çift shot espresso ve soğuk sütle yoğun bir buzlu kahve.", "resim/sogukkahveler/icedflatwhite.jpg", 225, 240, 255, true, true));
        soguk.Products.Add(Drink("Iced Mocha", "Çikolata sosu, espresso ve soğuk süt buz üzerinde.", "resim/sogukkahveler/icedmocha.jpg", 255, 270, 285, true, true));
        soguk.Products.Add(Drink("Iced Caramel Macchiato", "Vanilyalı soğuk süt, espresso ve karamel sos.", "resim/sogukkahveler/icedcaramelmacchiato.jpg", 260, 275, 290, true, true));
        soguk.Products.Add(Drink("Iced White Mocha", "Beyaz çikolata sosu, espresso ve soğuk süt.", "resim/sogukkahveler/icedwhitemocha.jpg", 265, 280, 295, true, true));
        soguk.Products.Add(Drink("Affogato", "Vanilyalı dondurmanın üzerine dökülen sıcak espresso.", "resim/sogukkahveler/affogato.jpg", 210, 225, 240, false, true));
        soguk.Products.Add(Drink("Frappe", "Kahve, süt ve buzun blenderda çırpıldığı köpüklü içecek.", "resim/sogukkahveler/frappe.jpg", 285, 300, 315, true, true));

        tatli.Products.Add(Dessert("Çilekli Magnolia", "Kat kat bisküvi, hafif muhallebi ve taze çilek.", "resim/tatlilar/cileklimagnolia.jpg", 180));
        tatli.Products.Add(Dessert("Muzlu Magnolia", "Bisküvi, kremsi muhallebi ve muz dilimleri.", "resim/tatlilar/muzlumagnolia.jpg", 180));
        tatli.Products.Add(Dessert("Çikolatalı Magnolia", "Bisküvi, muhallebi ve bol çikolata sosu.", "resim/tatlilar/cikolatalimagnolia.jpg", 180));
        tatli.Products.Add(Dessert("Frambuazlı Cheesecake", "Kremsi cheesecake üzerinde ekşi-tatlı frambuaz sosu.", "resim/tatlilar/frambuazlicheesecake.jpg", 230));
        tatli.Products.Add(Dessert("Limonlu Cheesecake", "Ferah limon kremasıyla hafif bir cheesecake.", "resim/tatlilar/limonlucheesecake.jpg", 230));
        tatli.Products.Add(Dessert("San Sebastian Cheesecake", "Dışı karamelize, içi akışkan Bask usulü cheesecake.", "resim/tatlilar/sansebastiancheesecake.jpg", 250));
        tatli.Products.Add(Dessert("Karışık Meyveli Yaş Pasta", "Yumuşak pandispanya, krema ve mevsim meyveleri.", "resim/tatlilar/karışıkmeyveliyaspasta.jpg", 240));
        tatli.Products.Add(Dessert("Bitter Çikolata", "Yüksek kakao oranlı yoğun bitter çikolata.", "resim/tatlilar/bitter.jpg", 200));
        tatli.Products.Add(Dessert("Sütlü Çikolata", "Ağızda eriyen kremsi sütlü çikolata.", "resim/tatlilar/sütlücikolata.jpg", 200));
        tatli.Products.Add(Dessert("Fındıklı Çikolata", "Bütün fındıklarla dolu sütlü çikolata.", "resim/tatlilar/findikli.jpg", 200));
        tatli.Products.Add(Dessert("Ekler", "Çikolata kaplı, krema dolgulu klasik ekler.", "resim/tatlilar/ekler.jpg", 160));
        tatli.Products.Add(Dessert("Tiramisu", "Kahveye batırılmış kedidili ve mascarpone kreması.", "resim/tatlilar/tiramisu.jpg", 220));

        paket.Products.Add(Package("Filtre Kahve Paketi", "Filtre kahve makineleri için öğütülmüş harman.", "resim/paketkahve/paketfiltre.jpg", 650, 1200));
        paket.Products.Add(Package("Çekirdek Kahve Paketi", "Evde taze öğütmek için bütün kavrulmuş çekirdek.", "resim/paketkahve/paketcekirdek.jpg", 700, 1300));

        var turkKahvesi = new Product
        {
            Name = "Türk Kahvesi Paketi",
            Description = "İnce öğütülmüş, bol köpüklü geleneksel Türk kahvesi.",
            ImageUrl = "resim/paketkahve/turkkahvesi.jpg",
            StockQuantity = 50
        };
        turkKahvesi.Sizes.Add(new ProductSize { Name = "Standart", Label = "100 g", Price = 190 });
        paket.Products.Add(turkKahvesi);

        context.Categories.AddRange(espresso, filtre, soguk, tatli, paket);
        await context.SaveChangesAsync();

        Product Drink(string name, string description, string imageUrl, decimal small, decimal medium, decimal large, bool milk, bool shot)
        { 
            var product = new Product { Name = name, Description = description, ImageUrl = imageUrl };
            product.Sizes.Add(new ProductSize { Name = "Küçük", Price = small });
            product.Sizes.Add(new ProductSize { Name = "Orta", Price = medium });
            product.Sizes.Add(new ProductSize { Name = "Büyük", Price = large });

            if (milk)
            {
                product.ProductOptions.Add(new ProductOption { Option = laktozsuz });
                product.ProductOptions.Add(new ProductOption { Option = krema });
            }

            if (shot)
            {
                product.ProductOptions.Add(new ProductOption { Option = ekstraShot });
            }

            return product;
        }

        Product Dessert(string name, string description, string imageUrl, decimal price)
        {
            var product = new Product { Name = name, Description = description, ImageUrl = imageUrl, StockQuantity = 20 };
            product.Sizes.Add(new ProductSize { Name = "Standart", Price = price });
            return product;
        }

        Product Package(string name, string description, string imageUrl, decimal medium, decimal large)
        {
            var product = new Product { Name = name, Description = description, ImageUrl = imageUrl, StockQuantity = 50 };
            product.Sizes.Add(new ProductSize { Name = "Orta", Label = "500 g", Price = medium });
            product.Sizes.Add(new ProductSize { Name = "Büyük", Label = "1 kg", Price = large });
            return product;
        }
    }
}
